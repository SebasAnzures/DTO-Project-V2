using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using DTO_Project.Datos;
using DTO_Project.Modelo;

namespace DTO_Project.Negocio
{
    // Administra una batalla: el enemigo escalado, los turnos, los ataques y el resultado.
    // Orden de turnos fijo: primero el jugador y despues el enemigo (si sigue en pie).
    // Los datos del jugador y del objeto usado se leen de la base de datos en cada turno,
    // y todo lo que cambia (objeto gastado, vida, recompensas) se guarda en una sola transaccion (DataBattle.CommitTurn).
    // Cuando la batalla termina (victoria, derrota o cancelacion) el jugador se libera de BattleSession una sola vez,
    // y las recompensas solo se entregan en el turno que derrota al enemigo (despues de eso ya no se aceptan mas turnos).
    // La experiencia ganada y la subida de nivel se guardan juntas en ese mismo turno (ver ExperienceLogic y DataBattle).
    internal class Combate
    {
        private readonly Random random;

        // true mientras se resuelve un turno: evita que un turno se procese dos veces si llega una segunda llamada
        private bool turnInProgress;

        // true si la batalla se cancelo sin ganador (por ejemplo tras un error inesperado)
        private bool aborted;

        public int PlayerId { get; }
        public BattleEnemy Enemy { get; }
        public int Round { get; private set; }
        public BattleOutcome Outcome { get; private set; } = BattleOutcome.Ongoing;

        public bool IsFinished
        {
            get { return Outcome != BattleOutcome.Ongoing || aborted; }
        }

        // Indica si la batalla se cancelo sin ganador (no hubo victoria, derrota ni recompensas)
        public bool WasAborted
        {
            get { return aborted; }
        }

        // Crea una batalla para el jugador indicado contra el enemigo escalado
        public Combate(int playerId, BattleEnemy enemy, Random random)
        {
            PlayerId = playerId;
            Enemy = enemy;
            this.random = random;
        }

        // Turno con ataque normal: dano de un elemento elegido al azar entre los elementos de la base de datos
        public TurnReport PlayerAttack()
        {
            return ExecuteTurn(AttackKind.Normal, null);
        }

        // Turno con un objeto del inventario: dano del elemento del objeto. El objeto se consume
        public TurnReport PlayerUseItem(int inventoryId)
        {
            return ExecuteTurn(AttackKind.Item, inventoryId);
        }

        // Cancela la batalla sin ganador: no se entregan recompensas y el jugador queda libre.
        // No hace nada si la batalla ya termino (asi no se libera una batalla posterior del mismo jugador)
        public void Abort()
        {
            if (IsFinished)
            {
                return;
            }
            aborted = true;
            BattleSession.End(PlayerId);
        }

        // Ejecuta un turno protegido: no admite dos turnos a la vez y, si este turno termina la batalla
        // (aunque ocurra una excepcion despues), el jugador siempre se libera de BattleSession
        private TurnReport ExecuteTurn(AttackKind kind, int? inventoryId)
        {
            if (turnInProgress)
            {
                return Fail(new TurnReport(), "Another turn is already being processed.");
            }
            bool wasFinished = IsFinished;
            turnInProgress = true;
            try
            {
                return ResolveTurn(kind, inventoryId);
            }
            finally
            {
                turnInProgress = false;
                if (!wasFinished && IsFinished)
                {
                    BattleSession.End(PlayerId);
                }
            }
        }

