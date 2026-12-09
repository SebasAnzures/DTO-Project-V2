using System;
using System.Collections.Generic;
using System.Text;

namespace DTO_Project.Modelo
{
    // Resultado de un turno para mostrarlo en pantalla: lineas del registro de batalla o el motivo del fallo
    internal class TurnReport
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;           // Motivo cuando Success es false
        public List<string> Lines { get; } = new List<string>();      // Lineas para el registro de la batalla
        public BattleOutcome Outcome { get; set; } = BattleOutcome.Ongoing;
        public int GoldReward { get; set; }                           // Oro entregado en este turno (solo si el enemigo fue derrotado)
        public int ExpReward { get; set; }                            // Experiencia entregada en este turno (solo si el enemigo fue derrotado)
        public int LevelsGained { get; set; }                         // Niveles que subio el jugador con la experiencia de este turno (0 si no subio)
        public int NewLevel { get; set; }                             // Nivel del jugador despues de subir (0 si no subio de nivel)
        public bool PlayerDied { get; set; }                          // true si el jugador murio en este turno (muerte permanente)
        public string PlayerName { get; set; } = string.Empty;        // Nombre del jugador del turno (para los mensajes)
        public StatGains Gains { get; set; } = new StatGains();       // Mejoras de vida maxima, ataque y defensa por la subida de nivel (todo 0 si no subio)
    }
}
