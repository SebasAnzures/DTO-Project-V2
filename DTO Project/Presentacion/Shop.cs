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
    // Tienda del jugador activo. Al abrirse ofrece 3 objetos distintos elegidos al azar y permite comprar vida.
    // Los datos del jugador se leen de la base de datos en cada actualizacion; el formulario solo recuerda
    // los Id de los objetos que ofrece
    public partial class Shop : SyncedForm
    {
        // Id de los objetos que ofrece esta tienda (se eligen una sola vez al abrirla)
        private List<int> offeredIds = new List<int>();

        // true mientras se procesa una compra: evita compras duplicadas por varios clics
        private bool busy;

        // Se actualiza cuando cambian el jugador, el oro, los objetos o los elementos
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

        // Configuracion inicial: elige los objetos al azar y muestra los datos del jugador
        public Shop()
        {
            InitializeComponent();
            dgOffers.ReadOnly = true;
            dgOffers.AllowUserToAddRows = false;
            dgOffers.AllowUserToDeleteRows = false;
            dgOffers.RowHeadersVisible = false;
            dgOffers.MultiSelect = false;
            dgOffers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgOffers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            offeredIds = ShopLogic.PickRandomIds(new DataShop().GetAllItemIds(), ShopLogic.OfferCount, Random.Shared);
            ShowOffers();
            RefreshPlayer();
        }

        // Recarga las ofertas y los datos del jugador cuando cambian los datos observados.
        // Si hay una batalla en curso la tienda se cierra sola y no se vuelve a habilitar al terminarla: hay que abrirla de nuevo
        protected override void OnDataChanged(DataChange change)
        {
            if (BattleSession.IsAnyBattleActive)
            {
                Close();
                return;
            }
            ShowOffers();
            RefreshPlayer();
        }

        // Lee de la base de datos las ofertas actuales (precio y nombre al dia). Los objetos
        // que fueron eliminados del catalogo dejan de ofrecerse
        private void ShowOffers()
        {
            int? selectedId = (dgOffers.CurrentRow?.DataBoundItem as ShopOfferDTO)?.ItemId;
            List<ShopOfferDTO> offers = new DataShop().GetOffers(offeredIds);
            offeredIds = offers.Select(o => o.ItemId).ToList();
            dgOffers.DataSource = null;
            dgOffers.DataSource = offers;
            if (dgOffers.Columns.Contains("ItemId"))
            {
                dgOffers.Columns["ItemId"].Visible = false;
            }
            SetColumn("Name", "Item", 0);
            SetColumn("Element", "Element", 1);
            SetColumn("Price", "Price (gold)", 2);
            if (selectedId.HasValue)
            {
                foreach (DataGridViewRow row in dgOffers.Rows)
                {
                    if (row.DataBoundItem is ShopOfferDTO offer && offer.ItemId == selectedId.Value)
                    {
                        dgOffers.CurrentCell = row.Cells["Name"];
                        break;
                    }
                }
            }
            if (offers.Count == 0)
            {
                lbStatus.Text = "There are no items for sale right now.";
            }
            UpdateButtons();
        }

        // Cambia el encabezado y la posicion de una columna de la tabla de ofertas
        private void SetColumn(string name, string header, int displayIndex)
        {
            if (!dgOffers.Columns.Contains(name))
            {
                return;
            }
            dgOffers.Columns[name].HeaderText = header;
            dgOffers.Columns[name].DisplayIndex = displayIndex;
        }

        // Muestra el oro y la vida del jugador activo y ajusta el maximo de vida que se puede comprar
        private void RefreshPlayer()
        {
            Player? player = ActivePlayerSession.GetActivePlayer();
            if (player == null)
            {
                // Sin jugador activo valido el formulario se cierra solo (ver SyncedForm)
                lbPlayer.Text = "No active player";
                UpdateButtons();
                return;
            }
            lbPlayer.Text = $"Player: {player.Name}   Gold: {player.Gold}   HP: {player.Hp}/{player.MaxHp}";
            int missing = Math.Max(0, player.MaxHp - player.Hp);
            numHeal.Minimum = 0;
            numHeal.Maximum = missing;
            numHeal.Minimum = missing > 0 ? 1 : 0;
            numHeal.Value = Math.Min(Math.Max(numHeal.Value, numHeal.Minimum), numHeal.Maximum);
            lbHealInfo.Text = missing > 0
                ? $"Health points to recover (up to {missing})"
                : "Health is already full";
            UpdateHealPrice();
            UpdateButtons();
        }

        // Muestra el precio de la cantidad de vida elegida
        private void UpdateHealPrice()
        {
            lbHealPrice.Text = $"Price: {ShopLogic.GetHealPrice((int)numHeal.Value)} gold ({ShopLogic.GoldPerHp} gold per HP)";
        }

        // Habilita o deshabilita los botones de compra segun el estado actual
        private void UpdateButtons()
        {
            Player? player = ActivePlayerSession.GetActivePlayer();
            bool canBuy = !busy && player != null && !BattleSession.IsInBattle(player.Id);
            btnBuyItem.Enabled = canBuy && dgOffers.Rows.Count > 0;
            btnBuyHealth.Enabled = canBuy && numHeal.Maximum > 0;
        }

        // Al cambiar la cantidad de vida se recalcula el precio
        private void numHeal_ValueChanged(object sender, EventArgs e)
        {
            UpdateHealPrice();
        }

        // Compra una unidad del objeto seleccionado
        private void btnBuyItem_Click(object sender, EventArgs e)
        {
            if (busy)
            {
                return;
            }
            busy = true;
            UpdateButtons();
            try
            {
                Player? player = ActivePlayerSession.GetActivePlayer();
                if (player == null)
                {
                    MessageBox.Show(ShopLogic.GetMessage(PurchaseResult.PlayerNotFound), "Shop", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (dgOffers.CurrentRow?.DataBoundItem is not ShopOfferDTO offer)
                {
                    MessageBox.Show("Select an item first.", "Shop", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                PurchaseResult result = new DataShop().BuyItem(player.Id, offer.ItemId, offer.Price);
                if (result == PurchaseResult.Success)
                {
                    lbStatus.Text = $"You bought {offer.Name} for {offer.Price} gold.";
                    return;
                }
                MessageBox.Show(ShopLogic.GetMessage(result), "Shop", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (result == PurchaseResult.PriceChanged || result == PurchaseResult.ItemNotFound)
                {
                    ShowOffers();
                }
            }
            finally
            {
                busy = false;
                UpdateButtons();
            }
        }

        // Compra la cantidad de vida elegida
        private void btnBuyHealth_Click(object sender, EventArgs e)
        {
            if (busy)
            {
                return;
            }
            busy = true;
            UpdateButtons();
            try
            {
                Player? player = ActivePlayerSession.GetActivePlayer();
                if (player == null)
                {
                    MessageBox.Show(ShopLogic.GetMessage(PurchaseResult.PlayerNotFound), "Shop", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int amount = (int)numHeal.Value;
                int price = ShopLogic.GetHealPrice(amount);
                PurchaseResult result = new DataShop().BuyHealth(player.Id, amount);
                if (result == PurchaseResult.Success)
                {
                    lbStatus.Text = $"You recovered {amount} HP for {price} gold.";
                    return;
                }
                MessageBox.Show(ShopLogic.GetMessage(result), "Shop", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                RefreshPlayer();
            }
            finally
            {
                busy = false;
                UpdateButtons();
            }
        }
    }
}
