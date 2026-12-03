using System;
using System.Collections.Generic;
using System.Text;

namespace DTO_Project.Modelo
{
    internal class Player : Characters
    {
        public int Nivel { get; set; }
        public int Exp { get; set; }
        public int Gold { get; set; }
        public bool Alive { get; set; }
    }
}
