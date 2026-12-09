using DTO_Project.Datos;
using DTO_Project.Modelo;
using DTO_Project.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq.Expressions;
using System.Numerics;
using System.Runtime.Serialization;
using System.Text;
using System.Windows.Forms;

namespace DTO_Project.Presentacion
{
    public partial class PlayerCRUD : SyncedForm
    {
        //Crea una instance de la clase DataPlayer para acceder a los métodos de la capa de datos
        DataPlayer dataPlayer = new DataPlayer();
        // Se actualiza cuando cambian los jugadores (por ejemplo, desde otro formulario)
        protected override DataChange WatchedChanges
        {
            get { return DataChange.Players; }
        }

        // Recarga las tablas y el ComboBox visibles cuando cambian los jugadores, conservando la seleccion actual
        protected override void OnDataChanged(DataChange change)
        {
            if (dataGridView1.Visible)
            {
                dgShow();
            }
            if (dgUpdate.Visible)
            {
                // Se conserva el jugador seleccionado en el ComboBox
                int? selectedId = cbUPlayer.SelectedValue as int?;
                cbUPlayer.DataSource = new DataPlayer().GetAllPlayers();
                cbUPlayer.DisplayMember = "Name";
                cbUPlayer.ValueMember = "Id";
                if (selectedId.HasValue)
                {
                    cbUPlayer.SelectedValue = selectedId.Value;
                }
                dgUpdate.DataSource = null;
                dgUpdate.DataSource = new DataPlayer().GetAllPlayers();
                OrderDGUpdate();
            }
        }
        //Configuracion inicial del formulario
        public PlayerCRUD()
        {
            InitializeComponent();
            HideAll();
            dgShow();
            dataGridView1.ReadOnly = true;
            dgUpdate.ReadOnly = true;
        }
        //Muestra el formulario de creación de jugador
        private void btnCreate_Click(object sender, EventArgs e)
        {
            HideAll();
            lbCName.Visible = true;
            lbCHp.Visible = true;
            lbCAtk.Visible = true;
            lbCDef.Visible = true;
            lbCStats.Visible = true;
            txtCName.Visible = true;
            numCAtk.Visible = true;
            numCDef.Visible = true;
            numCHp.Visible = true;
            btnCPlayer.Visible = true;
            btnCClean.Visible = true;
        }
        //Oculta todos los controles del formulario
        private void HideAll()
        {
            dataGridView1.Visible = false;
            lbCName.Visible = false;
            lbCHp.Visible = false;
            lbCAtk.Visible = false;
            lbCDef.Visible = false;
            lbCStats.Visible = false;
            txtCName.Visible = false;
            numCAtk.Visible = false;
            numCDef.Visible = false;
            numCHp.Visible = false;
            btnCPlayer.Visible = false;
            btnCClean.Visible = false;
            lbUNewName.Visible = false;
            cbUPlayer.Visible = false;
            txtUName.Visible = false;
            btnUUpdate.Visible = false;
            dgUpdate.Visible = false;
            btnDDelete.Visible = false;
        }
        //Muestra el DataGridView con todos los jugadores
        private void dgShow()
        {
            dataGridView1.Visible = true;
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = new DataPlayer().GetAllPlayers();
            OrderDGIndex();
        }
        //Muestra el formulario de lectura de jugadores
        private void btnRead_Click(object sender, EventArgs e)
        {
            HideAll();
            dgShow();
        }
        //Muestra el formulario de actualización de jugador
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            HideAll();
            lbUNewName.Visible = true;
            cbUPlayer.Visible = true;
            txtUName.Visible = true;
            btnUUpdate.Visible = true;
            dgUpdate.Visible = true;
            lbCName.Visible = true;
            dgUpdate.DataSource = null;

