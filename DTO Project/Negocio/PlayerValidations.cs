using DTO_Project.Datos;
using DTO_Project.Modelo;
using System;
using System.Collections.Generic;
using System.Text;

namespace DTO_Project.Negocio
{
    internal class PlayerValidations
    {
        // Crea una instancia de DataPlayer para acceder a los datos de los jugadores
        DataPlayer dataPlayer = new DataPlayer();
        // Valida el nombre del jugador asegurándose de que solo contenga letras y espacios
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
        // Valida un jugador verificando su nombre, estadísticas y unicidad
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
            if (player.Alive && player.Hp < 1)
            {
                // Un jugador vivo sin vida seria un jugador muerto: la muerte permanente exige al menos 1 punto de vida
                errorProvider.SetError(lblStats, "Invalid player stats. A new player needs at least 1 HP.");
                throw new ArgumentException("Invalid player stats. A new player needs at least 1 HP.");
            }
            
            if (dataPlayer.GetAllPlayers().Exists(p => p.Name.Equals(player.Name, StringComparison.OrdinalIgnoreCase)))
            {
                errorProvider.SetError(txtName, "A player with this name already exists.");
                throw new ArgumentException("A player with this name already exists.");
            }
            int maxStats = 25;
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
