using System;
using System.Collections.Generic;
using System.Text;

namespace DTO_Project.Modelo
{
    // Tipo de ataque que el jugador elige en su turno
    internal enum AttackKind
    {
        Normal,   // Ataque normal: dano de un elemento elegido al azar
        Item      // Ataque con un objeto del inventario: dano del elemento del objeto (el objeto se consume)
    }

    // Estado de una batalla
    internal enum BattleOutcome
    {
        Ongoing,
        Victory,
        Defeat
    }

    // Resultado de guardar un turno en la base de datos
    internal enum BattleActionResult
    {
        Success,
        PlayerNotFound,
        PlayerDead,
        ItemUnavailable,
        Error
    }
}
