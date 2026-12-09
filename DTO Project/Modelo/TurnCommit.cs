using System;
using System.Collections.Generic;
using System.Text;

namespace DTO_Project.Modelo
{
    // Cambios que un turno de batalla guarda en la base de datos, todos juntos en una sola transaccion:
    // el objeto gastado, el dano recibido por el jugador y (si el enemigo cae) las recompensas
    internal class TurnCommit
    {
        public int PlayerId { get; set; }
        public int? InventoryId { get; set; }   // Registro de inventario del que se gasta una unidad (null si no se uso un objeto)
        public int DamageToPlayer { get; set; } // Dano que el enemigo le hace al jugador en este turno
        public int ExpReward { get; set; }      // Experiencia ganada (solo si el enemigo fue derrotado)
        public int GoldReward { get; set; }     // Oro ganado (solo si el enemigo fue derrotado)
        public int LevelsGained { get; private set; }   // Resultado: niveles que subio el jugador con la experiencia de este turno (lo llena DataBattle)
        public int NewLevel { get; private set; }       // Resultado: nivel del jugador despues del turno cuando subio de nivel (0 si no subio)
        public bool PlayerDied { get; private set; }    // Resultado: true si este turno dejo al jugador sin vida (muerte permanente, lo llena DataBattle)
        public StatGains Gains { get; private set; } = new StatGains();   // Resultado: mejoras de vida maxima, ataque y defensa por la subida de nivel (todo 0 si no subio)

        // Registra que el jugador murio en este turno; solo la capa de datos lo llama, dentro de la transaccion del turno
        internal void SetPlayerDied(bool died)
        {
            PlayerDied = died;
        }

        // Registra el resultado de la subida de nivel y de las mejoras de estadisticas; solo la capa de datos lo llama, dentro de la transaccion del turno
        internal void SetLevelResult(int levelsGained, int newLevel, StatGains? gains = null)
        {
            LevelsGained = levelsGained;
            NewLevel = newLevel;
            Gains = gains ?? new StatGains();
        }
    }
}
