using System;
using System.Collections.Generic;
using System.Text;
using DTO_Project.Modelo;

namespace DTO_Project.Negocio
{
    // Formulas del combate. Son funciones puras (no leen ni escriben la base de datos),
    // 
    //
    // ESCALADO DE ENEMIGOS
    //   nivel del enemigo = nivel del jugador + un valor aleatorio entre -LevelRange y +LevelRange (minimo 1)
    //   factor de escala  = 1 + StatGrowthPerLevel * (nivel del enemigo - 1)
    //   estadistica       = estadistica base * factor de escala (redondeada, minimo 1 si la base era positiva)
    // El incremento es proporcional al nivel y siempre parte de las estadisticas base guardadas en la base de datos.
    //
    // DAGNO
    //   dagno base  = poder de ataque - defensa del objetivo (minimo 1)
    //   dagno final = dagno base * multiplicador elemental (Weak 1.5, Normal 1.0, Resistant 0.5, Immune 0), redondeado
    //   poder de ataque: ataque normal = ATK del jugador; ataque con objeto = ATK del jugador + Value del objeto
    //   ataque del enemigo = ATK escalado del enemigo, sin multiplicador (el jugador no tiene elemento)
    // El minimo de 1 se aplica antes del multiplicador: solo un enemigo inmune puede recibir 0 de dano.
    //
    // RECOMPENSAS (solo al derrotar al enemigo; se calculan con las estadisticas BASE guardadas en la base de datos,
    // nunca con las estadisticas escaladas de la batalla; "total base" = HP + ATK + DEF base del enemigo)
    //   oro        = (total base / 2) * factor de escala del nivel del enemigo      (el factor es el mismo de las estadisticas)
    //   experiencia = (total base * nivel del enemigo) / 2
    //   ambas se redondean, valen como minimo 1 y como maximo MaxReward
    // Ejemplo: total base 30, nivel 1 -> 15 de oro y 15 de EXP; total base 30, nivel 10 -> 29 de oro y 150 de EXP.
    // El oro crece despacio (+10% por nivel) para no inflar la economia de la tienda (curar 1 HP cuesta 2 de oro);
    // la experiencia crece con el nivel igual que lo hara el costo de subir de nivel, asi el ritmo de progreso se mantiene.
    internal static class CombatLogic
    {
        // El nivel del enemigo puede ser hasta este numero de niveles menor o mayor que el del jugador
        public const int LevelRange = 5;

        // Cada nivel por encima de 1 aumenta las estadisticas base un 10% (nivel 1 = x1.0, nivel 11 = x2.0)
        public const double StatGrowthPerLevel = 0.50;

        // Tope de seguridad para una sola recompensa (evita valores absurdos si un enemigo tiene estadisticas enormes)
        public const int MaxReward = 100000;

        // Elige el nivel del enemigo: al azar entre (nivel del jugador - LevelRange) y (nivel del jugador + LevelRange), nunca menor que 1
        public static int PickEnemyLevel(int playerLevel, Random random)
        {
            int level = Math.Max(1, playerLevel) + random.Next(-LevelRange, LevelRange + 1);
            return Math.Max(1, level);
        }

        // Factor por el que se multiplican las estadisticas base de un enemigo de ese nivel
        public static double GetStatFactor(int level)
        {
            return 1.0 + StatGrowthPerLevel * (Math.Max(1, level) - 1);
        }

        // Escala una estadistica base. Una base de 0 (o negativa) se queda en 0; una base positiva nunca baja de 1
        public static int ScaleStat(int baseValue, int level)
        {
            if (baseValue <= 0)
            {
                return 0;
            }
            int scaled = (int)Math.Round(baseValue * GetStatFactor(level), MidpointRounding.AwayFromZero);
            return Math.Max(1, scaled);
        }

        // Calcula el dano de un ataque: (poder - defensa, minimo 1) por el multiplicador elemental
        public static int CalculateDamage(int attackPower, int defense, double multiplier)
        {
            int baseDamage = Math.Max(1, attackPower - Math.Max(0, defense));
            return ElementMultipliers.ApplyToDamage(baseDamage, multiplier);
        }

        // Oro que se gana al derrotar a un enemigo: la mitad del total de estadisticas base por el factor de escala de su nivel
        public static int CalculateGoldReward(int baseStatsTotal, int enemyLevel)
        {
            double gold = Math.Max(0, baseStatsTotal) / 2.0 * GetStatFactor(enemyLevel);
            return ClampReward(gold);
        }

        // Experiencia que se gana al derrotar a un enemigo: el total de estadisticas base por su nivel, entre 2
        public static int CalculateExpReward(int baseStatsTotal, int enemyLevel)
        {
            double exp = Math.Max(0, baseStatsTotal) * (double)Math.Max(1, enemyLevel) / 2.0;
            return ClampReward(exp);
        }

        // Redondea una recompensa y la deja entre 1 y MaxReward
        private static int ClampReward(double value)
        {
            int reward = (int)Math.Round(Math.Min(value, MaxReward), MidpointRounding.AwayFromZero);
            return Math.Max(1, reward);
        }

        // Crea la version del enemigo para una batalla a partir del enemigo base y el nivel elegido.
        // No modifica el enemigo recibido. La vida nunca es menor que 1 para que la batalla sea valida
        public static BattleEnemy CreateScaledEnemy(Enemy baseEnemy, int level)
        {
            int safeLevel = Math.Max(1, level);
            int maxHp = Math.Max(1, ScaleStat(baseEnemy.Hp, safeLevel));
            return new BattleEnemy
            {
                BaseEnemyId = baseEnemy.Id,
                Name = baseEnemy.Name,
                ElementId = baseEnemy.ElementId,
                Level = safeLevel,
                MaxHp = maxHp,
                Hp = maxHp,
                Atk = ScaleStat(baseEnemy.Atk, safeLevel),
                Def = ScaleStat(baseEnemy.Def, safeLevel),
                BaseStatsTotal = Math.Max(0, baseEnemy.Hp) + Math.Max(0, baseEnemy.Atk) + Math.Max(0, baseEnemy.Def)
            };
        }
    }
}
