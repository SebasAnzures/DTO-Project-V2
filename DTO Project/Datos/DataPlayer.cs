using DTO_Project.Context;
using DTO_Project.Modelo;
using System;
using System.Collections.Generic;
using System.Text;
using DTO_Project.Context;

namespace DTO_Project.Datos
{
    internal class DataPlayer
    {
        public void SavePlayer(Player player)
        {
            using (var context = new AppDbContext())
            {
                context.Players.Add(player);
                context.SaveChanges();
            }
        }

        public List<Player> GetAllPlayers()
        {
            using (var context = new AppDbContext())
            {
                return context.Players.ToList();
            }
        }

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
