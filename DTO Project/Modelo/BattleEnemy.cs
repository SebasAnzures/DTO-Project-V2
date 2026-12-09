using System;
using System.Collections.Generic;
using System.Text;

namespace DTO_Project.Modelo
{
    // Version de un enemigo generada solo para una batalla: tiene un nivel y estadisticas escaladas.
    // Vive unicamente en memoria; el enemigo base de la base de datos nunca se modifica.
    internal class BattleEnemy
    {
        public int BaseEnemyId { get; set; }          // Id del enemigo base en la tabla Characters
        public string Name { get; set; } = string.Empty;
        public int ElementId { get; set; }            // Elemento del enemigo base
        public int Level { get; set; }                // Nivel asignado para esta batalla
        public int MaxHp { get; set; }                // Vida escalada al iniciar la batalla
        public int Hp { get; set; }                   // Vida actual durante la batalla
        public int Atk { get; set; }                  // Ataque escalado
        public int Def { get; set; }                  // Defensa escalada
        public int BaseStatsTotal { get; set; }       // HP + ATK + DEF del enemigo base (se usa para las recompensas)
    }
}
