using System;
using System.Collections.Generic;
using System.Text;
using DTO_Project.Context;
using DTO_Project.Modelo;
using DTO_Project.Negocio;

namespace DTO_Project.Datos
{
    internal class DataInventory
    {

        // Guardamos un registro de inventario en la base de datos
        public void SaveInventory(Inventario inventory)
        {
            using (var context = new Context.AppDbContext())
            {
                context.Inventarios.Add(inventory);
                context.SaveChanges();
            }
            DataSync.Notify(DataChange.Inventory);
        }

        // Obtenemos todos los registros de inventario
        public List<Inventario> GetInventories()
        {
            using (var context = new Context.AppDbContext())
            {
                return context.Inventarios.ToList();
            }
        }

        // Eliminamos un registro de inventario y avisamos a los formularios
        public void DeleteInventory(int id)
        {
            bool deleted = false;
            using (var context = new Context.AppDbContext())
            {
                var inventory = context.Inventarios.Find(id);
                if (inventory != null)
                {
                    context.Inventarios.Remove(inventory);
                    context.SaveChanges();
                    deleted = true;
                }
            }
            if (deleted)
            {
                DataSync.Notify(DataChange.Inventory);
            }
        }

        // Obtenemos un registro de inventario por su Id (lista vacia si no existe)
        public List<Inventario> GetInventoryById(int id)
        {
            using (var context = new Context.AppDbContext())
            {
                var inventory = context.Inventarios.Find(id);
                if (inventory != null)
                {
                    return new List<Inventario> { inventory };
                }
            }
            return new List<Inventario>();
        }

        // Obtenemos los registros de inventario de un personaje
        public List<Inventario> GetInventoryByCharacter(int characterId)
        {
            using (var context = new Context.AppDbContext())
            {
                return context.Inventarios.Where(i => i.CharacterId == characterId).ToList();
            }
        }

        // Arma el DTO de un registro de inventario con los datos actuales de su objeto y su elemento
        private static InventoryDTO BuildInventoryDTO(Inventario row, Item item, Element? element)
        {
            return new InventoryDTO
            {
                InventoryId = row.Id,
                ItemId = item.Id,
                ElementId = item.Type,
                Name = item.Name,
                Element = element?.Name ?? "N/A",
                Value = item.Value,
                Quantity = row.Quantity
            };
        }

        // Traduce el inventario de un personaje a nombres legibles (objeto, elemento, valor y cantidad).
        // Solo incluye registros del personaje con cantidad positiva cuyo objeto todavia existe
        public List<InventoryDTO> translateInventory(int characterId)
        {
            using (var context = new Context.AppDbContext())
            {
                var rows = context.Inventarios.Where(i => i.CharacterId == characterId && i.Quantity > 0).ToList();
                var itemIds = rows.Select(r => r.ItemId).Distinct().ToList();
                var items = context.Items.Where(i => itemIds.Contains(i.Id)).ToDictionary(i => i.Id);
                var elements = context.Elements.ToDictionary(e => e.Id);
                var inventoryDTOs = new List<InventoryDTO>();
                foreach (var row in rows)
                {
                    if (items.TryGetValue(row.ItemId, out var item))
                    {
                        elements.TryGetValue(item.Type, out var element);
                        inventoryDTOs.Add(BuildInventoryDTO(row, item, element));
                    }
                }
                return inventoryDTOs.OrderBy(d => d.Name).ThenBy(d => d.InventoryId).ToList();
            }
        }

        // Recupera de la base de datos un registro de inventario con toda la informacion de su objeto
        // (nombre, elemento, valor, cantidad). Es lo que el combate debe usar para el objeto elegido.
        // Devuelve null si el registro no existe, no pertenece a ese personaje o ya no tiene unidades
        public InventoryDTO? GetInventoryEntry(int characterId, int inventoryId)
        {
            using (var context = new Context.AppDbContext())
            {
                var row = context.Inventarios.FirstOrDefault(i => i.Id == inventoryId && i.CharacterId == characterId && i.Quantity > 0);
                if (row == null)
                {
                    return null;
                }
                var item = context.Items.Find(row.ItemId);
                if (item == null)
                {
                    return null;
                }
                var element = context.Elements.Find(item.Type);
                return BuildInventoryDTO(row, item, element);
            }
        }

        // Agrega objetos al inventario de un jugador (suma a la cantidad si ya lo tiene).
        // Devuelve false si la cantidad no es valida o el jugador o el objeto no existen
        public bool AddItem(int characterId, int itemId, int quantity)
        {
            if (quantity <= 0)
            {
                return false;
            }
            using (var context = new Context.AppDbContext())
            {
                if (!context.Players.Any(p => p.Id == characterId) || !context.Items.Any(i => i.Id == itemId))
                {
                    return false;
                }
                var row = context.Inventarios.FirstOrDefault(i => i.CharacterId == characterId && i.ItemId == itemId);
                if (row == null)
                {
                    context.Inventarios.Add(new Inventario { CharacterId = characterId, ItemId = itemId, Quantity = quantity });
                }
                else
                {
                    row.Quantity += quantity;
                }
                context.SaveChanges();
            }
            DataSync.Notify(DataChange.Inventory);
            return true;
        }

        // Quita objetos del inventario de un jugador. Devuelve false si no tiene suficientes
        public bool RemoveItem(int characterId, int itemId, int quantity)
        {
            bool removed = false;
            if (quantity <= 0)
            {
                return false;
            }
            using (var context = new Context.AppDbContext())
            {
                var row = context.Inventarios.FirstOrDefault(i => i.CharacterId == characterId && i.ItemId == itemId);
                if (row != null && row.Quantity >= quantity)
                {
                    row.Quantity -= quantity;
                    if (row.Quantity == 0)
                    {
                        context.Inventarios.Remove(row);
                    }
                    context.SaveChanges();
                    removed = true;
                }
            }
            if (removed)
            {
                DataSync.Notify(DataChange.Inventory);
            }
            return removed;
        }
    }
}
