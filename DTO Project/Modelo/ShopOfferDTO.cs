using System;
using System.Collections.Generic;
using System.Text;

namespace DTO_Project.Modelo
{
    // Objeto de transferencia de datos para mostrar un objeto en venta en la tienda.
    // El precio es el valor del objeto (Item.Value) en el momento de mostrarlo
    internal class ShopOfferDTO
    {
        public int ItemId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Element { get; set; } = string.Empty;   // Nombre del elemento ("N/A" si ya no existe)
        public int Price { get; set; }
    }
}
