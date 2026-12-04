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

        public bool ValidatePlayer(Player player, ErrorProvider errorProvider, TextBox txtName, Label lblStats)
        {
            if (!ValidatePlayerName(player.Name))
            {
                errorProvider.SetError(txtName, "Invalid player name. Name must contain only letters and spaces.");
                throw new ArgumentException("Invalid player name. Name must contain only letters and spaces.");
            }
            if (player.Hp < 0 || player.Atk < 0 || player.Def < 0)
            {
                errorProvider.SetError(lblStats, "Invalid player stats. HP, ATK, and DEF must be non-negative.");
                throw new ArgumentException("Invalid player stats. HP, ATK, and DEF must be non-negative.");
            }
            
            if (dataPlayer.GetAllPlayers().Exists(p => p.Name.Equals(player.Name, StringComparison.OrdinalIgnoreCase)))
            {
                errorProvider.SetError(txtName, "A player with this name already exists.");
                throw new ArgumentException("A player with this name already exists.");
            }
            int maxStats = 10;
            int playerStatsSum = player.Hp + player.Atk + player.Def;
            if (playerStatsSum > maxStats)
            {
                errorProvider.SetError(new System.Windows.Forms.Control(), $"Invalid player stats. The sum of HP, ATK, and DEF must not exceed {maxStats}.");
                throw new ArgumentException($"Invalid player stats. The sum of HP, ATK, and DEF must not exceed {maxStats}.");
            }
            return true;
        }
    }
}
