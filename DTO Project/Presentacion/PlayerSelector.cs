using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DTO_Project.Negocio;

namespace DTO_Project.Presentacion
{
    // Dialogo para elegir al jugador activo. Solo muestra jugadores vivos
    public partial class PlayerSelector : Form
    {
        // Elemento del ComboBox: Id del jugador y el texto que se muestra
        private sealed class PlayerOption
        {
            public int Id { get; set; }
            public string Display { get; set; } = string.Empty;
        }

        // Configuracion inicial del dialogo: carga los jugadores vivos
        public PlayerSelector()
        {
            InitializeComponent();
            LoadPlayers();
        }

        // Carga los jugadores vivos y deja seleccionado al jugador activo actual (si lo hay)
        private void LoadPlayers()
        {
            List<PlayerOption> options = ActivePlayerSession.GetSelectablePlayers()
                .Select(p => new PlayerOption
                {
                    Id = p.Id,
                    Display = $"{p.Name}  (Lv {p.Nivel} | HP {p.Hp} | ATK {p.Atk} | DEF {p.Def})"
                })
                .ToList();

            cbPlayers.DataSource = options;
            cbPlayers.DisplayMember = "Display";
            cbPlayers.ValueMember = "Id";

            int? currentId = ActivePlayerSession.ActivePlayerId;
            if (currentId.HasValue && options.Any(o => o.Id == currentId.Value))
            {
                cbPlayers.SelectedValue = currentId.Value;
            }
            btnSelect.Enabled = options.Count > 0;
        }

        // Intenta elegir al jugador seleccionado como jugador activo: no se puede durante una batalla ni con un jugador muerto o eliminado
        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (cbPlayers.SelectedValue is not int playerId)
            {
                MessageBox.Show("Select a player first.", "Select active player", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (ActivePlayerSession.ActivePlayerId != playerId && !ActivePlayerSession.CanChangeActivePlayer())
            {
                MessageBox.Show("The active player cannot be changed while a battle is in progress.", "Select active player", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!ActivePlayerSession.SetActivePlayer(playerId))
            {
                MessageBox.Show("This player is no longer available (it was deleted or is not alive).", "Select active player", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadPlayers();
                return;
            }
            DialogResult = DialogResult.OK;
        }
    }
}
