using System;
using System.Collections.Generic;
using System.Text;
using DTO_Project.Context;
using DTO_Project.Modelo;
using DTO_Project.Datos;

namespace DTO_Project.Negocio
{
    internal class EnemyValidations
    {

        // Valida que el nombre del enemigo no este vacio
        public bool ValidateEnemyName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return false;
            }
            return true;
        }
        // Valida que la vida, el ataque y la defensa no sean negativos
        public bool ValidateEnemyStats(int hp, int attack, int defense)
        {
            if (hp < 0 || attack < 0 || defense < 0)
            {
                return false;
            }
            return true;
        }

        // Valida un enemigo (nombre y estadisticas) y marca el error en el formulario si no es valido
        public bool isEnemyValid(Enemy enemy, ErrorProvider errorProvider, TextBox textBox)
        {
            if (!ValidateEnemyName(enemy.Name))
            {
                errorProvider.SetError(textBox, "Enemy name cannot be empty or whitespace.");
                throw new ArgumentException("Enemy name cannot be empty or whitespace.");
            }
            if (!ValidateEnemyStats(enemy.Hp, enemy.Atk, enemy.Def))
            {
                errorProvider.SetError(textBox, "Enemy stats cannot be negative.");
                throw new ArgumentException("Enemy stats cannot be negative.");
            }
            return true;
        }

        // Comprueba que haya mas de un enemigo (siempre debe quedar al menos uno)
        public bool ValidateMinimumEnemies()
        {
            DataEnemy dataEnemy = new DataEnemy();
            List<Enemy> enemies = dataEnemy.GetAllEnemies();
            if (enemies.Count <= 1)
            {
                return false;
            }
            return true;
        }

        // Indica si se puede eliminar un enemigo y marca el error en el formulario si no
        public bool isEnemyDeletable(ErrorProvider errorProvider, ComboBox cbName)
        {
            if (!ValidateMinimumEnemies())
            {
                errorProvider.SetError(cbName, "Cannot delete enemy. Minimum number of enemies required.");
                throw new InvalidOperationException("Cannot delete enemy. Minimum number of enemies required.");
            }
            return true;
        }
    }
}
