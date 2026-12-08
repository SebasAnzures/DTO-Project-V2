using System;
using System.Collections.Generic;
using System.Text;
using DTO_Project.Context;
using DTO_Project.Modelo;

namespace DTO_Project.Datos
{
    internal class DataInventory
    {

        public void SaveInventory(Inventario inventory)
        {
            using (var context = new Context.AppDbContext())
            {
                context.Inventarios.Add(inventory);
                context.SaveChanges();
            }
        }

        public List<Inventario> GetInventories()
        {
            using (var context = new Context.AppDbContext())
            {
                return context.Inventarios.ToList();
            }
        }

        public void DeleteInventory(int id)
        {
            using (var context = new Context.AppDbContext())
            {
                var inventory = context.Inventarios.Find(id);
                if (inventory != null)
                {
                    context.Inventarios.Remove(inventory);
                    context.SaveChanges();
                }
            }
        }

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
    }
}
                    
                
                    
