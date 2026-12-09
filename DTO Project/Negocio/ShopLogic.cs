using System;
using System.Collections.Generic;
using System.Text;
using DTO_Project.Modelo;

namespace DTO_Project.Negocio
{
    // Reglas de la tienda: cuantos objetos se ofrecen, precio de la vida y textos de los resultados
    internal static class ShopLogic
    {
        // Cantidad de objetos distintos que ofrece la tienda cada vez que se abre
        public const int OfferCount = 3;

        // Precio en oro de cada punto de vida que se compra
        public const int GoldPerHp = 2;

        // Precio total de recuperar la cantidad de vida indicada (el precio crece con la cantidad)
        public static int GetHealPrice(int amount)
        {
            if (amount <= 0)
            {
                return 0;
            }
            return amount * GoldPerHp;
        }

        // Elige al azar hasta "count" Id distintos. Si hay menos Id que "count" devuelve los que existan
        public static List<int> PickRandomIds(IEnumerable<int> itemIds, int count, Random random)
        {
            List<int> pool = itemIds.Distinct().ToList();
            for (int i = pool.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (pool[i], pool[j]) = (pool[j], pool[i]);
            }
            return pool.Take(Math.Max(0, count)).ToList();
        }

        // Mensaje para el usuario segun el resultado de una operacion de la tienda
        public static string GetMessage(PurchaseResult result)
        {
            switch (result)
            {
                case PurchaseResult.Success:
                    return "Purchase completed.";
                case PurchaseResult.PlayerNotFound:
                    return "There is no valid active player.";
                case PurchaseResult.PlayerDead:
                    return "A dead player cannot buy anything.";
                case PurchaseResult.ItemNotFound:
                    return "This item is no longer available.";
                case PurchaseResult.InvalidPrice:
                    return "This item has an invalid price and cannot be bought.";
                case PurchaseResult.PriceChanged:
                    return "The price of this item changed. The shop was refreshed, try again.";
                case PurchaseResult.NotEnoughGold:
                    return "You don't have enough gold to make this purchase.";
                case PurchaseResult.InvalidAmount:
                    return "Invalid amount of health.";
                case PurchaseResult.FullHealth:
                    return "The player already has full health.";
                case PurchaseResult.InBattle:
                    return "The shop cannot be used while the player is in a battle.";
                default:
                    return "The purchase could not be completed because of an unexpected error.";
            }
        }
    }
}
