using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using DTO_Project.Context;
using DTO_Project.Modelo;
using DTO_Project.Negocio;

namespace DTO_Project.Datos
{
    internal class DataBattle
    {
        // Elige al azar uno de los enemigos guardados en la base de datos y devuelve sus datos base.
        // Devuelve null si no hay enemigos. El resultado no esta enlazado al contexto, asi que no se guarda por accidente
        public Enemy? GetRandomEnemy(Random random)
        {
            using (var context = new AppDbContext())
            {
                List<int> ids = context.Enemies.Select(e => e.Id).ToList();
                if (ids.Count == 0)
                {
                    return null;
                }
                int id = ids[random.Next(ids.Count)];
                return context.Enemies.AsNoTracking().FirstOrDefault(e => e.Id == id);
            }
        }

        // Guarda un turno de batalla en una sola transaccion: gasta el objeto usado, resta la vida que
        // el enemigo le quito al jugador y suma las recompensas (oro y experiencia, subiendo de nivel y mejorando sus estadisticas si la experiencia alcanza).
        // Si algo falla no se guarda nada.
        // Si la vida del jugador llega a 0 muere de forma permanente (Alive = false) y pierde su inventario.
        // Devuelve el jugador ya actualizado y avisa a los demas formularios
        public BattleActionResult CommitTurn(TurnCommit turn, out Player? updatedPlayer)
        {
            updatedPlayer = null;
            turn.SetLevelResult(0, 0);
            turn.SetPlayerDied(false);
            BattleActionResult result;
            try
            {
                using (var context = new AppDbContext())
                using (var transaction = context.Database.BeginTransaction())
                {
                    result = ApplyTurn(context, turn);
                    if (result == BattleActionResult.Success)
                    {
                        context.SaveChanges();
                        transaction.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CommitTurn failed: {ex}");
                turn.SetLevelResult(0, 0);
                turn.SetPlayerDied(false);
                return BattleActionResult.Error;
            }
            if (result != BattleActionResult.Success)
            {
                turn.SetLevelResult(0, 0);
                turn.SetPlayerDied(false);
                return result;
            }
            // El turno ya esta guardado: si falla la relectura o el aviso no se reporta como turno fallido,
            // porque el turno SI se guardo y repetirlo duplicaria el objeto gastado y las recompensas
            try
            {
                updatedPlayer = new DataPlayer().GetPlayerById(turn.PlayerId);
                DataChange change = DataChange.Players;
                if (turn.InventoryId.HasValue || turn.PlayerDied || (updatedPlayer != null && !updatedPlayer.Alive))
                {
                    change |= DataChange.Inventory;
                }
                if (turn.PlayerDied)
                {
                    // Muerte permanente: si el jugador muerto era el activo se deselecciona (sin elegir otro automaticamente)
                    // y los formularios que necesitan un jugador activo se cierran antes de recargar los demas
                    ActivePlayerSession.ClearIfActive(turn.PlayerId);
                }
                DataSync.Notify(change);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CommitTurn notification failed: {ex}");
            }
            return result;
        }

        // Valida y aplica en memoria (sin guardar) un turno sobre el contexto recibido.
        // La experiencia, la subida de nivel y las mejoras de estadisticas se calculan aqui, en el mismo guardado que la recompensa (ver ExperienceLogic),
        // asi un mismo turno nunca puede subir de nivel dos veces ni dejar la experiencia, el nivel y las estadisticas inconsistentes
        private BattleActionResult ApplyTurn(AppDbContext context, TurnCommit turn)
        {
            Player? player = context.Players.FirstOrDefault(p => p.Id == turn.PlayerId);
            if (player == null)
            {
                return BattleActionResult.PlayerNotFound;
            }
            if (!player.Alive)
            {
                return BattleActionResult.PlayerDead;
            }
            if (turn.InventoryId is int inventoryId)
            {
                Inventario? row = context.Inventarios.FirstOrDefault(i => i.Id == inventoryId && i.CharacterId == turn.PlayerId && i.Quantity > 0);
                if (row == null)
                {
                    return BattleActionResult.ItemUnavailable;
                }
                row.Quantity -= 1;
                if (row.Quantity <= 0)
                {
                    context.Inventarios.Remove(row);
                }
            }
            player.Hp = Math.Max(0, player.Hp - Math.Max(0, turn.DamageToPlayer));
            if (player.Hp <= 0)
            {
                // Muerte permanente: el jugador ya no se puede seleccionar y su inventario se pierde.
                // Un jugador derrotado nunca recibe recompensas
                player.Hp = 0;
                player.Alive = false;
                context.Inventarios.RemoveRange(context.Inventarios.Where(i => i.CharacterId == player.Id));
                turn.SetPlayerDied(true);
            }
            else
            {
                if (turn.ExpReward > 0)
                {
                    ExperienceResult progress = ExperienceLogic.AddExperience(player.Nivel, player.Exp, turn.ExpReward);
                    player.Nivel = progress.Level;
                    player.Exp = progress.Exp;
                    if (progress.LevelsGained > 0)
                    {
                        // Cada nivel subido mejora al azar la vida maxima, el ataque y la defensa (ver ExperienceLogic.RollStatGains).
                        // La vida actual sube lo mismo que la maxima: subir de nivel no cura, solo agranda la reserva
                        StatGains gains = ExperienceLogic.RollStatGains(progress.LevelsGained, Random.Shared);
                        player.MaxHp += gains.Hp;
                        player.Hp += gains.Hp;
                        player.Atk += gains.Atk;
                        player.Def += gains.Def;
                        turn.SetLevelResult(progress.LevelsGained, progress.Level, gains);
                    }
                }
                player.Gold = (int)Math.Min(int.MaxValue, (long)player.Gold + Math.Max(0, turn.GoldReward));
            }
            return BattleActionResult.Success;
        }
    }
}
