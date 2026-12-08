using System;
using System.Collections.Generic;
using System.Text;
using DTO_Project.Context;
using DTO_Project.Modelo;

namespace DTO_Project.Datos
{
    internal class dataItem
    {
        public List<Item> GetItems()
        {
            using (var context = new AppDbContext())
            {
                var items = context.Items.ToList();
                return items;
            }
        }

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
    }
}
