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

        public ElementDTO translateElement(Element element)
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var advantageElement = context.Elements.Find(element.AdvantageId);
                    var resistanceElement = context.Elements.Find(element.ResistanceId);
                    var nullifiesElement = context.Elements.Find(element.NullId);
                    return new ElementDTO
                    {
                        Name = element.Name,
                        Advantage = advantageElement?.Name ?? "N/A",
                        Resistance = resistanceElement?.Name ?? "N/A",
                        Nullifies = nullifiesElement?.Name ?? "N/A"
                    };
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error translating element: {ex.Message}");
                return null;
            }
        }
    }
}
