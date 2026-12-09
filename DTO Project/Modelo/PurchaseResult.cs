using System;
using System.Collections.Generic;
using System.Text;

namespace DTO_Project.Modelo
{
    // Resultado de una operacion de la tienda (compra de objetos o de vida)
    internal enum PurchaseResult
    {
        Success,
        PlayerNotFound,
        PlayerDead,
        ItemNotFound,
        InvalidPrice,
        PriceChanged,
        NotEnoughGold,
        InvalidAmount,
        FullHealth,
        InBattle,
        Error
    }
}
