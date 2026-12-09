using System;
using System.Collections.Generic;
using System.Text;

namespace DTO_Project.Modelo
{
    internal class Player : Characters
    {
        public int Nivel { get; set; }
        public int MaxHp { get; set; }   // Vida maxima: Hp es la vida actual y nunca debe pasar de este valor
        public int Exp { get; set; }
        public int Gold { get; set; }
        public bool Alive { get; set; }
    }
}
