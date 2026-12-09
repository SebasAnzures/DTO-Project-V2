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
    // Formulario de batalla del jugador activo. Al iniciar elige un enemigo al azar de la base de datos
    // y genera una version escalada segun el nivel del jugador (ver CombatLogic).
    // El formulario solo recuerda el Id del jugador y el enemigo escalado de esta batalla;
    // los datos del jugador se leen de la base de datos en cada actualizacion.
    public partial class Battle : SyncedForm
    {
        // Batalla en curso con su enemigo escalado (null hasta que la batalla empieza)
        private Combate? combat;

        // true mientras se procesa un turno: evita turnos duplicados por varios clics
        private bool busy;

        // Id del jugador que esta peleando (null si la batalla no esta registrada en BattleSession)
        private int? battlePlayerId;

        // Si es true no se muestran cuadros de mensaje al terminar la batalla ni al negarse a iniciarla sin jugador activo (lo usa solo la prueba automatica)
        internal bool SuppressDialogs { get; set; }

        // Indica si hay una batalla sin terminar; mientras sea true el formulario no se puede cerrar
        internal bool IsBattleOngoing
        {
            get { return combat != null && !combat.IsFinished; }
        }

        // Se actualiza cuando cambian el jugador, el inventario, los objetos o los elementos
        protected override DataChange WatchedChanges
        {
            get
            {
                return DataChange.Players | DataChange.Items | DataChange.Elements
                    | DataChange.Inventory | DataChange.ActivePlayer;
            }
        }

        // Configuracion inicial del formulario: tabla de objetos de solo lectura y botones segun el estado de la batalla
        public Battle()
        {
            InitializeComponent();
            dgItems.ReadOnly = true;
            dgItems.AllowUserToAddRows = false;
            dgItems.AllowUserToDeleteRows = false;
            dgItems.RowHeadersVisible = false;
            dgItems.MultiSelect = false;
            dgItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            UpdateButtons();
        }

        // Inicia la batalla: valida al jugador activo, lo registra en BattleSession y genera el enemigo escalado.
        // Devuelve false (y avisa al usuario) si no se puede iniciar. Si devuelve true el formulario ya puede mostrarse.
        // Tambien se usa para empezar una batalla nueva despues de ganar; si algo falla el jugador no queda marcado en combate
        public bool Begin()
        {
            if (IsBattleOngoing)
            {
                return false;
            }
            Player? player = ActivePlayerSession.GetActivePlayer();
            if (player == null)
            {
                if (!SuppressDialogs)
                {
                    MessageBox.Show(ActivePlayerSession.NoActivePlayerMessage, "Battle", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return false;
            }
            if (player.Hp <= 0)
            {
                MessageBox.Show("The player has no health left. Recover health in the shop before fighting.", "Battle", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            if (!BattleSession.TryStart(player.Id))
            {
                MessageBox.Show("This player is already in a battle.", "Battle", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            int? previousPlayerId = battlePlayerId;
            battlePlayerId = player.Id;
            try
            {
                Enemy? baseEnemy = new DataBattle().GetRandomEnemy(Random.Shared);
                if (baseEnemy == null)
                {
                    BattleSession.End(player.Id);
                    battlePlayerId = previousPlayerId;
                    MessageBox.Show("There are no enemies in the database. Create one in the Enemies section first.", "Battle", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                int enemyLevel = CombatLogic.PickEnemyLevel(player.Nivel, Random.Shared);
                BattleEnemy enemy = CombatLogic.CreateScaledEnemy(baseEnemy, enemyLevel);
                combat = new Combate(player.Id, enemy, Random.Shared);
                // La batalla ya es segura: se cierran la tienda y el CRUD de jugadores que hubiera abiertos, sea cual sea el origen
                // de la batalla (boton del menu o "New battle"). Al terminar hay que volver a abrirlos; no se reactivan solos
                CloseFormsBlockedByBattle();
                lstLog.Items.Clear();
                AddLog($"A level {enemy.Level} {enemy.Name} appears!");
                RefreshAll();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Battle start failed: {ex}");
                combat?.Abort();
                BattleSession.End(player.Id);
                battlePlayerId = previousPlayerId;
                MessageBox.Show("The battle could not be started because of an unexpected error.", "Battle", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Cierra los formularios que no se pueden usar durante una batalla (tienda y CRUD de jugadores).
        // Es el unico lugar donde se cierran, asi la regla es la misma al empezar una batalla desde el menu o desde "New battle"
        private static void CloseFormsBlockedByBattle()
        {
            foreach (Form blocked in Application.OpenForms.Cast<Form>().Where(f => f is Shop || f is PlayerCRUD).ToList())
            {
                blocked.Close();
            }
        }

        // Libera al jugador de BattleSession (se puede llamar varias veces)
        private void ReleaseBattleSession()
        {
            if (battlePlayerId.HasValue)
            {
                BattleSession.End(battlePlayerId.Value);
                battlePlayerId = null;
            }
        }

        // Al cerrar el formulario el jugador queda libre para iniciar otra batalla o usar la tienda
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            ReleaseBattleSession();
            base.OnFormClosed(e);
        }

        // Mientras la batalla no termine el formulario no se puede cerrar (ni con la X, ni al cerrar el menu o la aplicacion).
        // Los cierres hechos por el programa (por ejemplo tras un error) si se permiten, para no dejar al jugador atrapado
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            bool requestedByUser = e.CloseReason == CloseReason.UserClosing
                || e.CloseReason == CloseReason.MdiFormClosing
                || e.CloseReason == CloseReason.ApplicationExitCall;
            if (requestedByUser && IsBattleOngoing)
            {
                e.Cancel = true;
                if (!SuppressDialogs)
                {
                    MessageBox.Show("You cannot leave while the battle is in progress. Defeat the enemy to finish it.", "Battle", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return;
            }
            base.OnFormClosing(e);
        }

        // Refresca la pantalla cuando cambian los datos que muestra el formulario
        protected override void OnDataChanged(DataChange change)
        {
            RefreshAll();
        }

        // Agrega una linea al registro de la batalla y la deja visible
        private void AddLog(string line)
        {
            lstLog.Items.Add(line);
            lstLog.TopIndex = Math.Max(0, lstLog.Items.Count - 1);
        }

        // Actualiza los datos del jugador, del enemigo y los objetos disponibles en pantalla
        private void RefreshAll()
        {
            RefreshPlayer();
            RefreshEnemy();
            LoadItems();
            UpdateButtons();
        }

        // Lee de la base de datos al jugador de la batalla y muestra su vida y estadisticas
        private void RefreshPlayer()
        {
            Player? player = battlePlayerId.HasValue ? new DataPlayer().GetPlayerById(battlePlayerId.Value) : null;
            if (player == null)
            {
                lbPlayer.Text = "Player: (not available)";
                lbPlayerHp.Text = string.Empty;
                lbPlayerStats.Text = string.Empty;
                pbPlayerHp.Value = 0;
                return;
            }
            lbPlayer.Text = $"{player.Name}  (Lv {player.Nivel})";
            pbPlayerHp.Maximum = Math.Max(1, player.MaxHp);
            pbPlayerHp.Value = Math.Clamp(player.Hp, 0, pbPlayerHp.Maximum);
            lbPlayerHp.Text = $"HP {player.Hp} / {player.MaxHp}";
            lbPlayerStats.Text = $"ATK {player.Atk}   DEF {player.Def}   EXP {player.Exp}   Gold {player.Gold}";
        }

        // Muestra el enemigo escalado de la batalla
        private void RefreshEnemy()
        {
            if (combat == null)
            {
                return;
            }
            BattleEnemy enemy = combat.Enemy;
            Element? element = new DataElement().GetAllElements().Find(e => e.Id == enemy.ElementId);
            lbEnemy.Text = $"{enemy.Name}  (Lv {enemy.Level})";
            lbEnemyInfo.Text = $"Element: {element?.Name ?? "N/A"}   ATK {enemy.Atk}   DEF {enemy.Def}";
            pbEnemyHp.Maximum = Math.Max(1, enemy.MaxHp);
            pbEnemyHp.Value = Math.Clamp(enemy.Hp, 0, pbEnemyHp.Maximum);
            lbEnemyHp.Text = $"HP {enemy.Hp} / {enemy.MaxHp}";
        }

        // Lee de la base de datos los objetos del jugador y los muestra (conserva el objeto seleccionado).
        // Cada registro trae el Id de inventario que el combate usa para recuperar y consumir el objeto
        private void LoadItems()
        {
            int? selectedId = (dgItems.CurrentRow?.DataBoundItem as InventoryDTO)?.InventoryId;
            dgItems.DataSource = null;
            if (!battlePlayerId.HasValue)
            {
                return;
            }
            List<InventoryDTO> entries = new DataInventory().translateInventory(battlePlayerId.Value);
            dgItems.DataSource = entries;
            foreach (string hiddenColumn in new[] { "InventoryId", "ItemId", "ElementId" })
            {
                if (dgItems.Columns.Contains(hiddenColumn))
                {
                    dgItems.Columns[hiddenColumn].Visible = false;
                }
            }
            SetColumn("Name", "Item", 0);
            SetColumn("Element", "Element", 1);
            SetColumn("Value", "Power bonus", 2);
            SetColumn("Quantity", "Quantity", 3);
            if (selectedId.HasValue)
            {
                foreach (DataGridViewRow row in dgItems.Rows)
                {
                    if (row.DataBoundItem is InventoryDTO entry && entry.InventoryId == selectedId.Value)
                    {
                        dgItems.CurrentCell = row.Cells["Name"];
                        break;
                    }
                }
            }
        }

        // Cambia el encabezado y la posicion de una columna de la tabla de objetos
        private void SetColumn(string name, string header, int displayIndex)
        {
            if (!dgItems.Columns.Contains(name))
            {
                return;
            }
            dgItems.Columns[name].HeaderText = header;
            dgItems.Columns[name].DisplayIndex = displayIndex;
        }

        // Habilita o deshabilita las acciones segun el estado de la batalla
        private void UpdateButtons()
        {
            bool canAct = !busy && combat != null && !combat.IsFinished;
            btnAttack.Enabled = canAct;
            btnUseItem.Enabled = canAct && dgItems.Rows.Count > 0;
            // Solo se ofrece una batalla nueva despues de ganar (si el jugador pierde, la siguiente fase decide que ocurre)
            btnNewBattle.Enabled = !busy && combat != null && combat.Outcome == BattleOutcome.Victory;
        }

        // Ataque normal con un elemento al azar
        private void btnAttack_Click(object sender, EventArgs e)
        {
            RunTurn(() => combat!.PlayerAttack());
        }

        // Ataque con el objeto seleccionado: el objeto se consume y la tabla se actualiza sola
        private void btnUseItem_Click(object sender, EventArgs e)
        {
            if (dgItems.CurrentRow?.DataBoundItem is not InventoryDTO selected)
            {
                MessageBox.Show("Select an item first.", "Battle", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            RunTurn(() => combat!.PlayerUseItem(selected.InventoryId));
        }

        // Empieza una batalla nueva despues de haber ganado la anterior
        private void btnNewBattle_Click(object sender, EventArgs e)
        {
            StartNewBattle();
        }

        // Inicia otra batalla en este mismo formulario (no hace nada si hay una en curso o se esta procesando un turno)
        private void StartNewBattle()
        {
            if (busy || IsBattleOngoing)
            {
                return;
            }
            Begin();
        }

        // Ejecuta un turno, muestra su registro y actualiza la pantalla. Si el turno falla muestra el motivo.
        // Si ocurre una excepcion la batalla se cancela (sin recompensas) para no dejar al jugador bloqueado en combate.
        // El resultado final se muestra cuando el turno ya termino de procesarse
        private void RunTurn(Func<TurnReport> action)
        {
            if (busy || combat == null || combat.IsFinished)
            {
                return;
            }
            busy = true;
            UpdateButtons();
            TurnReport? finishedReport = null;
            try
            {
                TurnReport report = action();
                if (!report.Success)
                {
                    MessageBox.Show(report.Message, "Battle", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    RefreshAll();
                    Player? current = battlePlayerId.HasValue ? new DataPlayer().GetPlayerById(battlePlayerId.Value) : null;
                    if (current == null || !current.Alive || combat.IsFinished)
                    {
                        // Sin jugador valido (o con la batalla cancelada) no hay batalla que continuar
                        Close();
                    }
                    return;
                }
                foreach (string line in report.Lines)
                {
                    AddLog(line);
                }
                RefreshAll();
                if (report.Outcome != BattleOutcome.Ongoing)
                {
                    finishedReport = report;
                }
            }
            catch (Exception ex)
            {
                AbortBattleAfterError(ex);
                return;
            }
            finally
            {
                busy = false;
                if (!IsDisposed)
                {
                    UpdateButtons();
                }
            }
            if (finishedReport != null)
            {
                ShowBattleResult(finishedReport);
            }
        }

        // Cancela la batalla tras un error inesperado: libera al jugador, avisa y cierra el formulario
        private void AbortBattleAfterError(Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Battle turn failed: {ex}");
            combat?.Abort();
            ReleaseBattleSession();
            if (!SuppressDialogs)
            {
                MessageBox.Show("The battle was cancelled because of an unexpected error. No rewards were given.", "Battle", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (!IsDisposed)
            {
                Close();
            }
        }

        // Muestra el resultado de la batalla: en una victoria el enemigo derrotado y las recompensas, con la opcion
        // de empezar otra batalla; en una derrota el aviso de que no hay recompensas
        private void ShowBattleResult(TurnReport report)
        {
            if (combat == null || SuppressDialogs)
            {
                return;
            }
            if (report.Outcome == BattleOutcome.Victory)
            {
                string levelUpText = string.Empty;
                if (report.LevelsGained == 1)
                {
                    levelUpText = $"\n\nLevel up! You reached level {report.NewLevel}.\nStats increased: {Combate.DescribeGains(report.Gains)}.";
                }
                else if (report.LevelsGained > 1)
                {
                    levelUpText = $"\n\nLevel up! You gained {report.LevelsGained} levels and reached level {report.NewLevel}.\nStats increased: {Combate.DescribeGains(report.Gains)}.";
                }
                string message = $"{combat.Enemy.Name} was defeated!\n\nRewards: {report.GoldReward} gold and {report.ExpReward} EXP.{levelUpText}\n\nDo you want to start a new battle?";
                if (MessageBox.Show(message, "Victory", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    StartNewBattle();
                }
            }
            else if (report.Outcome == BattleOutcome.Defeat)
            {
                MessageBox.Show($"{report.PlayerName} has died! You were defeated by {combat.Enemy.Name}. No rewards were earned.\n\nDeath is permanent: the player was deselected and cannot be used again. Select another alive player to keep playing.", "Defeat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
