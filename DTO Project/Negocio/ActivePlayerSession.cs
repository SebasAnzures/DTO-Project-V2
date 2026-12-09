using System;
using System.Collections.Generic;
using System.Text;
using DTO_Project.Datos;
using DTO_Project.Modelo;

namespace DTO_Project.Negocio
{
    // Administra de forma centralizada al jugador activo.
    // Solo se guarda el Id: los datos del jugador se leen de la base de datos en cada consulta,
    // asi nunca hay una copia desactualizada en memoria.
    internal static class ActivePlayerSession
    {
        // Mensajes para el usuario cuando no hay un jugador vivo seleccionado. Se usan en un solo lugar para que todos los formularios digan lo mismo
        public const string NoActivePlayerMessage = "You must select an alive player first.";
        public const string NoAlivePlayersMessage = "There are no alive players available. Create a new player in the Players section first.";

        private static int? activePlayerId;

        public static int? ActivePlayerId
        {
            get { return activePlayerId; }
        }

        // Devuelve al jugador activo con sus datos actuales, o null si no hay uno valido.
        // Si el jugador fue eliminado o ya no esta vivo, se limpia la seleccion.
        public static Player? GetActivePlayer()
        {
            if (activePlayerId is not int id)
            {
                return null;
            }
            Player? player = new DataPlayer().GetPlayerById(id);
            if (player == null || !player.Alive)
            {
                Clear();
                return null;
            }
            return player;
        }

        // Jugadores que se pueden elegir como activos (solo los vivos)
        public static List<Player> GetSelectablePlayers()
        {
            return new DataPlayer().GetAlivePlayers();
        }

        // Indica si ahora se puede cambiar de jugador activo: no mientras exista alguna batalla en curso.
        // Los formularios (Stats, PlayerSelector) usan este metodo para avisar al usuario antes de intentar el cambio
        public static bool CanChangeActivePlayer()
        {
            return !BattleSession.IsAnyBattleActive;
        }

        // Cambia al jugador activo. Devuelve false si no existe, no esta vivo o el jugador activo actual esta en una batalla
        public static bool SetActivePlayer(int playerId)
        {
            if (activePlayerId is int currentId && currentId != playerId && BattleSession.IsInBattle(currentId))
            {
                return false;
            }
            Player? player = new DataPlayer().GetPlayerById(playerId);
            if (player == null || !player.Alive)
            {
                return false;
            }
            bool changed = activePlayerId != playerId;
            activePlayerId = playerId;
            if (changed)
            {
                DataSync.Notify(DataChange.ActivePlayer);
            }
            return true;
        }

        // Quita la seleccion solo si el jugador indicado es el activo (por ejemplo, cuando acaba de morir).
        // Nunca elige a otro jugador: el usuario debe seleccionar manualmente uno vivo
        public static void ClearIfActive(int playerId)
        {
            if (activePlayerId == playerId)
            {
                Clear();
            }
        }

        // Quita la seleccion del jugador activo y avisa a los formularios (no hace nada si no habia uno)
        public static void Clear()
        {
            if (activePlayerId == null)
            {
                return;
            }
            activePlayerId = null;
            DataSync.Notify(DataChange.ActivePlayer);
        }
    }
}
