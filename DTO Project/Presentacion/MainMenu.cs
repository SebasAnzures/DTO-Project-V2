using DTO_Project.Modelo;
using DTO_Project.Negocio;
using DTO_Project.Presentacion;

namespace DTO_Project
{
    public partial class MainMenu : SyncedForm
    {
        // El menu se actualiza cuando cambia el jugador activo o sus datos
        protected override DataChange WatchedChanges
        {
            get { return DataChange.Players | DataChange.ActivePlayer; }
        }

        // Configuracion inicial del formulario principal
        public MainMenu()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            UpdateActivePlayerLabel();
        }

        // Actualiza la etiqueta del jugador activo cuando cambian los datos observados
        protected override void OnDataChanged(DataChange change)
        {
            UpdateActivePlayerLabel();
        }

        // Muestra en el menu quien es el jugador activo
        private void UpdateActivePlayerLabel()
        {
            Player? player = ActivePlayerSession.GetActivePlayer();
            if (player == null)
            {
                lbActivePlayer.Text = "Active player: none";
            }
            else
            {
                lbActivePlayer.Text = $"Active player: {player.Name} (Lv {player.Nivel})";
            }
        }

        // Abre un formulario hijo; si ya habia una instancia abierta la cierra antes
        private void ShowSingleForm<T>() where T : Form, new()
        {
            var existingForm = Application.OpenForms.OfType<T>().FirstOrDefault();
            existingForm?.Close();
            T form = new T();
            form.MdiParent = this;
            form.Show();
        }

        // Verifica que haya un jugador vivo seleccionado (Tienda, Inventario, Combate y Estadisticas lo exigen).
        // Si no lo hay avisa que primero debe seleccionarse uno y deja elegirlo manualmente; nunca se elige uno automaticamente.
        // Devuelve false (y el formulario no se abre) si el usuario no elige a nadie o no hay jugadores vivos disponibles
        private bool EnsureActivePlayer()
        {
            if (ActivePlayerSession.GetActivePlayer() != null)
            {
                return true;
            }
            if (ActivePlayerSession.GetSelectablePlayers().Count == 0)
            {
                MessageBox.Show(ActivePlayerSession.NoAlivePlayersMessage, "No active player", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            if (MessageBox.Show(ActivePlayerSession.NoActivePlayerMessage + "\n\nDo you want to select one now?", "No active player", MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
            {
                return false;
            }
            using (PlayerSelector selector = new PlayerSelector())
            {
                return selector.ShowDialog(this) == DialogResult.OK;
            }
        }

        // Evento para cerrar la aplicacion
        private void btnExit_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }



        // Evento de carga del formulario principal (no necesita acciones adicionales)
        private void MainMenu_Load(object sender, EventArgs e)
        {

        }
        // Evento para abrir el formulario de CRUD de jugadores (no se puede abrir mientras haya una batalla en curso)
        private void btnPlayer_Click(object sender, EventArgs e)
        {
            if (BattleSession.IsAnyBattleActive)
            {
                MessageBox.Show("Players cannot be managed while a battle is in progress.", "Players", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            ShowSingleForm<PlayerCRUD>();
        }
        // Evento para abrir el formulario de CRUD de enemigos
        private void btnEnemy_Click(object sender, EventArgs e)
        {
            ShowSingleForm<EnemyCRUD>();
        }
        // Evento para abrir el formulario de CRUD de elementos
        private void btnElement_Click(object sender, EventArgs e)
        {
            ShowSingleForm<ElementCRUD>();
        }

        // Evento para abrir el formulario de CRUD de objetos
        private void btnItems_Click(object sender, EventArgs e)
        {
            ShowSingleForm<ItemCRUD>();
        }

        // Requiere jugador activo
        private void btnInventory_Click(object sender, EventArgs e)
        {
            if (!EnsureActivePlayer())
            {
                return;
            }
            ShowSingleForm<Inventory>();
        }

        // Requiere jugador activo
        private void btnStats_Click(object sender, EventArgs e)
        {
            if (!EnsureActivePlayer())
            {
                return;
            }
            ShowSingleForm<Stats>();
        }

        // Requiere jugador activo. Abre la tienda del jugador activo (no se puede usar durante una batalla)
        private void btnShop_Click(object sender, EventArgs e)
        {
            if (!EnsureActivePlayer())
            {
                return;
            }
            Player? shopper = ActivePlayerSession.GetActivePlayer();
            if (shopper != null && BattleSession.IsInBattle(shopper.Id))
            {
                MessageBox.Show(ShopLogic.GetMessage(PurchaseResult.InBattle), "Shop", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            ShowSingleForm<Shop>();
        }

        // Requiere jugador activo. Inicia una batalla contra un enemigo al azar.
        // Si ya hay una batalla abierta solo se trae al frente. La tienda y el CRUD de jugadores abiertos
        // los cierra Battle.Begin cuando la batalla ya empezo
        private void btnBattle_Click(object sender, EventArgs e)
        {
            if (!EnsureActivePlayer())
            {
                return;
            }
            Battle? openBattle = Application.OpenForms.OfType<Battle>().FirstOrDefault();
            if (openBattle != null)
            {
                openBattle.Activate();
                return;
            }
            Battle form = new Battle();
            if (!form.Begin())
            {
                form.Dispose();
                return;
            }
            form.MdiParent = this;
            form.Show();
        }

#if DEBUG
        // Solo en Debug: Ctrl+Shift+F12 ejecuta la prueba de sincronizacion (ver SyncSelfTest)
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.Shift | Keys.F12))
            {
                SyncSelfTest.Run(this);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
#endif
    }
}
