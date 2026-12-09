using System;
using System.Collections.Generic;
using System.Text;

namespace DTO_Project.Negocio
{
    internal class ItemValidations
    {

        // Valida el nombre, el tipo y el valor de un objeto; si algo es invalido marca el error y lanza ArgumentException
        public bool ValidateItem(string name, int type, int value, ErrorProvider errorProvider, TextBox textBox)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                errorProvider.SetError(textBox, "Name cannot be empty or whitespace.");
                throw new ArgumentException("Name cannot be empty or whitespace.", nameof(name));
            }
            if (type <= 0)
            {
                errorProvider.SetError(textBox, "Type must be a positive integer.");
                throw new ArgumentException("Type must be a positive integer.", nameof(type));
            }
            if (value <= 0)
            {
                errorProvider.SetError(textBox, "Value must be a positive integer.");
                throw new ArgumentException("Value must be a positive integer.", nameof(value));
            }
            return true; // All validations passed
        }
    }
}
