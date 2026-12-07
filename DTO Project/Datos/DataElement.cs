using System;
using System.Collections.Generic;
using System.Text;
using DTO_Project.Context;
using DTO_Project.Modelo;

namespace DTO_Project.Datos
{
    internal class DataElement
    {
        public void SaveElement(Element element)
        {
            using (var context = new AppDbContext())
            {
                context.Elements.Add(element);
                context.SaveChanges();
            }
            MessageBox.Show("Element saved successfully.");
        }

        public List<Element> GetAllElements()
        {
            using (var context = new AppDbContext())
            {
                return context.Elements.ToList();
            }
        }
    }
}
