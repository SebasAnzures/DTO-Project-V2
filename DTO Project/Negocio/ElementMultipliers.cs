using System;
using System.Collections.Generic;
using System.Text;
using DTO_Project.Datos;
using DTO_Project.Modelo;

namespace DTO_Project.Negocio
{
    // Logica de multiplicadores elementales. El combate (Combate) la usa para calcular el dano.
    // Se lee asi (segun las etiquetas de ElementCRUD):
    //   AdvantageId   = elemento contra el que este elemento es fuerte ("Strong Against")
    //   ResistanceId  = elemento al que este elemento resiste ("Resists")
    //   NullId        = elemento al que este elemento es inmune ("Nullifies")
    // Un vinculo que apunta al propio elemento significa "sin vinculo" (asi lo deja unlinkElement) y se ignora
    internal static class ElementMultipliers
    {
        public const double Weak = 1.5;
        public const double Normal = 1.0;
        public const double Resistant = 0.5;
        public const double Immune = 0.0;

        // Multiplicador de un ataque del elemento atacante contra un defensor del elemento defensor.
        // Si un mismo par tiene varios vinculos, gana el mas favorable al defensor (inmune, luego resistente, luego debil)
        public static double GetMultiplier(Element? attacker, Element? defender)
        {
            if (attacker == null || defender == null)
            {
                return Normal;
            }
            if (defender.NullId != defender.Id && defender.NullId == attacker.Id)
            {
                return Immune;
            }
            if (defender.ResistanceId != defender.Id && defender.ResistanceId == attacker.Id)
            {
                return Resistant;
            }
            if (attacker.AdvantageId != attacker.Id && attacker.AdvantageId == defender.Id)
            {
                return Weak;
            }
            return Normal;
        }

        // Igual que el anterior pero recibe solo los Id y consulta los elementos en la base de datos.
        // Si alguno de los elementos ya no existe el dano es normal
        public static double GetMultiplier(int attackerElementId, int defenderElementId)
        {
            List<Element> elements = new DataElement().GetAllElements();
            Element? attacker = elements.Find(e => e.Id == attackerElementId);
            Element? defender = elements.Find(e => e.Id == defenderElementId);
            return GetMultiplier(attacker, defender);
        }

        // Aplica un multiplicador a un dano base (redondeo normal; el dano nunca es negativo)
        public static int ApplyToDamage(int damage, double multiplier)
        {
            if (damage <= 0 || multiplier <= 0)
            {
                return 0;
            }
            return (int)Math.Round(damage * multiplier, MidpointRounding.AwayFromZero);
        }

        // Nombre del tipo de resistencia segun el multiplicador (Weak, Normal, Resistant o Immune)
        public static string GetLabel(double multiplier)
        {
            if (multiplier <= Immune)
            {
                return "Immune";
            }
            if (multiplier < Normal)
            {
                return "Resistant";
            }
            if (multiplier > Normal)
            {
                return "Weak";
            }
            return "Normal";
        }
    }
}