            cbUPlayer.DataSource = new DataPlayer().GetAllPlayers();
            cbUPlayer.DisplayMember = "Name";
            cbUPlayer.ValueMember = "Id";
            dgUpdate.DataSource = null;
            dgUpdate.DataSource = new DataPlayer().GetAllPlayers();
            OrderDGUpdate();

        }
        //Muestra el formulario de eliminación de jugador
        private void btnDelete_Click(object sender, EventArgs e)
        {
            HideAll();
            lbCName.Visible = true;
            cbUPlayer.Visible = true;
            dgUpdate.Visible = true;
            btnDDelete.Visible = true;
            dgUpdate.DataSource = null;

            cbUPlayer.DataSource = new DataPlayer().GetAllPlayers();
            cbUPlayer.DisplayMember = "Name";
            cbUPlayer.ValueMember = "Id";
            dgUpdate.DataSource = null;
            dgUpdate.DataSource = new DataPlayer().GetAllPlayers();

            OrderDGUpdate();
        }
        //Evento que se ejecuta al hacer clic en el botón de crear jugador
        private void btnCPlayer_Click(object sender, EventArgs e)
        {
            try
            {
                errorProvider1.Clear();
                Player player = new Player
                {
                    Name = txtCName.Text,
                    Hp = (int)numCHp.Value,
                    MaxHp = (int)numCHp.Value,
                    Atk = (int)numCAtk.Value,
                    Def = (int)numCDef.Value,
                    Nivel = 1,
                    Gold = 100,
                    Alive = true
                };
                if (new PlayerValidations().ValidatePlayer(player, errorProvider1, txtCName, lbCStats))
                {
                    dataPlayer.SavePlayer(player);
                    MessageBox.Show("Player created successfully!");
                    cleanAdd();
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        //Evento que se ejecuta al hacer clic en el botón de actualizar jugador
        private void btnUUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                int id = (int)cbUPlayer.SelectedValue;
                string newName = txtUName.Text;
                if (PlayerValidations.ValidatePlayerName(newName))
                {
                    dataPlayer.UpdatePlayer(newName, id);
                    MessageBox.Show("Player updated successfully!");
                    cleanUpdate();
                }
                else
                {
                    throw new ArgumentException("Invalid player name. Name must contain only letters and spaces.");
                }

            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //Limpia los campos del formulario de creación de jugador
        public void cleanAdd()
        {
            txtCName.Text = "";
            numCHp.Value = 1;
            numCAtk.Value = 1;
            numCDef.Value = 1;
            errorProvider1.Clear();
        }
        //Limpia los campos del formulario de actualización de jugador
        public void cleanUpdate()
        {
            txtUName.Text = "";
            cbUPlayer.DataSource = new DataPlayer().GetAllPlayers();
            cbUPlayer.DisplayMember = "Name";
            cbUPlayer.ValueMember = "Id";
            dgUpdate.DataSource = null;
            dgUpdate.DataSource = new DataPlayer().GetAllPlayers();

            OrderDGUpdate();
        }
        //Limpia los campos del formulario de creación de jugador
        private void btnCClean_Click(object sender, EventArgs e)
        {
            cleanAdd();

        }
        //Elimina al jugador seleccionado (no se permite si el jugador esta en una batalla)
        private void btnDDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbUPlayer.SelectedValue is int selectedPlayerId && BattleSession.IsInBattle(selectedPlayerId))
                {
                    MessageBox.Show("This player is in a battle and cannot be deleted.", "Delete player", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (MessageBox.Show("Are you sure you want to delete this player?", "Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    int id = (int)cbUPlayer.SelectedValue;
                    var playerToDelete = new DataPlayer().GetAllPlayers().FirstOrDefault(p => p.Id == id);
                    if (playerToDelete != null)
                    {
                        // Elimina al jugador y su inventario, y avisa a los demas formularios
                        dataPlayer.DeletePlayer(playerToDelete.Id);
                        MessageBox.Show("Player deleted successfully!");
                        cleanUpdate();
                    }
                    else
                    {
                        throw new ArgumentException("Selected player not found.");
                    }
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //Ordena las columnas del DataGridView de índice
        private void OrderDGIndex()
        {
            dataGridView1.Columns["Alive"].DisplayIndex = 0;
            dataGridView1.Columns["Name"].DisplayIndex = 1;
            dataGridView1.Columns["Nivel"].DisplayIndex = 2;
            dataGridView1.Columns["Id"].Visible = false;
        }
        //Ordena las columnas del DataGridView de actualización
        private void OrderDGUpdate()
        {
            dgUpdate.Columns["Alive"].DisplayIndex = 0;
            dgUpdate.Columns["Name"].DisplayIndex = 1;
            dgUpdate.Columns["Nivel"].DisplayIndex = 2;
            dgUpdate.Columns["Id"].Visible = false;
        }
    }
}
