using System;
using System.Collections.Generic;
using System.Text;
using DTO_Project.Modelo;
using DTO_Project.Datos;

namespace DTO_Project.Negocio
{
    internal class ElementValidations
    {
        // Valida que el nombre del elemento no este vacio y tenga al menos 3 caracteres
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
        // Comprueba que haya mas de 3 elementos. Ya no se usa para eliminar (ahora basta con que exista otro elemento al que reasignar, ver isElementDeletable)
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

        // Version anterior de la desvinculacion: ya no se llama al eliminar. Ahora DataElement.DeleteElement desvincula y reasigna todo
        // dentro de una sola transaccion, asi no se modifica nada si la eliminacion no llega a hacerse. Deja sin vinculo (apuntando a si mismos) a los elementos que tenian el indicado como ventaja, resistencia o inmunidad; siempre devuelve true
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
        // Valida un elemento (nombre) y marca el error en el formulario si no es valido
        public bool isElementValid(Element element, ErrorProvider errorProvider, TextBox txtName)
        {
            if (!ValidateElementName(element.Name))
            {
                errorProvider.SetError(txtName, "Invalid element name. Name must contain only letters and spaces and be at least 3 characters long.");
                throw new ArgumentException("Invalid element name.");
            }
            return true;
        }

        // Indica si se puede eliminar un elemento y marca el error en el formulario si no.
        // Solo se impide si no existe ningun otro elemento: los enemigos y objetos del elemento eliminado se reasignan al primero disponible.
        // Esta comprobacion no modifica nada; la eliminacion y la reasignacion las hace DataElement.DeleteElement en una transaccion
        public bool isElementDeletable(int elementId, ErrorProvider errorProvider, ComboBox cbName)
        {
            DataElement dataElement = new DataElement();
            if (dataElement.GetFirstOtherElement(elementId) == null)
            {
                string message = new ElementDeleteResult { Status = ElementDeleteStatus.NoReplacement }.GetMessage();
                errorProvider.SetError(cbName, message);
                throw new InvalidOperationException(message);
            }
            return true;
        }
    }
}
