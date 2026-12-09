using System;
using System.Collections.Generic;
using System.Text;

namespace DTO_Project.Modelo
{
    // Resultado de sumar experiencia a un jugador: su nivel y experiencia finales y cuantos niveles subio.
    // Es solo un resultado de calculo (no se guarda en la base de datos)
    internal class ExperienceResult
    {
        public int Level { get; set; }          // Nivel final despues de aplicar la experiencia
        public int Exp { get; set; }            // Experiencia sobrante dentro del nivel final
        public int LevelsGained { get; set; }   // Niveles subidos con esta experiencia (0 si no subio ninguno)
    }
}
