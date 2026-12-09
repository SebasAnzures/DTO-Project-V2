using System;
using System.Collections.Generic;
using System.Text;

namespace DTO_Project.Modelo
{
    // Puntos de estadisticas que gana un jugador al subir de nivel (suma de todos los niveles subidos).
    // Es solo un resultado de calculo (no se guarda en la base de datos): lo que se guarda son las estadisticas del jugador ya actualizadas
    internal class StatGains
    {
        public int Hp { get; set; }     // Puntos que aumentan la vida maxima (y la vida actual, para no curar al jugador)
        public int Atk { get; set; }    // Puntos que aumentan el ataque
        public int Def { get; set; }    // Puntos que aumentan la defensa

        // Suma de los tres aumentos
        public int Total
        {
            get { return Hp + Atk + Def; }
        }
    }
}
