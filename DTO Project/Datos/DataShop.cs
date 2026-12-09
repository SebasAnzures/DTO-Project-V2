using System;
using System.Collections.Generic;
using System.Text;
using DTO_Project.Context;
using DTO_Project.Modelo;
using DTO_Project.Negocio;

namespace DTO_Project.Datos
{
    internal class DataShop
    {
        // Obtiene los Id de todos los objetos del catalogo (de ahi se eligen los que ofrece la tienda)
        public List<int> GetAllItemIds()
        {
            using (var context = new AppDbContext())
            {
                return context.Items.Select(i => i.Id).ToList();
            }
        }

        // Arma las ofertas de los objetos indicados con sus datos actuales (el precio es Item.Value).
        // Respeta el orden recibido y omite los objetos que ya no existen
        public List<ShopOfferDTO> GetOffers(IEnumerable<int> itemIds)
        {
            using (var context = new AppDbContext())
            {
                List<int> ids = itemIds.ToList();
                var items = context.Items.Where(i => ids.Contains(i.Id)).ToDictionary(i => i.Id);
                var elements = context.Elements.ToDictionary(e => e.Id);
                var offers = new List<ShopOfferDTO>();
                foreach (int id in ids)
                {
                    if (!items.TryGetValue(id, out var item))
                    {
                        continue;
                    }
                    elements.TryGetValue(item.Type, out var element);
                    offers.Add(new ShopOfferDTO
                    {
                        ItemId = item.Id,
                        Name = item.Name,
                        Element = element?.Name ?? "N/A",
                        Price = item.Value
                    });
                }
                return offers;
            }
        }

        // Compra una unidad de un objeto. Descontar el oro y agregar el objeto al inventario se guardan
        // juntos en una sola transaccion: o se hacen los dos cambios o ninguno.
        // "expectedPrice" es el precio que vio el usuario; si cambio, no se cobra y se devuelve PriceChanged
        public PurchaseResult BuyItem(int playerId, int itemId, int expectedPrice)
        {
            PurchaseResult result;
            try
            {
                using (var context = new AppDbContext())
                using (var transaction = context.Database.BeginTransaction())
                {
                    result = ApplyItemPurchase(context, playerId, itemId, expectedPrice);
                    if (result == PurchaseResult.Success)
                    {
                        context.SaveChanges();
                        transaction.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"BuyItem failed: {ex}");
                return PurchaseResult.Error;
            }
            if (result == PurchaseResult.Success)
            {
                DataSync.Notify(DataChange.Players | DataChange.Inventory);
            }
            return result;
        }

        // Valida y aplica en memoria (sin guardar) la compra de un objeto sobre el contexto recibido
        private PurchaseResult ApplyItemPurchase(AppDbContext context, int playerId, int itemId, int expectedPrice)
        {
            Player? player = context.Players.FirstOrDefault(p => p.Id == playerId);
            if (player == null)
            {
                return PurchaseResult.PlayerNotFound;
            }
            if (!player.Alive)
            {
                return PurchaseResult.PlayerDead;
            }
            if (BattleSession.IsInBattle(playerId))
            {
                return PurchaseResult.InBattle;
            }
            Item? item = context.Items.Find(itemId);
            if (item == null)
            {
                return PurchaseResult.ItemNotFound;
            }
            if (item.Value <= 0)
            {
                return PurchaseResult.InvalidPrice;
            }
            if (item.Value != expectedPrice)
            {
                return PurchaseResult.PriceChanged;
            }
            if (player.Gold < item.Value)
            {
                return PurchaseResult.NotEnoughGold;
            }
            player.Gold -= item.Value;
            Inventario? row = context.Inventarios.FirstOrDefault(i => i.CharacterId == playerId && i.ItemId == itemId);
            if (row == null)
            {
                context.Inventarios.Add(new Inventario { CharacterId = playerId, ItemId = itemId, Quantity = 1 });
            }
            else
            {
                row.Quantity += 1;
            }
            return PurchaseResult.Success;
        }

        // Compra vida: recupera "amount" puntos de vida sin pasar de la vida maxima y cobra
        // ShopLogic.GetHealPrice(amount). El cobro y la curacion se guardan en una sola transaccion
        public PurchaseResult BuyHealth(int playerId, int amount)
        {
            PurchaseResult result;
            try
            {
                using (var context = new AppDbContext())
                using (var transaction = context.Database.BeginTransaction())
                {
                    result = ApplyHealthPurchase(context, playerId, amount);
                    if (result == PurchaseResult.Success)
                    {
                        context.SaveChanges();
                        transaction.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"BuyHealth failed: {ex}");
                return PurchaseResult.Error;
            }
            if (result == PurchaseResult.Success)
            {
                DataSync.Notify(DataChange.Players);
            }
            return result;
        }

        // Valida y aplica en memoria (sin guardar) la compra de vida sobre el contexto recibido
        private PurchaseResult ApplyHealthPurchase(AppDbContext context, int playerId, int amount)
        {
            Player? player = context.Players.FirstOrDefault(p => p.Id == playerId);
            if (player == null)
            {
                return PurchaseResult.PlayerNotFound;
            }
            if (!player.Alive)
            {
                return PurchaseResult.PlayerDead;
            }
            if (BattleSession.IsInBattle(playerId))
            {
                return PurchaseResult.InBattle;
            }
            int missing = player.MaxHp - player.Hp;
            if (missing <= 0)
            {
                return PurchaseResult.FullHealth;
            }
            if (amount <= 0 || amount > missing)
            {
                return PurchaseResult.InvalidAmount;
            }
            int price = ShopLogic.GetHealPrice(amount);
            if (player.Gold < price)
            {
                return PurchaseResult.NotEnoughGold;
            }
            player.Gold -= price;
            player.Hp += amount;
            return PurchaseResult.Success;
        }
    }
}