        // Resuelve un turno completo. Primero calcula todo sin tocar nada, despues guarda el turno
        // y solo si se guardo se actualiza el enemigo en memoria, asi un fallo no deja la batalla a medias
        private TurnReport ResolveTurn(AttackKind kind, int? inventoryId)
        {
            TurnReport report = new TurnReport();
            if (IsFinished)
            {
                return Fail(report, "The battle is already over.");
            }

            Player? player = new DataPlayer().GetPlayerById(PlayerId);
            if (player == null)
            {
                return Fail(report, DescribeFailure(BattleActionResult.PlayerNotFound));
            }
            if (!player.Alive)
            {
                return Fail(report, DescribeFailure(BattleActionResult.PlayerDead));
            }

            // Ataque del jugador: elemento y poder segun el tipo de ataque
            List<Element> elements = new DataElement().GetAllElements();
            Element? attackElement;
            int attackPower;
            string attackName;
            if (kind == AttackKind.Item)
            {
                InventoryDTO? entry = inventoryId.HasValue ? new DataInventory().GetInventoryEntry(PlayerId, inventoryId.Value) : null;
                if (entry == null)
                {
                    return Fail(report, DescribeFailure(BattleActionResult.ItemUnavailable));
                }
                attackElement = elements.Find(e => e.Id == entry.ElementId);
                attackPower = player.Atk + entry.Value;
                attackName = entry.Name;
            }
            else
            {
                attackElement = elements.Count > 0 ? elements[random.Next(elements.Count)] : null;
                attackPower = player.Atk;
                attackName = "Normal attack";
            }

            Element? enemyElement = elements.Find(e => e.Id == Enemy.ElementId);
            double multiplier = ElementMultipliers.GetMultiplier(attackElement, enemyElement);
            int damage = CombatLogic.CalculateDamage(attackPower, Enemy.Def, multiplier);
            int newEnemyHp = Math.Max(0, Enemy.Hp - damage);
            bool enemyDefeated = newEnemyHp == 0;

            // Contraataque del enemigo (solo si sigue en pie)
            int enemyDamage = enemyDefeated ? 0 : CombatLogic.CalculateDamage(Enemy.Atk, player.Def, ElementMultipliers.Normal);

            // Recompensas: solo si este turno derrota al enemigo, con las estadisticas BASE del enemigo y su nivel
            int goldReward = enemyDefeated ? CombatLogic.CalculateGoldReward(Enemy.BaseStatsTotal, Enemy.Level) : 0;
            int expReward = enemyDefeated ? CombatLogic.CalculateExpReward(Enemy.BaseStatsTotal, Enemy.Level) : 0;

            TurnCommit commit = new TurnCommit
            {
                PlayerId = PlayerId,
                InventoryId = kind == AttackKind.Item ? inventoryId : null,
                DamageToPlayer = enemyDamage,
                GoldReward = goldReward,
                ExpReward = expReward
            };
            BattleActionResult result = new DataBattle().CommitTurn(commit, out Player? updatedPlayer);
            if (result == BattleActionResult.Error)
            {
                // Un error de la base de datos cancela la batalla para no dejar al jugador atrapado en ella
                aborted = true;
                return Fail(report, DescribeFailure(result) + " The battle was cancelled.");
            }
            if (result != BattleActionResult.Success)
            {
                return Fail(report, DescribeFailure(result));
            }

            // El turno ya esta guardado: se actualiza la batalla y se decide el resultado antes de armar el registro.
            // Si no se pudo releer al jugador, su vida se calcula con los mismos datos que uso el turno
            Round++;
            Enemy.Hp = newEnemyHp;
            int playerHpAfter = updatedPlayer != null ? updatedPlayer.Hp : Math.Max(0, player.Hp - enemyDamage);
            bool playerDefeated = !enemyDefeated && (commit.PlayerDied || playerHpAfter <= 0 || (updatedPlayer != null && !updatedPlayer.Alive));
            if (enemyDefeated)
            {
                Outcome = BattleOutcome.Victory;
            }
            else if (playerDefeated)
            {
                Outcome = BattleOutcome.Defeat;
            }

            report.Success = true;
            report.Outcome = Outcome;
            report.PlayerDied = playerDefeated;
            report.GoldReward = goldReward;
            report.ExpReward = expReward;
            report.LevelsGained = commit.LevelsGained;
            report.NewLevel = commit.NewLevel;
            report.Gains = commit.Gains;
            report.PlayerName = player.Name;
            report.Lines.Add($"--- Round {Round} ---");
            string elementName = attackElement?.Name ?? "no element";
            string multiplierText = multiplier.ToString("0.0#", CultureInfo.InvariantCulture);
            if (damage == 0)
            {
                report.Lines.Add($"{player.Name} uses {attackName} [{elementName}] but {Enemy.Name} is immune (x{multiplierText}). No damage.");
            }
            else
            {
                report.Lines.Add($"{player.Name} uses {attackName} [{elementName}]: {damage} damage to {Enemy.Name} (x{multiplierText} {ElementMultipliers.GetLabel(multiplier)}).");
            }

            if (enemyDefeated)
            {
                report.Lines.Add($"{Enemy.Name} is defeated!");
                report.Lines.Add($"{player.Name} receives {goldReward} gold and {expReward} EXP.");
                if (commit.LevelsGained == 1)
                {
                    report.Lines.Add($"{player.Name} leveled up! Now level {commit.NewLevel}.");
                }
                else if (commit.LevelsGained > 1)
                {
                    report.Lines.Add($"{player.Name} leveled up {commit.LevelsGained} times! Now level {commit.NewLevel}.");
                }
                if (commit.LevelsGained > 0)
                {
                    report.Lines.Add($"Stats increased: {DescribeGains(commit.Gains)}.");
                }
            }
            else
            {
                report.Lines.Add($"{Enemy.Name} attacks {player.Name} and deals {enemyDamage} damage.");
                if (playerDefeated)
                {
                    report.Lines.Add($"{player.Name} has died. Death is permanent and the inventory is lost.");
                }
            }
            return report;
        }

        // Texto con las mejoras de estadisticas de una subida de nivel, por ejemplo "+3 HP, +0 ATK, +5 DEF"
        internal static string DescribeGains(StatGains gains)
        {
            return $"+{gains.Hp} HP, +{gains.Atk} ATK, +{gains.Def} DEF";
        }

        // Marca un turno como fallido con el motivo indicado
        private static TurnReport Fail(TurnReport report, string message)
        {
            report.Success = false;
            report.Message = message;
            return report;
        }

        // Mensaje para el usuario segun el resultado de guardar un turno
        private static string DescribeFailure(BattleActionResult result)
        {
            switch (result)
            {
                case BattleActionResult.PlayerNotFound:
                    return "The player no longer exists.";
                case BattleActionResult.PlayerDead:
                    return "A dead player cannot fight.";
                case BattleActionResult.ItemUnavailable:
                    return "That item is no longer available in the inventory.";
                default:
                    return "The turn could not be completed because of an unexpected error.";
            }
        }
    }
}
