using System;
using System.Collections.Generic;
using System.Text;
using DTO_Project.Context;
using DTO_Project.Modelo;
using DTO_Project.Negocio;

namespace DTO_Project.Datos
{
    internal class DataElement
    {
        ElementValidations elementValidations = new ElementValidations();
        // Guardamos un elemento en la base de datos
        public void SaveElement(Element element)
        {
            if (!elementValidations.ValidateElementName(element.Name))
            {
                MessageBox.Show("Invalid element data.");
                return;
            }

            using (var context = new AppDbContext())
            {
                context.Elements.Add(element);
                context.SaveChanges();
            }
            MessageBox.Show("Element saved successfully.");
        }
        // Obtenemos todos los elementos de la base de datos
        public List<Element> GetAllElements()
        {
            using (var context = new AppDbContext())
            {
                return context.Elements.ToList();
            }
        }
        // Traduce de ID al nombre del elemento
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
        // Actualizamos un elemento en la base de datos
        public void UpdateElement(Element element)
        {
            if (!elementValidations.ValidateElementName(element.Name))
            {
                MessageBox.Show("Invalid element data.");
                return;
            }
            using (var context = new AppDbContext())
            {
                var existingElement = context.Elements.Find(element.Id);
                if (existingElement != null)
                {
                    existingElement.Name = element.Name;
                    existingElement.AdvantageId = element.AdvantageId;
                    existingElement.ResistanceId = element.ResistanceId;
                    existingElement.NullId = element.NullId;
                    context.SaveChanges();
                    MessageBox.Show("Element updated successfully.");
                }
                else
                {
                    MessageBox.Show("Element not found.");
                }
            }
        }
        public void DeleteElement(int elementId)
        {
            using (var context = new AppDbContext())
            {
                var elementToDelete = context.Elements.Find(elementId);
                if (elementToDelete != null)
                {
                    context.Elements.Remove(elementToDelete);
                    context.SaveChanges();
                    MessageBox.Show("Element deleted successfully.");
                }
                else
                {
                    MessageBox.Show("Element not found.");
                }
            }
        }
    }
}
