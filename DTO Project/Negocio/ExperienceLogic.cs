using System;
using System.Collections.Generic;
using System.Text;
using DTO_Project.Modelo;

namespace DTO_Project.Negocio
{
    // Formulas de la progresion de nivel. Son funciones puras (no leen ni escriben la base de datos):
    // DataBattle las usa al entregar la experiencia de una victoria y el formulario Stats las usa para mostrar el progreso,
    // asi la regla esta escrita en un solo lugar.
    //
    // EXPERIENCIA NECESARIA PARA SUBIR DE NIVEL
    //   exp necesaria (nivel n -> n + 1) = ExpBase * n ^ ExpExponent        (redondeada, minimo 1)
    //   Parametros: ExpBase = 30, ExpExponent = 1.5, MaxLevel = 99. Cambiando estas constantes cambia toda la progresion.
    //
    // POR QUE ESTOS VALORES (equilibrio con las recompensas de CombatLogic)
    //   Recompensa de experiencia = (total base del enemigo * nivel del enemigo) / 2, y el enemigo tiene casi el nivel del jugador
    //   (nivel del jugador +-3). Con un enemigo tipico de total base 30 se ganan unos 15 * nivel de EXP por victoria.
    //   Victorias necesarias para subir de nivel = ExpBase * n ^ 1.5 / (15 * n) = 2 * n ^ 0.5, es decir:
    //     nivel 1 -> 2 : 2 victorias       nivel 10 -> 11 : 6 victorias      nivel 50 -> 51 : 14 victorias
    //     nivel 5 -> 6 : 4-5 victorias      nivel 20 -> 21 : 9 victorias      nivel 98 -> 99 : 20 victorias
    //   - Los primeros niveles son rapidos (2 victorias, no hay muro al empezar).
    //   - La cantidad de victorias crece despacio con el nivel (exponente > 1 pero menor que 2), asi los niveles altos
    //     cuestan mas sin volverse inalcanzables, y nunca se necesita la misma experiencia dos veces seguidas.
    //   - Un exponente de 1.0 haria que cada nivel costara siempre las mismas victorias; uno de 2.0 haria el avance demasiado lento.
    //
    // SUBIDA DE NIVEL (AddExperience)
    //   Se suma la experiencia ganada y mientras la experiencia alcance para el siguiente nivel se descuenta su costo y se sube un nivel.
    //   La experiencia sobrante se conserva, y si alcanza para varios niveles se suben todos de una vez.
    //   En MaxLevel el jugador ya no sube de nivel; la experiencia que gane se sigue acumulando (nunca se pierde).
    //
    // MEJORA DE ESTADISTICAS AL SUBIR DE NIVEL (RollStatGains)
    //   Por cada nivel subido, la vida maxima, el ataque y la defensa aumentan cada uno un valor aleatorio entre
    //   MinStatGainPerLevel (0) y MaxStatGainPerLevel (5), tirado por separado para cada estadistica y para cada nivel.
    //   Si se suben varios niveles de una vez se tiran los dados una vez por nivel. DataBattle guarda las mejoras en la misma
    //   transaccion que el nivel, y el aumento de vida maxima tambien se suma a la vida actual (subir de nivel no cura).
    internal static class ExperienceLogic
    {
        // Experiencia base: lo que cuesta pasar del nivel 1 al 2
        public const int ExpBase = 30;

        // Exponente de la curva: cuanto mas grande, mas rapido sube el costo de cada nivel
        public const double ExpExponent = 1.5;

        // Nivel maximo que se puede alcanzar
        public const int MaxLevel = 99;

        // Mejora minima de cada estadistica (vida maxima, ataque y defensa) por cada nivel subido
        public const int MinStatGainPerLevel = 0;

        // Mejora maxima de cada estadistica (vida maxima, ataque y defensa) por cada nivel subido
        public const int MaxStatGainPerLevel = 5;

        // Experiencia que cuesta pasar de este nivel al siguiente. Un nivel menor que 1 se trata como 1
        public static int GetExpForNextLevel(int level)
        {
            int safeLevel = Math.Max(1, level);
            double needed = ExpBase * Math.Pow(safeLevel, ExpExponent);
            return (int)Math.Max(1, Math.Round(Math.Min(needed, int.MaxValue), MidpointRounding.AwayFromZero));
        }

        // Indica si el nivel ya es el maximo (no hay siguiente nivel)
        public static bool IsMaxLevel(int level)
        {
            return level >= MaxLevel;
        }

        // Porcentaje (0 a 100) de la experiencia actual respecto a la necesaria para el siguiente nivel.
        // En el nivel maximo siempre es 100 y una experiencia sobrante nunca pasa de 100
        public static int GetProgressPercent(int level, int currentExp)
        {
            if (IsMaxLevel(level))
            {
                return 100;
            }
            long needed = GetExpForNextLevel(level);
            long percent = Math.Max(0, (long)currentExp) * 100 / needed;
            return (int)Math.Min(100, percent);
        }

        // Calcula las mejoras de estadisticas por subir los niveles indicados: por cada nivel y por cada estadistica
        // (vida maxima, ataque y defensa) se elige al azar un valor entre MinStatGainPerLevel y MaxStatGainPerLevel (ambos incluidos).
        // Con 0 niveles (o menos) no hay mejoras
        public static StatGains RollStatGains(int levelsGained, Random random)
        {
            StatGains gains = new StatGains();
            for (int level = 0; level < levelsGained; level++)
            {
                gains.Hp += random.Next(MinStatGainPerLevel, MaxStatGainPerLevel + 1);
                gains.Atk += random.Next(MinStatGainPerLevel, MaxStatGainPerLevel + 1);
                gains.Def += random.Next(MinStatGainPerLevel, MaxStatGainPerLevel + 1);
            }
            return gains;
        }

        // Suma experiencia a un jugador y sube todos los niveles que alcance. Conserva la experiencia sobrante.
        // La experiencia ganada negativa se ignora y un nivel menor que 1 se trata como 1
        public static ExperienceResult AddExperience(int level, int currentExp, int gainedExp)
        {
            int startLevel = Math.Max(1, level);
            int currentLevel = startLevel;
            long exp = (long)Math.Max(0, currentExp) + Math.Max(0, gainedExp);
            while (!IsMaxLevel(currentLevel))
            {
                int needed = GetExpForNextLevel(currentLevel);
                if (exp < needed)
                {
                    break;
                }
                exp -= needed;
                currentLevel++;
            }
            return new ExperienceResult
            {
                Level = currentLevel,
                Exp = (int)Math.Min(int.MaxValue, exp),
                LevelsGained = currentLevel - startLevel
            };
        }
    }
}
