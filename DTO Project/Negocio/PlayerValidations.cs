using DTO_Project.Datos;
using DTO_Project.Modelo;
using System;
using System.Collections.Generic;
using System.Text;

namespace DTO_Project.Negocio
{
    internal class PlayerValidations
    {
        DataPlayer dataPlayer = new DataPlayer();
        public static bool ValidatePlayerName(string name)
        {
            
            if (string.IsNullOrWhiteSpace(name))
            {
                return false;
            }
            
            foreach (char c in name)
            {
                if (!char.IsLetter(c) && !char.IsWhiteSpace(c))
                {
                    return false;
                }
            }
            return true;
        }

        public bool ValidatePlayer(Player player)
        {
            if (!ValidatePlayerName(player.Name))
            {
                throw new ArgumentException("Invalid player name. Name must contain only letters and spaces.");
            }
            if (player.Hp < 0 || player.Atk < 0 || player.Def < 0)
            {
                throw new ArgumentException("Invalid player stats. HP, ATK, and DEF must be non-negative.");
            }
            
            return true;
        }
    }
}
