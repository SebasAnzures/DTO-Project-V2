using System;
using System.Collections.Generic;
using System.Text;

namespace DTO_Project.Negocio
{
    // Controla que jugadores estan en una batalla. Un jugador solo puede estar en una batalla a la vez,
    // y mientras esta en una no puede usar la tienda ni cambiar de jugador activo.
    // Solo guarda Ids; el estado de cada batalla lo lleva la clase Combate.
    internal static class BattleSession
    {
        private static readonly HashSet<int> playersInBattle = new HashSet<int>();
        private static readonly object syncRoot = new object();

        // Registra al jugador como "en batalla". Devuelve false si ya estaba en una
        public static bool TryStart(int playerId)
        {
            lock (syncRoot)
            {
                return playersInBattle.Add(playerId);
            }
        }

        // Libera al jugador de su batalla (no hace nada si no estaba en una)
        public static void End(int playerId)
        {
            lock (syncRoot)
            {
                playersInBattle.Remove(playerId);
            }
        }

        // Indica si el jugador esta actualmente en una batalla
        public static bool IsInBattle(int playerId)
        {
            lock (syncRoot)
            {
                return playersInBattle.Contains(playerId);
            }
        }

        // Indica si hay alguna batalla en curso
        public static bool IsAnyBattleActive
        {
            get
            {
                lock (syncRoot)
                {
                    return playersInBattle.Count > 0;
                }
            }
        }
    }
}
