using System;
using System.Collections.Generic;
using System.Text;

namespace DTO_Project.Modelo
{
    // Objeto de transferencia de datos (DTO) para representar un elemento en el juego
    public class ElementDTO
    {
        public string Name { get; set; }
        public string Advantage { get; set; }
        public string Resistance { get; set; }
        public string Nullifies { get; set; }
    }
}
