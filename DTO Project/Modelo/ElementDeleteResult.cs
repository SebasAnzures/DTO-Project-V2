using System;
using System.Collections.Generic;
using System.Text;

namespace DTO_Project.Modelo
{
    // Como termino la eliminacion de un elemento
    internal enum ElementDeleteStatus
    {
        Success,
        NotFound,         // El elemento ya no existe
        NoReplacement,    // Es el unico elemento: no hay a donde reasignar los enemigos y objetos, asi que no se elimina
        Error             // Fallo la base de datos: se deshizo todo y no cambio nada
    }

    // Resultado de eliminar un elemento: estado y, si se elimino, que se reasigno y a que elemento.
    // Es solo un resultado (no se guarda en la base de datos)
    internal class ElementDeleteResult
    {
        public ElementDeleteStatus Status { get; set; }
        public string ReplacementName { get; set; } = string.Empty;   // Elemento al que se reasignaron los enemigos y objetos
        public int EnemiesReassigned { get; set; }                    // Enemigos que usaban el elemento eliminado
        public int ItemsReassigned { get; set; }                      // Objetos que usaban el elemento eliminado
        public int MovesReassigned { get; set; }                      // Movimientos (tabla Moves) que usaban el elemento eliminado
        public int LinksCleared { get; set; }                         // Vinculos de otros elementos (ventaja, resistencia o inmunidad) que apuntaban al elemento eliminado

        // Mensaje para el usuario segun el resultado
        public string GetMessage()
        {
            switch (Status)
            {
                case ElementDeleteStatus.Success:
                    return $"Element deleted successfully.\n\nReassigned to {ReplacementName}: {EnemiesReassigned} enemy(ies) and {ItemsReassigned} item(s).";
                case ElementDeleteStatus.NotFound:
                    return "Element not found.";
                case ElementDeleteStatus.NoReplacement:
                    return "Cannot delete this element because it is the only one in the system. Enemies and items always need an element, so there must be another one to reassign them to.";
                default:
                    return "The element could not be deleted because of an unexpected error. Nothing was changed.";
            }
        }
    }
}
