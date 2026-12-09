using DTO_Project.Context;
using DTO_Project.Modelo;
using DTO_Project.Negocio;
using System;
using System.Collections.Generic;
using System.Text;


namespace DTO_Project.Datos
{
    internal class DataPlayer
    {
        // Guardamos un jugador en la base de datos
        public void SavePlayer(Player player)
        {
            using (var context = new AppDbContext())
            {
                context.Players.Add(player);
                context.SaveChanges();
            }
            DataSync.Notify(DataChange.Players);
        }
        // Obtenemos todos los jugadores de la base de datos
        public List<Player> GetAllPlayers()
        {
            using (var context = new AppDbContext())
            {
                return context.Players.ToList();
            }
        }
        // Obtenemos solo los jugadores vivos (los unicos que se pueden elegir como jugador activo)
        public List<Player> GetAlivePlayers()
        {
            using (var context = new AppDbContext())
            {
                return context.Players.Where(p => p.Alive).OrderBy(p => p.Name).ToList();
            }
        }
        // Marca como muertos a los jugadores "vivos" sin vida (datos de versiones anteriores) y les quita el inventario,
        // igual que la muerte permanente del combate. Todo en una transaccion; devuelve cuantos jugadores se corrigieron
        public int NormalizeDeadPlayers()
        {
            int fixedCount;
            using (var context = new AppDbContext())
            using (var transaction = context.Database.BeginTransaction())
            {
                List<Player> inconsistent = context.Players.Where(p => p.Alive && p.Hp <= 0).ToList();
                foreach (Player player in inconsistent)
                {
                    player.Hp = 0;
                    player.Alive = false;
                    context.Inventarios.RemoveRange(context.Inventarios.Where(i => i.CharacterId == player.Id));
                }
                context.SaveChanges();
                transaction.Commit();
                fixedCount = inconsistent.Count;
            }
            if (fixedCount > 0)
            {
                DataSync.Notify(DataChange.Players | DataChange.Inventory);
            }
            return fixedCount;
        }
        // Obtenemos un jugador por su ID (null si no existe)
        public Player? GetPlayerById(int id)
        {
            using (var context = new AppDbContext())
            {
                return context.Players.FirstOrDefault(p => p.Id == id);
            }
        }
        //  Actualizamos el nombre de un jugador
        public void UpdatePlayer(string player, int id)
        {
            bool updated = false;
            using (var context = new AppDbContext())
            {
                var existingPlayer = context.Players.Find(id);
                if (existingPlayer != null)
                {
                    existingPlayer.Name = player;
                    context.SaveChanges();
                    updated = true;
                }
            }
            if (updated)
            {
                DataSync.Notify(DataChange.Players);
            }
        }
        // Eliminamos un jugador junto con su inventario para no dejar registros huerfanos.
        // Un jugador que esta en una batalla no se puede eliminar
        public void DeletePlayer(int id)
        {
            if (BattleSession.IsInBattle(id))
            {
                return;
            }
            bool deleted = false;
            using (var context = new AppDbContext())
            {
                var existingPlayer = context.Players.Find(id);
                if (existingPlayer != null)
                {
                    context.Inventarios.RemoveRange(context.Inventarios.Where(i => i.CharacterId == id));
                    context.Players.Remove(existingPlayer);
                    context.SaveChanges();
                    deleted = true;
                }
            }
            if (deleted)
            {
                DataSync.Notify(DataChange.Players | DataChange.Inventory);
            }
        }
    }
}
