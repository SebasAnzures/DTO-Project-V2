using System;
using System.Collections.Generic;
using System.Text;
using DTO_Project.Context;
using DTO_Project.Modelo;
using DTO_Project.Negocio;

namespace DTO_Project.Datos
{
    internal class dataItem
    {
        // Obtenemos todos los objetos de la base de datos
        public List<Item> GetItems()
        {
            using (var context = new AppDbContext())
            {
                var items = context.Items.ToList();
                return items;
            }
        }

        // Obtenemos los objetos con el nombre de su elemento en lugar de su Id (para mostrarlos en las tablas)
        public List<ItemDTO> translateItem()
        {
            using (var context = new AppDbContext())
            {
                var items = context.Items.ToList();
                var itemDTOs = new List<ItemDTO>();
                foreach (var item in items)
                {
                    var element = context.Elements.Find(item.Type);
                    var itemDTO = new ItemDTO
                    {
                        Name = item.Name,
                        Type = element?.Name ?? string.Empty,
                        Value = item.Value
                    };
                    itemDTOs.Add(itemDTO);
                }
                return itemDTOs;
            }
        }

        // Guardamos un objeto nuevo en la base de datos
        public void SaveItem(string name, int type, int value)
        {
            using (var context = new AppDbContext())
            {
                var item = new Item
                {
                    Name = name,
                    Type = type,
                    Value = value
                };
                context.Items.Add(item);
                context.SaveChanges();
                DataSync.Notify(DataChange.Items);
            }
        }

        // Actualizamos el nombre, elemento y valor de un objeto
        public void UpdateItem(int id, string name, int type, int value)
        {
            using (var context = new AppDbContext())
            {
                var item = context.Items.Find(id);
                if (item != null)
                {
                    item.Name = name;
                    item.Type = type;
                    item.Value = value;
                    context.SaveChanges();
                    DataSync.Notify(DataChange.Items);
                }
            }
        }

        // Eliminamos un objeto de la base de datos
        public void DeleteItem(int id)
        {
            using (var context = new AppDbContext())
            {
                var item = context.Items.Find(id);
                if (item != null)
                {
                    // Quitamos el objeto de los inventarios para no dejar registros huerfanos
                    context.Inventarios.RemoveRange(context.Inventarios.Where(i => i.ItemId == id));
                    context.Items.Remove(item);
                    context.SaveChanges();
                    DataSync.Notify(DataChange.Items | DataChange.Inventory);
                }
            }
        }
    }
}
