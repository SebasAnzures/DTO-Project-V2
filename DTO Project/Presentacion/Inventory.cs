using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DTO_Project.Datos;
using DTO_Project.Modelo;
using DTO_Project.Negocio;

namespace DTO_Project.Presentacion
{
    // Muestra el inventario del jugador activo. Los datos se leen de la base de datos en cada
    // actualizacion; el formulario solo conserva lo que se ve en la tabla.
    public partial class Inventory : SyncedForm
    {
        // Se actualiza cuando cambian el inventario, los objetos, los elementos o el jugador
        protected override DataChange WatchedChanges
        {
            get
            {
                return DataChange.Players | DataChange.Items | DataChange.Elements
                    | DataChange.Inventory | DataChange.ActivePlayer;
            }
        }

        protected override bool RequiresActivePlayer
        {
            get { return true; }
        }

        // Configuracion inicial del formulario: tabla de solo lectura y primera carga del inventario
        public Inventory()
        {
            InitializeComponent();
            dgInventory.ReadOnly = true;
            dgInventory.AllowUserToAddRows = false;
            dgInventory.AllowUserToDeleteRows = false;
            dgInventory.RowHeadersVisible = false;
            dgInventory.MultiSelect = false;
            dgInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            LoadInventory();
        }

        // Id del registro de inventario seleccionado en la tabla (null si no hay seleccion).
        // El combate puede usarlo con DataInventory.GetInventoryEntry para recuperar el objeto
        public int? SelectedInventoryId
        {
            get
            {
                if (dgInventory.CurrentRow?.DataBoundItem is InventoryDTO selected)
                {
                    return selected.InventoryId;
                }
                return null;
            }
        }

        // Lee de la base de datos el objeto seleccionado (nombre, elemento, valor y cantidad actuales).
        // Devuelve null si no hay seleccion o el registro ya no pertenece al jugador activo
        internal InventoryDTO? GetSelectedEntry()
        {
            Player? player = ActivePlayerSession.GetActivePlayer();
            int? inventoryId = SelectedInventoryId;
            if (player == null || inventoryId == null)
            {
                return null;
            }
            return new DataInventory().GetInventoryEntry(player.Id, inventoryId.Value);
        }

        // Recarga el inventario cuando cambian los datos observados
        protected override void OnDataChanged(DataChange change)
        {
            LoadInventory();
        }

        // Lee de la base de datos el inventario del jugador activo y lo muestra
        private void LoadInventory()
        {
            // Se recuerda la fila seleccionada para conservarla despues de actualizar
            int? selectedId = SelectedInventoryId;
            Player? player = ActivePlayerSession.GetActivePlayer();
            dgInventory.DataSource = null;
            if (player == null)
            {
                // Sin jugador activo valido el formulario se cierra solo (ver SyncedForm)
                lbPlayer.Text = "No active player";
                return;
            }
            List<InventoryDTO> entries = new DataInventory().translateInventory(player.Id);
            dgInventory.DataSource = entries;
            ConfigureColumns();
            lbPlayer.Text = $"Player: {player.Name}   Gold: {player.Gold}   Items: {entries.Sum(e => e.Quantity)}";
            if (entries.Count == 0)
            {
                lbPlayer.Text += "   (inventory is empty)";
            }
            else if (selectedId.HasValue)
            {
                SelectInventoryRow(selectedId.Value);
            }
        }

        // Muestra solo las columnas utiles; los Id quedan ocultos pero disponibles en cada fila
        private void ConfigureColumns()
        {
            foreach (string hiddenColumn in new[] { "InventoryId", "ItemId", "ElementId" })
            {
                if (dgInventory.Columns.Contains(hiddenColumn))
                {
                    dgInventory.Columns[hiddenColumn].Visible = false;
                }
            }
            SetColumn("Name", "Item", 0);
            SetColumn("Element", "Element", 1);
            SetColumn("Value", "Value", 2);
            SetColumn("Quantity", "Quantity", 3);
        }

        // Cambia el encabezado y la posicion de una columna de la tabla (no hace nada si la columna no existe)
        private void SetColumn(string name, string header, int displayIndex)
        {
            if (!dgInventory.Columns.Contains(name))
            {
                return;
            }
            dgInventory.Columns[name].HeaderText = header;
            dgInventory.Columns[name].DisplayIndex = displayIndex;
        }

        // Vuelve a seleccionar un registro despues de recargar la tabla (si todavia existe)
        private void SelectInventoryRow(int inventoryId)
        {
            foreach (DataGridViewRow row in dgInventory.Rows)
            {
                if (row.DataBoundItem is InventoryDTO entry && entry.InventoryId == inventoryId)
                {
                    row.Selected = true;
                    dgInventory.CurrentCell = row.Cells["Name"];
                    return;
                }
            }
        }
    }
}
