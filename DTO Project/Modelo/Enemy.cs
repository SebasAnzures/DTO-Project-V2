using System;
using System.Collections.Generic;
using System.Text;

namespace DTO_Project.Modelo
{
    // Objaeto de enemigos, hereda de Characters y tiene un atributo adicional para el elemento
    internal class Enemy : Characters
    {
        public int ElementId { get; set; }
    }
}
