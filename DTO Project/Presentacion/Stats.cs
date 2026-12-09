using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DTO_Project.Modelo;
using DTO_Project.Negocio;

namespace DTO_Project.Presentacion
{
    // Muestra las estadisticas del jugador activo (nivel, experiencia y progreso, oro, vida y estado) y permite cambiarlo.
    // No guarda datos del jugador: en cada actualizacion los lee de la base de datos, asi siempre muestra
    // el nivel y la experiencia reales, tambien justo despues de ganar una batalla.
    public partial class Stats : SyncedForm
    {
        // Jugador y nivel que se mostraron en la ultima actualizacion: sirven para detectar que el MISMO jugador subio de nivel
        private int? shownPlayerId;
        private int shownLevel;

        // Vida maxima, ataque y defensa de la ultima actualizacion: al subir de nivel la diferencia es lo que mejoraron
        private int shownMaxHp;
        private int shownAtk;
        private int shownDef;

        protected override DataChange WatchedChanges
        {
            get { return DataChange.Players | DataChange.ActivePlayer; }
        }

        protected override bool RequiresActivePlayer
        {
            get { return true; }
        }

        // Configuracion inicial del formulario y primera carga de las estadisticas
        public Stats()
        {
            InitializeComponent();
            LoadStats();
        }

        // Vuelve a leer y mostrar las estadisticas cuando cambian el jugador o sus datos
        protected override void OnDataChanged(DataChange change)
        {
            LoadStats();
        }

        // Lee al jugador activo de la base de datos y muestra sus datos actuales.
        // La experiencia necesaria y el progreso salen de ExperienceLogic, la misma formula que usa el combate al subir de nivel
        private void LoadStats()
        {
            Player? player = ActivePlayerSession.GetActivePlayer();
            if (player == null)
            {
                // Sin jugador activo valido el formulario se cierra solo (ver SyncedForm)
                return;
            }
            int level = Math.Max(1, player.Nivel);
            bool leveledUp = shownPlayerId == player.Id && level > shownLevel;
            // Mejoras de estadisticas desde la ultima actualizacion (solo se muestran cuando el mismo jugador sube de nivel)
            StatGains gained = new StatGains
            {
                Hp = Math.Max(0, player.MaxHp - shownMaxHp),
                Atk = Math.Max(0, player.Atk - shownAtk),
                Def = Math.Max(0, player.Def - shownDef)
            };
            shownPlayerId = player.Id;
            shownLevel = level;
            shownMaxHp = player.MaxHp;
            shownAtk = player.Atk;
            shownDef = player.Def;

            bool maxLevel = ExperienceLogic.IsMaxLevel(level);
            int needed = ExperienceLogic.GetExpForNextLevel(level);
            lbValName.Text = player.Name;
            lbValLevel.Text = maxLevel ? $"{level} (max)" : level.ToString();
            lbValExp.Text = player.Exp.ToString();
            lbValExpNeeded.Text = maxLevel ? "max level" : needed.ToString();
            ShowExpProgress(level, player.Exp, needed, maxLevel);
            lbValGold.Text = player.Gold.ToString();
            lbValHp.Text = $"{player.Hp} / {player.MaxHp}";
            lbValAtk.Text = player.Atk.ToString();
            lbValDef.Text = player.Def.ToString();
            lbValStatus.Text = player.Alive ? "Alive" : "Dead";

            // El aviso de subida de nivel solo aparece cuando el jugador que se muestra sube de nivel; al cambiar de jugador desaparece
            lbLevelUp.Text = $"Level up! Now level {level}. {Combate.DescribeGains(gained)}";
            lbLevelUp.Visible = leveledUp;
        }

        // Actualiza la barra y el porcentaje de experiencia. En el nivel maximo la barra queda llena;
        // si el valor guardado fuera mayor que el necesario (datos antiguos) la barra se queda al 100% sin error
        private void ShowExpProgress(int level, int exp, int needed, bool maxLevel)
        {
            // Primero se baja el valor para que cambiar el maximo nunca deje el valor por encima de el
            pbExp.Value = 0;
            pbExp.Maximum = maxLevel ? 1 : Math.Max(1, needed);
            pbExp.Value = maxLevel ? 1 : Math.Min(Math.Max(0, exp), pbExp.Maximum);
            lbValExpPercent.Text = $"{ExperienceLogic.GetProgressPercent(level, exp)}%";
        }

        // Abre el selector; si el usuario elige otro jugador, todos los formularios se actualizan por DataSync.
        // No se puede cambiar de jugador mientras exista una batalla en curso
        private void btnChange_Click(object sender, EventArgs e)
        {
            if (!ActivePlayerSession.CanChangeActivePlayer())
            {
                MessageBox.Show("The active player cannot be changed while a battle is in progress.", "Change active player", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (PlayerSelector selector = new PlayerSelector())
            {
                selector.ShowDialog(this);
            }
        }
    }
}
