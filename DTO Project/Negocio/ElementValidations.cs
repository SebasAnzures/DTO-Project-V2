using System;
using System.Collections.Generic;
using System.Text;
using DTO_Project.Modelo;
using DTO_Project.Datos;

namespace DTO_Project.Negocio
{
    internal class ElementValidations
    {
        public bool ValidateElementName(string name)
        {
            // Validar que el nombre no esté vacío y tenga al menos 3 caracteres
            if (string.IsNullOrWhiteSpace(name) || name.Length < 3)
            {
                return false;
            }
            // Validar que el nombre solo contenga letras y espacios
            foreach (char c in name)
            {
                if (!char.IsLetter(c) && !char.IsWhiteSpace(c))
                {
                    return false;
                }
            }
            return true;
        }
        public bool ValidateMinimumElements()
        {
            DataElement dataElement = new DataElement();
            List<Element> elements = dataElement.GetAllElements();
            
            if (elements.Count <= 3)
            {
                return false;
            }
            return true;
        }

        public bool unlinkElement(int elementId)
        {
            DataElement dataElement = new DataElement();
            List<Element> elements = dataElement.GetAllElements();
            foreach (var element in elements)
            {
                if (element.AdvantageId == elementId || element.ResistanceId == elementId || element.NullId == elementId)
                {
                    element.AdvantageId = element.Id; // Asignar el ID del elemento a sí mismo
                    element.ResistanceId = element.Id; // Asignar el ID del elemento a sí mismo
                    element.NullId = element.Id; // Asignar el ID del elemento a sí mismo
                    dataElement.UpdateElement(element); // Actualizar el elemento en la base de datos)
                }
            }
            List<Enemy> enemies = new DataEnemy().GetAllEnemies();
            foreach (var enemy in enemies)
            {
                if (enemy.ElementId == elementId)
                {
                    enemy.ElementId = enemy.ElementId; // Asignar el ID del elemento a sí mismo
                    new DataEnemy().UpdateEnemy(enemy); // Actualizar el enemigo en la base de datos
                }
            }
            return true; // El elemento no está vinculado a ningún otro elemento
        }
        public bool isElementValid(Element element, ErrorProvider errorProvider, TextBox txtName)
        {
            if (!ValidateElementName(element.Name))
            {
                errorProvider.SetError(txtName, "Invalid element name. Name must contain only letters and spaces and be at least 3 characters long.");
                throw new ArgumentException("Invalid element name.");
            }
            return true;
        }

        public bool isElementDeletable(int elementId, ErrorProvider errorProvider, ComboBox cbName)
        {
            DataElement dataElement = new DataElement();
            if (!ValidateMinimumElements())
            {
                errorProvider.SetError(cbName, $"Cannot delete this element because there must be at least 3 elements in the system. \n Current amount of elements: {dataElement.GetAllElements().Count}");
                throw new InvalidOperationException("Cannot delete this element because there must be at least 3 elements in the system.");
            }
            if (!unlinkElement(elementId))
            {
                errorProvider.SetError(cbName, "Cannot delete this element because it is linked to other elements.");
                throw new InvalidOperationException("Cannot delete this element because it is linked to other elements.");
            }
            
            return true;
        }
    }
}
