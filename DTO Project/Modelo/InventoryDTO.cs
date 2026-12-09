using System;
using System.Collections.Generic;
using System.Text;

namespace DTO_Project.Modelo
{
    // Objeto de transferencia de datos para mostrar un registro del inventario (con nombres en lugar de IDs).
    // Los IDs permiten que otras partes (por ejemplo el combate) vuelvan a consultar la base de datos
    // para ese registro, objeto o elemento sin guardar copias.
    internal class InventoryDTO
    {
        public int InventoryId { get; set; }   // Id del registro en la tabla Inventarios
        public int ItemId { get; set; }        // Id del objeto en la tabla Items
        public int ElementId { get; set; }     // Id del elemento del objeto (Item.Type)
        public string Name { get; set; }
        public string Element { get; set; }    // Nombre del elemento ("N/A" si el elemento ya no existe)
        public int Value { get; set; }
        public int Quantity { get; set; }
    }
}
