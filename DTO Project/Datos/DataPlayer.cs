using DTO_Project.Context;
using DTO_Project.Modelo;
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
        }
        // Obtenemos todos los jugadores de la base de datos
        public List<Player> GetAllPlayers()
        {
            using (var context = new AppDbContext())
            {
                return context.Players.ToList();
            }
        }
        //  Obtenemos un jugador por su ID
        public void UpdatePlayer(string player, int id)
        {
            using (var context = new AppDbContext())
            {
                var existingPlayer = context.Players.Find(id);
                if (existingPlayer != null)
                {
                    existingPlayer.Name = player;
                    context.SaveChanges();
                }
            }
        }
    }
}
