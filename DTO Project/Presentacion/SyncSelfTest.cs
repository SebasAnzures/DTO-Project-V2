#if DEBUG
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using DTO_Project.Context;
using DTO_Project.Datos;
using DTO_Project.Modelo;
using DTO_Project.Negocio;

namespace DTO_Project.Presentacion
{
    // Prueba de apoyo solo para Debug (Ctrl+Shift+F12 desde el menu principal).
    //  1) Ciclo de vida de formularios: abre y cierra formularios muchas veces (solo lee tu base de datos).
    //  2) Inventario: usa una base de datos TEMPORAL (tu rpg.db no se modifica) para comprobar que cada
    //     jugador solo ve sus objetos y que la tabla se actualiza sola al agregar, quitar o eliminar objetos.
    //  3) Multiplicadores elementales: calculos en memoria, sin base de datos.
    //  4) Tienda: tambien usa una base de datos TEMPORAL para probar compras de objetos y de vida,
    //     oro insuficiente, jugador muerto, precios cambiados y la actualizacion automatica de los demas formularios.
    //  5) Combate (base de datos TEMPORAL): escalado de enemigos, restricciones de la batalla y arranque del formulario.
    //  6) Combate (base de datos TEMPORAL): dano por elemento, resistencias, consumo de objetos, turnos fallidos y sincronizacion.
    //  7) Combate (base de datos TEMPORAL): recompensas, fin de batalla, derrota, estado de combate, excepciones y sincronizacion.
    //  8) Experiencia (base de datos TEMPORAL): formula, subida de nivel (exacta, con sobrante y de varios niveles), cambio de jugador,
    //     jugador muerto, experiencia tras una victoria, sincronizacion del formulario Stats y persistencia.
    //  9) Mejora de estadisticas al subir de nivel (base de datos TEMPORAL): rango 0 a 5 por estadistica y nivel, guardado junto con el nivel,
    //     varios niveles, sin subida, turnos fallidos o jugador muerto, formulario Stats y persistencia.
    // 10) Muerte permanente (base de datos TEMPORAL): alive en la base de datos, fin del combate, sin recompensas, jugador deseleccionado sin elegir otro,
    //     formularios cerrados, seleccion de jugadores, compras con un jugador muerto, formularios sin jugador activo, reinicio y datos antiguos.
    // 11) Tienda y batallas (base de datos TEMPORAL): la tienda y el CRUD de jugadores se cierran al empezar una batalla y no se reactivan al terminarla.
    // 12) Eliminar elementos (base de datos TEMPORAL): reasignacion de enemigos, objetos y movimientos al primer elemento disponible, un solo elemento restante,
    //     ultimo elemento, error con rollback y ausencia de referencias invalidas.
    internal static class SyncSelfTest
    {
        private sealed class TestLog
        {
            private readonly StringBuilder text = new StringBuilder();

            public bool AllPassed { get; private set; } = true;

            // Agrega un titulo de seccion al registro de la prueba
            public void Section(string title)
            {
                text.AppendLine();
                text.AppendLine("== " + title);
            }

            // Agrega al registro una comprobacion como PASS o FAIL
            public void Check(string name, bool passed)
            {
                text.AppendLine((passed ? "PASS  " : "FAIL  ") + name);
                if (!passed)
                {
                    AllPassed = false;
                }
            }

            // Devuelve el registro completo de la prueba
            public override string ToString()
            {
                return text.ToString();
            }
        }

        // Ejecuta todas las pruebas, restaura la seleccion del jugador activo y muestra el resultado
        public static void Run(Form owner)
        {
            TestLog log = new TestLog();
            int? previousPlayerId = ActivePlayerSession.ActivePlayerId;
            try
            {
                RunLifecycleTests(owner, log);
                RunInventoryTests(owner, log);
                RunMultiplierTests(log);
                RunShopTests(owner, log);
                RunEnemyScalingTests(owner, log);
                RunTurnTests(owner, log);
                RunBattleCompletionTests(owner, log);
                RunExperienceTests(owner, log);
                RunLevelUpStatTests(owner, log);
                RunPermanentDeathTests(owner, log);
                RunShopAfterBattleTests(owner, log);
                RunElementDeleteTests(owner, log);
            }
            catch (Exception ex)
            {
                log.Check("Unexpected exception: " + ex.Message, false);
            }
            finally
            {
                // Se restaura la seleccion que tenia el usuario y se refrescan los formularios abiertos
                if (previousPlayerId.HasValue)
                {
                    ActivePlayerSession.SetActivePlayer(previousPlayerId.Value);
                }
                else
                {
                    ActivePlayerSession.Clear();
                }
                DataSync.Notify(DataChange.All);
            }

            log.Section(log.AllPassed ? "ALL CHECKS PASSED" : "SOME CHECKS FAILED");
            MessageBox.Show(log.ToString(), "Sync self-test", MessageBoxButtons.OK, log.AllPassed ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }

        // ---------------------------------------------------------------- 1) Ciclo de vida
        private static void RunLifecycleTests(Form owner, TestLog log)
        {
            log.Section("Form lifecycle (your database, read-only)");
            List<Player> alivePlayers = ActivePlayerSession.GetSelectablePlayers();
            if (alivePlayers.Count == 0)
            {
                log.Check("Skipped: needs at least one alive player in your database", true);
                return;
            }

            int baseline = DataSync.SubscriberCount;
            const int cycles = 25;

            log.Check("An alive player can be selected", ActivePlayerSession.SetActivePlayer(alivePlayers[0].Id));
            log.Check("A non-existent player cannot be selected", !ActivePlayerSession.SetActivePlayer(-1));
            log.Check("The active player is still the previous valid one", ActivePlayerSession.ActivePlayerId == alivePlayers[0].Id);

            Func<Form>[] factories =
            {
                () => new Stats(),
                () => new Inventory(),
                () => new PlayerCRUD(),
                () => new ItemCRUD(),
                () => new EnemyCRUD()
            };

            for (int i = 0; i < cycles; i++)
            {
                List<Form> opened = new List<Form>();
                foreach (Func<Form> factory in factories)
                {
                    Form form = factory();
                    form.MdiParent = owner;
                    form.Show();
                    opened.Add(form);
                }
                // Todos los formularios abiertos deben poder refrescarse sin errores
                DataSync.Notify(DataChange.All);
                foreach (Form form in opened)
                {
                    form.Close();
                }
            }
            log.Check($"{cycles} open/close cycles of {factories.Length} forms without exceptions", true);
            log.Check("No leaked subscriptions after the cycles", DataSync.SubscriberCount == baseline);
            log.Check("The active player persisted across all cycles", ActivePlayerSession.ActivePlayerId == alivePlayers[0].Id);

            Form stats = new Stats();
            stats.MdiParent = owner;
            stats.Show();
            Form inventory = new Inventory();
            inventory.MdiParent = owner;
            inventory.Show();
            ActivePlayerSession.Clear();
            Application.DoEvents();
            log.Check("Stats and Inventory close themselves when there is no active player", stats.IsDisposed && inventory.IsDisposed);
            log.Check("No leaked subscriptions after auto-close", DataSync.SubscriberCount == baseline);
        }

        // ---------------------------------------------------------------- 2) Inventario
        private static InventoryDTO RowAt(DataGridView grid, int index)
        {
            return (InventoryDTO)grid.Rows[index].DataBoundItem;
        }

        // Pruebas del inventario por jugador (base de datos temporal)
        private static void RunInventoryTests(Form owner, TestLog log)
        {
            log.Section("Inventory (temporary database)");
            string tempPath = Path.Combine(Path.GetTempPath(), "dto_selftest_" + Guid.NewGuid().ToString("N") + ".db");
            string originalConnection = AppDbContext.ConnectionString;
            int baseline = DataSync.SubscriberCount;
            Inventory? inventoryForm = null;
            try
            {
                ActivePlayerSession.Clear();
                AppDbContext.ConnectionString = "Data Source=" + tempPath;

                // Datos de prueba: 2 elementos, 3 jugadores (uno muerto) y 2 objetos
                int fireId, playerAId, playerBId, deadId, orbId, gemId, waterId;
                using (var context = new AppDbContext())
                {
                    context.Database.EnsureCreated();
                    var fire = new Element { Name = "Fire", AdvantageId = 1, ResistanceId = 1, NullId = 1 };
                    var water = new Element { Name = "Water", AdvantageId = 1, ResistanceId = 1, NullId = 1 };
                    context.Elements.AddRange(fire, water);
                    var playerA = new Player { Name = "TestA", Hp = 1, Atk = 1, Def = 1, Nivel = 1, Exp = 0, Gold = 100, Alive = true };
                    var playerB = new Player { Name = "TestB", Hp = 1, Atk = 1, Def = 1, Nivel = 1, Exp = 0, Gold = 100, Alive = true };
                    var deadPlayer = new Player { Name = "TestDead", Hp = 1, Atk = 1, Def = 1, Nivel = 1, Exp = 0, Gold = 100, Alive = false };
                    context.Players.AddRange(playerA, playerB, deadPlayer);
                    context.SaveChanges();
                    var orb = new Item { Name = "Flame Orb", Type = fire.Id, Value = 10 };
                    var gem = new Item { Name = "Water Gem", Type = water.Id, Value = 7 };
                    context.Items.AddRange(orb, gem);
                    context.SaveChanges();
                    fireId = fire.Id;
                    waterId = water.Id;
                    playerAId = playerA.Id;
                    playerBId = playerB.Id;
                    deadId = deadPlayer.Id;
                    orbId = orb.Id;
                    gemId = gem.Id;
                }

                // Seleccion del jugador activo
                List<Player> selectable = ActivePlayerSession.GetSelectablePlayers();
                log.Check("Only alive players can be selected", selectable.Count == 2 && selectable.All(p => p.Alive));
                log.Check("A dead player cannot become the active player", !ActivePlayerSession.SetActivePlayer(deadId));
                log.Check("An alive player becomes the active player", ActivePlayerSession.SetActivePlayer(playerAId));

                DataInventory data = new DataInventory();
                inventoryForm = new Inventory();
                inventoryForm.MdiParent = owner;
                inventoryForm.Show();
                DataGridView grid = (DataGridView)inventoryForm.Controls.Find("dgInventory", true)[0];

                // Compra / alta de objetos
                log.Check("Inventory starts empty", grid.Rows.Count == 0 && inventoryForm.SelectedInventoryId == null);
                log.Check("Adding an item succeeds", data.AddItem(playerAId, orbId, 2));
                log.Check("The new item appears automatically", grid.Rows.Count == 1 && RowAt(grid, 0).Quantity == 2);

                // Aislamiento entre jugadores
                log.Check("Adding an item to player B succeeds", data.AddItem(playerBId, gemId, 5));
                log.Check("Player A does not see player B's items", grid.Rows.Count == 1 && RowAt(grid, 0).ItemId == orbId);
                log.Check("Player B's inventory only contains player B's items",
                    data.translateInventory(playerBId).Count == 1 && data.translateInventory(playerBId)[0].ItemId == gemId);

                // Validaciones
                log.Check("Adding a non-existent item is rejected", !data.AddItem(playerAId, 9999, 1));
                log.Check("Adding to a non-existent player is rejected", !data.AddItem(9999, orbId, 1));
                log.Check("Adding a non-positive quantity is rejected", !data.AddItem(playerAId, orbId, 0));

                // Apilado, orden y conservacion de la seleccion
                log.Check("A second kind of item appears", data.AddItem(playerAId, gemId, 1) && grid.Rows.Count == 2);
                log.Check("Rows are ordered by item name", RowAt(grid, 0).Name == "Flame Orb" && RowAt(grid, 1).Name == "Water Gem");
                grid.CurrentCell = grid.Rows[1].Cells["Name"];
                int gemRowId = RowAt(grid, 1).InventoryId;
                log.Check("The selected row id is exposed", inventoryForm.SelectedInventoryId == gemRowId);
                log.Check("Adding more of an item stacks it in the same row", data.AddItem(playerAId, orbId, 1) && grid.Rows.Count == 2 && RowAt(grid, 0).Quantity == 3);
                log.Check("The selection is kept after an automatic refresh", inventoryForm.SelectedInventoryId == gemRowId);

                // Informacion del objeto para el combate
                grid.CurrentCell = grid.Rows[0].Cells["Name"];
                int orbRowId = RowAt(grid, 0).InventoryId;
                InventoryDTO? entry = data.GetInventoryEntry(playerAId, orbRowId);
                log.Check("Combat lookup returns item, element, value and quantity from the database",
                    entry != null && entry.ItemId == orbId && entry.ElementId == fireId && entry.Element == "Fire"
                    && entry.Name == "Flame Orb" && entry.Value == 10 && entry.Quantity == 3);
                log.Check("Combat lookup refuses an item that belongs to another player", data.GetInventoryEntry(playerBId, orbRowId) == null);
                log.Check("The form's selected entry matches the database", inventoryForm.GetSelectedEntry()?.InventoryId == orbRowId);

                // Uso de objetos
                log.Check("Using one unit decreases the quantity automatically", data.RemoveItem(playerAId, orbId, 1) && RowAt(grid, 0).Quantity == 2);
                log.Check("Removing more units than owned is rejected", !data.RemoveItem(playerAId, orbId, 5) && RowAt(grid, 0).Quantity == 2);
                log.Check("Using the last units removes the row", data.RemoveItem(playerAId, orbId, 2) && grid.Rows.Count == 1 && RowAt(grid, 0).ItemId == gemId);

                // Objeto eliminado del catalogo
                data.AddItem(playerAId, orbId, 1);
                log.Check("Item is back in the inventory", grid.Rows.Count == 2);
                new dataItem().DeleteItem(orbId);
                log.Check("Deleting an item removes it from the inventory automatically", grid.Rows.Count == 1 && RowAt(grid, 0).ItemId == gemId);
                log.Check("Deleting an item leaves no orphan inventory rows", data.GetInventoryByCharacter(playerAId).All(r => r.ItemId != orbId));

                // Cambio de jugador activo
                log.Check("Switching the active player works", ActivePlayerSession.SetActivePlayer(playerBId));
                log.Check("The table now shows only player B's items", grid.Rows.Count == 1 && RowAt(grid, 0).Quantity == 5 && RowAt(grid, 0).Element == "Water");

                // Cambio en el catalogo de objetos
                new dataItem().UpdateItem(gemId, "Renamed Gem", waterId, 9);
                log.Check("Editing an item updates the table automatically", (string?)grid.Rows[0].Cells["Name"].Value == "Renamed Gem" && RowAt(grid, 0).Value == 9);

                // Jugador eliminado
                new DataPlayer().DeletePlayer(playerBId);
                Application.DoEvents();
                log.Check("Deleting the active player closes the inventory and clears the selection",
                    inventoryForm.IsDisposed && ActivePlayerSession.ActivePlayerId == null);
                log.Check("Deleting a player removes its inventory only", data.GetInventoryByCharacter(playerBId).Count == 0 && data.GetInventoryByCharacter(playerAId).Count == 1);
                log.Check("No leaked subscriptions after the inventory tests", DataSync.SubscriberCount == baseline);
            }
            catch (Exception ex)
            {
                log.Check("Unexpected exception in inventory tests: " + ex.Message, false);
            }
            finally
            {
                if (inventoryForm != null && !inventoryForm.IsDisposed)
                {
                    inventoryForm.Close();
                }
                AppDbContext.ConnectionString = originalConnection;
                ActivePlayerSession.Clear();
                Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
                try
                {
                    File.Delete(tempPath);
                }
                catch (IOException)
                {
                    // Si el archivo temporal sigue en uso, el sistema lo limpiara mas tarde
                }
            }
        }

        // ---------------------------------------------------------------- 3) Multiplicadores elementales
        private static void RunMultiplierTests(TestLog log)
        {
            log.Section("Element multipliers (in memory)");
            // 1 Fire, 2 Water, 3 Grass, 4 Rock. Un vinculo igual al propio Id significa "sin vinculo"
            Element fire = new Element { Id = 1, Name = "Fire", AdvantageId = 3, ResistanceId = 2, NullId = 1 };
            Element water = new Element { Id = 2, Name = "Water", AdvantageId = 1, ResistanceId = 3, NullId = 2 };
            Element grass = new Element { Id = 3, Name = "Grass", AdvantageId = 2, ResistanceId = 2, NullId = 3 };
            Element rock = new Element { Id = 4, Name = "Rock", AdvantageId = 1, ResistanceId = 4, NullId = 2 };

            log.Check("Strong against: Fire vs Grass is 1.5x", ElementMultipliers.GetMultiplier(fire, grass) == 1.5);
            log.Check("Resistant: Water vs Fire is 0.5x", ElementMultipliers.GetMultiplier(water, fire) == 0.5);
            log.Check("Immune: Water vs Rock is 0x", ElementMultipliers.GetMultiplier(water, rock) == 0.0);
            log.Check("No relation: Fire vs Water is 1.0x", ElementMultipliers.GetMultiplier(fire, water) == 1.0);
            log.Check("Same element with self links is 1.0x", ElementMultipliers.GetMultiplier(fire, fire) == 1.0);
            log.Check("A missing element gives 1.0x", ElementMultipliers.GetMultiplier(null, fire) == 1.0 && ElementMultipliers.GetMultiplier(fire, null) == 1.0);
            log.Check("Damage is scaled and rounded", ElementMultipliers.ApplyToDamage(10, 1.5) == 15 && ElementMultipliers.ApplyToDamage(5, 0.5) == 3);
            log.Check("Immune damage is 0 and never negative", ElementMultipliers.ApplyToDamage(10, 0.0) == 0 && ElementMultipliers.ApplyToDamage(-4, 1.5) == 0);
            log.Check("Labels match the multipliers",
                ElementMultipliers.GetLabel(1.5) == "Weak" && ElementMultipliers.GetLabel(1.0) == "Normal"
                && ElementMultipliers.GetLabel(0.5) == "Resistant" && ElementMultipliers.GetLabel(0.0) == "Immune");
        }

        // ---------------------------------------------------------------- 4) Tienda
        private static void RunShopTests(Form owner, TestLog log)
        {
            log.Section("Shop (temporary database)");
            string tempPath = Path.Combine(Path.GetTempPath(), "dto_selftest_" + Guid.NewGuid().ToString("N") + ".db");
            string originalConnection = AppDbContext.ConnectionString;
            int baseline = DataSync.SubscriberCount;
            Shop? shopForm = null;
            Inventory? inventoryForm = null;
            try
            {
                ActivePlayerSession.Clear();
                AppDbContext.ConnectionString = "Data Source=" + tempPath;

                // Datos de prueba: A (compras directas), F (formularios), uno pobre y uno muerto
                int playerAId, playerFId, poorId, deadId, cheapId, midId, costlyId, extraId;
                using (var context = new AppDbContext())
                {
                    context.Database.EnsureCreated();
                    var fire = new Element { Name = "Fire", AdvantageId = 1, ResistanceId = 1, NullId = 1 };
                    context.Elements.Add(fire);
                    var playerA = new Player { Name = "ShopA", Hp = 3, MaxHp = 10, Atk = 1, Def = 1, Nivel = 1, Exp = 0, Gold = 100, Alive = true };
                    var playerF = new Player { Name = "ShopF", Hp = 3, MaxHp = 10, Atk = 1, Def = 1, Nivel = 1, Exp = 0, Gold = 1000, Alive = true };
                    var poor = new Player { Name = "ShopPoor", Hp = 5, MaxHp = 10, Atk = 1, Def = 1, Nivel = 1, Exp = 0, Gold = 5, Alive = true };
                    var dead = new Player { Name = "ShopDead", Hp = 5, MaxHp = 10, Atk = 1, Def = 1, Nivel = 1, Exp = 0, Gold = 100, Alive = false };
                    context.Players.AddRange(playerA, playerF, poor, dead);
                    context.SaveChanges();
                    var cheap = new Item { Name = "Cheap Orb", Type = fire.Id, Value = 10 };
                    var mid = new Item { Name = "Mid Orb", Type = fire.Id, Value = 30 };
                    var costly = new Item { Name = "Costly Orb", Type = fire.Id, Value = 500 };
                    var extra = new Item { Name = "Extra Orb", Type = fire.Id, Value = 20 };
                    context.Items.AddRange(cheap, mid, costly, extra);
                    context.SaveChanges();
                    playerAId = playerA.Id;
                    playerFId = playerF.Id;
                    poorId = poor.Id;
                    deadId = dead.Id;
                    cheapId = cheap.Id;
                    midId = mid.Id;
                    costlyId = costly.Id;
                    extraId = extra.Id;
                }

                DataShop shop = new DataShop();
                DataInventory inventory = new DataInventory();
                DataPlayer players = new DataPlayer();

                // Eleccion aleatoria y precio de la vida
                List<int> allIds = shop.GetAllItemIds();
                List<int> picked = ShopLogic.PickRandomIds(allIds, 3, new Random(1));
                log.Check("The shop picks 3 different items from the database", picked.Count == 3 && picked.Distinct().Count() == 3 && picked.All(allIds.Contains));
                log.Check("With fewer items than requested it returns the ones that exist", ShopLogic.PickRandomIds(new List<int> { cheapId, midId }, 3, new Random(1)).Count == 2);
                log.Check("With no items it returns an empty list", ShopLogic.PickRandomIds(new List<int>(), 3, new Random(1)).Count == 0);
                log.Check("The health price depends on the amount", ShopLogic.GetHealPrice(1) == 2 && ShopLogic.GetHealPrice(10) == 20 && ShopLogic.GetHealPrice(0) == 0);
                List<ShopOfferDTO> offers = shop.GetOffers(new List<int> { midId, cheapId, 9999 });
                log.Check("Offers keep the requested order, skip missing items and use Item.Value as price",
                    offers.Count == 2 && offers[0].ItemId == midId && offers[0].Price == 30 && offers[1].Price == 10 && offers[0].Element == "Fire");

                // Compra de objetos (capa de datos)
                log.Check("Buying an item succeeds", shop.BuyItem(playerAId, cheapId, 10) == PurchaseResult.Success);
                log.Check("The price was deducted from the gold", players.GetPlayerById(playerAId)?.Gold == 90);
                log.Check("The item is in the inventory", inventory.GetInventoryByCharacter(playerAId).Count == 1 && inventory.GetInventoryByCharacter(playerAId)[0].Quantity == 1);
                log.Check("Buying it again stacks the quantity", shop.BuyItem(playerAId, cheapId, 10) == PurchaseResult.Success
                    && inventory.GetInventoryByCharacter(playerAId).Count == 1 && inventory.GetInventoryByCharacter(playerAId)[0].Quantity == 2
                    && players.GetPlayerById(playerAId)?.Gold == 80);
                log.Check("Not enough gold is rejected", shop.BuyItem(playerAId, costlyId, 500) == PurchaseResult.NotEnoughGold);
                log.Check("A rejected purchase changes neither gold nor inventory",
                    players.GetPlayerById(playerAId)?.Gold == 80 && inventory.GetInventoryByCharacter(playerAId).All(r => r.ItemId == cheapId));
                log.Check("A poor player cannot buy an item but can still afford some HP", shop.BuyItem(poorId, cheapId, 10) == PurchaseResult.NotEnoughGold
                    && shop.BuyHealth(poorId, 2) == PurchaseResult.Success && players.GetPlayerById(poorId)?.Gold == 1);
                log.Check("A changed price is rejected", shop.BuyItem(playerAId, midId, 25) == PurchaseResult.PriceChanged && players.GetPlayerById(playerAId)?.Gold == 80);
                log.Check("A non-existent item is rejected", shop.BuyItem(playerAId, 9999, 10) == PurchaseResult.ItemNotFound);
                log.Check("A non-existent player is rejected", shop.BuyItem(9999, cheapId, 10) == PurchaseResult.PlayerNotFound);
                log.Check("A dead player cannot buy items", shop.BuyItem(deadId, cheapId, 10) == PurchaseResult.PlayerDead
                    && players.GetPlayerById(deadId)?.Gold == 100 && inventory.GetInventoryByCharacter(deadId).Count == 0);

                // Compra de vida (capa de datos)
                log.Check("Buying 4 HP succeeds", shop.BuyHealth(playerAId, 4) == PurchaseResult.Success);
                Player? afterHeal = players.GetPlayerById(playerAId);
                log.Check("HP went up by 4 and 8 gold were charged", afterHeal != null && afterHeal.Hp == 7 && afterHeal.Gold == 72);
                log.Check("Buying more HP than the missing amount is rejected", shop.BuyHealth(playerAId, 4) == PurchaseResult.InvalidAmount && players.GetPlayerById(playerAId)?.Hp == 7);
                log.Check("Buying zero or negative HP is rejected", shop.BuyHealth(playerAId, 0) == PurchaseResult.InvalidAmount && shop.BuyHealth(playerAId, -3) == PurchaseResult.InvalidAmount);
                log.Check("Buying the rest of the HP fills it up", shop.BuyHealth(playerAId, 3) == PurchaseResult.Success && players.GetPlayerById(playerAId)?.Hp == 10 && players.GetPlayerById(playerAId)?.Gold == 66);
                log.Check("Buying HP with full health is rejected", shop.BuyHealth(playerAId, 1) == PurchaseResult.FullHealth && players.GetPlayerById(playerAId)?.Gold == 66);
                log.Check("Not enough gold for HP is rejected", shop.BuyHealth(poorId, 3) == PurchaseResult.NotEnoughGold && players.GetPlayerById(poorId)?.Hp == 7);
                log.Check("A dead player cannot buy HP", shop.BuyHealth(deadId, 1) == PurchaseResult.PlayerDead && players.GetPlayerById(deadId)?.Hp == 5);

                // Formulario de la tienda: se retira el objeto caro para que todas las ofertas sean asequibles para F
                new dataItem().DeleteItem(costlyId);
                log.Check("Player F can be selected as the active player", ActivePlayerSession.SetActivePlayer(playerFId));
                inventoryForm = new Inventory();
                inventoryForm.MdiParent = owner;
                inventoryForm.Show();
                shopForm = new Shop();
                shopForm.MdiParent = owner;
                shopForm.Show();
                DataGridView offersGrid = (DataGridView)shopForm.Controls.Find("dgOffers", true)[0];
                DataGridView inventoryGrid = (DataGridView)inventoryForm.Controls.Find("dgInventory", true)[0];
                Label shopPlayerLabel = (Label)shopForm.Controls.Find("lbPlayer", true)[0];
                Button buyItemButton = (Button)shopForm.Controls.Find("btnBuyItem", true)[0];
                Button buyHealthButton = (Button)shopForm.Controls.Find("btnBuyHealth", true)[0];
                NumericUpDown healBox = (NumericUpDown)shopForm.Controls.Find("numHeal", true)[0];

                log.Check("The form offers 3 different items", offersGrid.Rows.Count == 3
                    && offersGrid.Rows.Cast<DataGridViewRow>().Select(r => ((ShopOfferDTO)r.DataBoundItem).ItemId).Distinct().Count() == 3);
                log.Check("The form shows the gold and HP of the active player", shopPlayerLabel.Text.Contains("Gold: 1000") && shopPlayerLabel.Text.Contains("HP: 3/10"));

                offersGrid.CurrentCell = offersGrid.Rows[0].Cells["Name"];
                ShopOfferDTO firstOffer = (ShopOfferDTO)offersGrid.Rows[0].DataBoundItem;
                buyItemButton.PerformClick();
                int expectedGold = 1000 - firstOffer.Price;
                log.Check("Buying from the form deducts the gold", players.GetPlayerById(playerFId)?.Gold == expectedGold);
                log.Check("The shop label updates automatically", shopPlayerLabel.Text.Contains("Gold: " + expectedGold));
                log.Check("The open inventory updates automatically", inventoryGrid.Rows.Count == 1 && RowAt(inventoryGrid, 0).ItemId == firstOffer.ItemId && RowAt(inventoryGrid, 0).Quantity == 1);
                log.Check("The buy button is enabled again after the purchase", buyItemButton.Enabled);
                buyItemButton.PerformClick();
                log.Check("Two separate purchases charge exactly twice", players.GetPlayerById(playerFId)?.Gold == 1000 - 2 * firstOffer.Price && RowAt(inventoryGrid, 0).Quantity == 2);

                log.Check("The health selector is limited to the missing HP", healBox.Maximum == 7 && healBox.Minimum == 1);
                healBox.Value = 4;
                buyHealthButton.PerformClick();
                log.Check("Buying health from the form heals and charges", players.GetPlayerById(playerFId)?.Hp == 7 && players.GetPlayerById(playerFId)?.Gold == 1000 - 2 * firstOffer.Price - 8);
                log.Check("The shop label shows the new HP", shopPlayerLabel.Text.Contains("HP: 7/10"));
                healBox.Value = 3;
                buyHealthButton.PerformClick();
                log.Check("Full health disables the health purchase", players.GetPlayerById(playerFId)?.Hp == 10 && !buyHealthButton.Enabled && healBox.Maximum == 0);

                // Se elimina un objeto ofrecido: deja de ofrecerse sin errores
                int removedId = firstOffer.ItemId;
                new dataItem().DeleteItem(removedId);
                log.Check("A deleted item stops being offered", offersGrid.Rows.Count == 2
                    && offersGrid.Rows.Cast<DataGridViewRow>().All(r => ((ShopOfferDTO)r.DataBoundItem).ItemId != removedId));

                // Jugador muerto: la tienda se cierra sola
                using (var context = new AppDbContext())
                {
                    Player playerF = context.Players.First(p => p.Id == playerFId);
                    playerF.Alive = false;
                    context.SaveChanges();
                }
                DataSync.Notify(DataChange.Players);
                Application.DoEvents();
                log.Check("The shop closes when the active player dies", shopForm.IsDisposed && ActivePlayerSession.ActivePlayerId == null);
                if (!inventoryForm.IsDisposed)
                {
                    inventoryForm.Close();
                }

                // Menos de 3 objetos disponibles: se muestran los que existan
                ActivePlayerSession.SetActivePlayer(playerAId);
                foreach (Item item in new dataItem().GetItems().Skip(2).ToList())
                {
                    new dataItem().DeleteItem(item.Id);
                }
                shopForm = new Shop();
                shopForm.MdiParent = owner;
                shopForm.Show();
                offersGrid = (DataGridView)shopForm.Controls.Find("dgOffers", true)[0];
                log.Check("With only 2 items the shop shows 2 without errors", offersGrid.Rows.Count == 2);
                foreach (Item item in new dataItem().GetItems())
                {
                    new dataItem().DeleteItem(item.Id);
                }
                log.Check("With no items the shop shows an empty list and keeps working", offersGrid.Rows.Count == 0
                    && !((Button)shopForm.Controls.Find("btnBuyItem", true)[0]).Enabled);
                shopForm.Close();
                log.Check("No leaked subscriptions after the shop tests", DataSync.SubscriberCount == baseline);
            }
            catch (Exception ex)
            {
                log.Check("Unexpected exception in shop tests: " + ex.Message, false);
            }
            finally
            {
                if (shopForm != null && !shopForm.IsDisposed)
                {
                    shopForm.Close();
                }
                if (inventoryForm != null && !inventoryForm.IsDisposed)
                {
                    inventoryForm.Close();
                }
                AppDbContext.ConnectionString = originalConnection;
                ActivePlayerSession.Clear();
                Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
                try
                {
                    File.Delete(tempPath);
                }
                catch (IOException)
                {
                    // Si el archivo temporal sigue en uso, el sistema lo limpiara mas tarde
                }
            }
        }

        // ---------------------------------------------------------------- Ayudas para las pruebas de combate

        // Cambia la conexion a una base de datos temporal nueva y devuelve su ruta
        private static string UseTempDatabase()
        {
            string tempPath = Path.Combine(Path.GetTempPath(), "dto_selftest_" + Guid.NewGuid().ToString("N") + ".db");
            ActivePlayerSession.Clear();
            AppDbContext.ConnectionString = "Data Source=" + tempPath;
            return tempPath;
        }

        // Vuelve a la base de datos original y borra la temporal
        private static void RestoreDatabase(string originalConnection, string tempPath)
        {
            AppDbContext.ConnectionString = originalConnection;
            ActivePlayerSession.Clear();
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            try
            {
                File.Delete(tempPath);
            }
            catch (IOException)
            {
                // Si el archivo temporal sigue en uso, el sistema lo limpiara mas tarde
            }
        }

        // ---------------------------------------------------------------- 5) Combate: generacion y escalado de enemigos
        private static void RunEnemyScalingTests(Form owner, TestLog log)
        {
            log.Section("Combat: enemy generation and scaling (temporary database)");
            string originalConnection = AppDbContext.ConnectionString;
            string tempPath = string.Empty;
            int baseline = DataSync.SubscriberCount;
            int playerId = 0, otherId = 0;
            Battle? battleForm = null;
            try
            {
                tempPath = UseTempDatabase();

                // Formulas puras (no usan la base de datos)
                bool levelsInRange = true;
                int minSeen = int.MaxValue, maxSeen = int.MinValue;
                Random random = new Random(12345);
                for (int i = 0; i < 500; i++)
                {
                    int level = CombatLogic.PickEnemyLevel(5, random);
                    levelsInRange &= level >= 2 && level <= 8;
                    minSeen = Math.Min(minSeen, level);
                    maxSeen = Math.Max(maxSeen, level);
                }
                log.Check("Enemy level for a level 5 player is always between 2 and 8 (and reaches both ends)", levelsInRange && minSeen == 2 && maxSeen == 8);
                bool lowLevelsValid = true;
                for (int i = 0; i < 200; i++)
                {
                    int level = CombatLogic.PickEnemyLevel(1, random);
                    lowLevelsValid &= level >= 1 && level <= 4;
                    lowLevelsValid &= CombatLogic.PickEnemyLevel(0, random) >= 1;
                }
                log.Check("Enemy level never drops below 1 (level 1 player: 1 to 4)", lowLevelsValid);
                log.Check("Level 1 keeps the base stats (x1.0)", CombatLogic.ScaleStat(20, 1) == 20 && CombatLogic.GetStatFactor(1) == 1.0);
                log.Check("Level 11 doubles the base stats (x2.0)", CombatLogic.ScaleStat(20, 11) == 40);
                log.Check("Scaling is proportional to the level (20 -> 30 and 40 -> 60 at level 6)",
                    CombatLogic.ScaleStat(20, 6) == 30 && CombatLogic.ScaleStat(40, 6) == 60);
                log.Check("A base stat of 0 stays 0 and a positive stat never drops below 1",
                    CombatLogic.ScaleStat(0, 11) == 0 && CombatLogic.ScaleStat(1, 2) == 1);

                // Datos de prueba: 1 elemento, 2 enemigos y 2 jugadores
                int goblinId, slimeId;
                using (var context = new AppDbContext())
                {
                    context.Database.EnsureCreated();
                    var fire = new Element { Name = "Fire", AdvantageId = 1, ResistanceId = 1, NullId = 1 };
                    context.Elements.Add(fire);
                    context.SaveChanges();
                    var goblin = new Enemy { Name = "Goblin", Hp = 20, Atk = 10, Def = 5, ElementId = fire.Id };
                    var slime = new Enemy { Name = "Slime", Hp = 8, Atk = 3, Def = 0, ElementId = fire.Id };
                    context.Enemies.AddRange(goblin, slime);
                    var player = new Player { Name = "BattleA", Hp = 3, MaxHp = 10, Atk = 4, Def = 2, Nivel = 5, Exp = 0, Gold = 100, Alive = true };
                    var other = new Player { Name = "BattleOther", Hp = 5, MaxHp = 10, Atk = 4, Def = 2, Nivel = 1, Exp = 0, Gold = 100, Alive = true };
                    context.Players.AddRange(player, other);
                    context.SaveChanges();
                    goblinId = goblin.Id;
                    slimeId = slime.Id;
                    playerId = player.Id;
                    otherId = other.Id;
                }

                // Escalado: el enemigo base no se modifica
                Enemy baseGoblin = new DataEnemy().GetAllEnemies().First(e => e.Id == goblinId);
                BattleEnemy scaled = CombatLogic.CreateScaledEnemy(baseGoblin, 11);
                log.Check("The scaled enemy has x2.0 stats and full health", scaled.MaxHp == 40 && scaled.Hp == 40 && scaled.Atk == 20 && scaled.Def == 10 && scaled.Level == 11);
                log.Check("The scaled enemy remembers the base stats total (35) and its element",
                    scaled.BaseStatsTotal == 35 && scaled.BaseEnemyId == goblinId && scaled.ElementId == baseGoblin.ElementId && scaled.Name == "Goblin");
                scaled.Hp = 1;
                Enemy reloadedGoblin = new DataEnemy().GetAllEnemies().First(e => e.Id == goblinId);
                log.Check("The base enemy object and the database keep the base stats",
                    baseGoblin.Hp == 20 && baseGoblin.Atk == 10 && baseGoblin.Def == 5
                    && reloadedGoblin.Hp == 20 && reloadedGoblin.Atk == 10 && reloadedGoblin.Def == 5);

                // Seleccion aleatoria entre los enemigos de la base de datos
                HashSet<int> picked = new HashSet<int>();
                Random drawRandom = new Random(1);
                for (int i = 0; i < 200; i++)
                {
                    Enemy? drawn = new DataBattle().GetRandomEnemy(drawRandom);
                    if (drawn != null)
                    {
                        picked.Add(drawn.Id);
                    }
                }
                log.Check("Random selection returns the enemies stored in the database", picked.Count == 2 && picked.Contains(goblinId) && picked.Contains(slimeId));

                // Restricciones: un jugador en batalla no puede usar la tienda ni cambiar de jugador activo
                log.Check("A player can start a battle", BattleSession.TryStart(playerId));
                log.Check("A player cannot be in two battles at once", !BattleSession.TryStart(playerId) && BattleSession.IsInBattle(playerId));
                log.Check("Another player is not affected by that battle", !BattleSession.IsInBattle(otherId));
                int goldBefore = new DataPlayer().GetPlayerById(playerId)!.Gold;
                PurchaseResult healResult = new DataShop().BuyHealth(playerId, 1);
                PurchaseResult itemResult = new DataShop().BuyItem(playerId, 1, 1);
                log.Check("The shop refuses health purchases during a battle", healResult == PurchaseResult.InBattle);
                log.Check("The shop refuses item purchases during a battle", itemResult == PurchaseResult.InBattle);
                log.Check("Nothing was charged during the battle", new DataPlayer().GetPlayerById(playerId)!.Gold == goldBefore);
                ActivePlayerSession.SetActivePlayer(playerId);
                log.Check("The active player cannot be changed during a battle", !ActivePlayerSession.SetActivePlayer(otherId) && ActivePlayerSession.ActivePlayerId == playerId);
                BattleSession.End(playerId);
                log.Check("Ending the battle frees the player", !BattleSession.IsInBattle(playerId) && !BattleSession.IsAnyBattleActive);
                log.Check("The shop works again after the battle", new DataShop().BuyHealth(playerId, 1) == PurchaseResult.Success);
                log.Check("The active player can be changed after the battle", ActivePlayerSession.SetActivePlayer(otherId));

                // Formulario de batalla: nivel del enemigo dentro del rango y liberacion al cerrar
                ActivePlayerSession.SetActivePlayer(playerId);
                battleForm = new Battle();
                bool began = battleForm.Begin();
                log.Check("The battle form starts with a valid active player", began && BattleSession.IsInBattle(playerId));
                battleForm.MdiParent = owner;
                battleForm.Show();
                string enemyText = ((Label)battleForm.Controls.Find("lbEnemy", true)[0]).Text;
                System.Text.RegularExpressions.Match levelMatch = System.Text.RegularExpressions.Regex.Match(enemyText, @"\(Lv (\d+)\)");
                int shownLevel = levelMatch.Success ? int.Parse(levelMatch.Groups[1].Value) : -1;
                log.Check("The enemy shown has a level within 3 of the player's level (2 to 8)", shownLevel >= 2 && shownLevel <= 8);
                battleForm.Close();
                log.Check("Closing the battle form frees the player", !BattleSession.IsInBattle(playerId));
                log.Check("No leaked subscriptions after the battle form tests", DataSync.SubscriberCount == baseline);

                // Sin enemigos o sin jugador activo no se puede iniciar (la validacion se prueba sin abrir mensajes)
                ActivePlayerSession.Clear();
                log.Check("There is no valid active player after clearing the selection", ActivePlayerSession.GetActivePlayer() == null);
            }
            catch (Exception ex)
            {
                log.Check("Unexpected exception in enemy scaling tests: " + ex.Message, false);
            }
            finally
            {
                BattleSession.End(playerId);
                BattleSession.End(otherId);
                if (battleForm != null && !battleForm.IsDisposed)
                {
                    battleForm.Close();
                }
                RestoreDatabase(originalConnection, tempPath);
            }
        }

        // ---------------------------------------------------------------- 6) Combate: ataques, elementos y uso de objetos
        private static void RunTurnTests(Form owner, TestLog log)
        {
            log.Section("Combat: attacks, elements and item use (temporary database)");
            string originalConnection = AppDbContext.ConnectionString;
            string tempPath = string.Empty;
            int baseline = DataSync.SubscriberCount;
            Inventory? inventoryForm = null;
            Battle? battleForm = null;
            int heroId = 0, tankId = 0, uiHeroId = 0;
            try
            {
                tempPath = UseTempDatabase();

                // Datos de prueba. Elementos: Fire es fuerte contra Grass, Water resiste Fire, Stone es inmune a Fire y Earth no tiene vinculos
                int grassId, waterId, stoneId, earthId, orbId, gemId, heroOrbRow, heroGemRow, uiOrbRow;
                using (var context = new AppDbContext())
                {
                    context.Database.EnsureCreated();
                    var fire = new Element { Name = "Fire" };
                    var grass = new Element { Name = "Grass" };
                    var water = new Element { Name = "Water" };
                    var stone = new Element { Name = "Stone" };
                    var earth = new Element { Name = "Earth" };
                    context.Elements.AddRange(fire, grass, water, stone, earth);
                    context.SaveChanges();
                    fire.AdvantageId = grass.Id;
                    water.ResistanceId = fire.Id;
                    stone.NullId = fire.Id;
                    context.Enemies.Add(new Enemy { Name = "Dummy", Hp = 100, Atk = 1, Def = 1, ElementId = earth.Id });
                    var hero = new Player { Name = "Hero", Hp = 50, MaxHp = 50, Atk = 5, Def = 2, Nivel = 1, Exp = 0, Gold = 100, Alive = true };
                    var tank = new Player { Name = "Tank", Hp = 500, MaxHp = 500, Atk = 5, Def = 2, Nivel = 1, Exp = 0, Gold = 100, Alive = true };
                    var uiHero = new Player { Name = "UiHero", Hp = 500, MaxHp = 500, Atk = 5, Def = 5, Nivel = 1, Exp = 0, Gold = 100, Alive = true };
                    context.Players.AddRange(hero, tank, uiHero);
                    context.SaveChanges();
                    var orb = new Item { Name = "Fire Orb", Type = fire.Id, Value = 10 };
                    var gem = new Item { Name = "Water Gem", Type = water.Id, Value = 4 };
                    context.Items.AddRange(orb, gem);
                    context.SaveChanges();
                    var heroOrb = new Inventario { CharacterId = hero.Id, ItemId = orb.Id, Quantity = 3 };
                    var heroGem = new Inventario { CharacterId = hero.Id, ItemId = gem.Id, Quantity = 1 };
                    var uiOrb = new Inventario { CharacterId = uiHero.Id, ItemId = orb.Id, Quantity = 3 };
                    context.Inventarios.AddRange(heroOrb, heroGem, uiOrb);
                    context.SaveChanges();
                    grassId = grass.Id;
                    waterId = water.Id;
                    stoneId = stone.Id;
                    earthId = earth.Id;
                    orbId = orb.Id;
                    gemId = gem.Id;
                    heroId = hero.Id;
                    tankId = tank.Id;
                    uiHeroId = uiHero.Id;
                    heroOrbRow = heroOrb.Id;
                    heroGemRow = heroGem.Id;
                    uiOrbRow = uiOrb.Id;
                }

                // Crea una batalla de nivel 1 contra un enemigo con las estadisticas indicadas
                Combate NewFight(int playerId, int elementId, int hp, int atk, int def, Random random)
                {
                    Enemy baseEnemy = new Enemy { Name = "Dummy", Hp = hp, Atk = atk, Def = def, ElementId = elementId };
                    return new Combate(playerId, CombatLogic.CreateScaledEnemy(baseEnemy, 1), random);
                }
                int QuantityOf(int playerId, int itemId)
                {
                    return new DataInventory().GetInventoryByCharacter(playerId).Where(r => r.ItemId == itemId).Sum(r => r.Quantity);
                }
                int HpOf(int playerId)
                {
                    return new DataPlayer().GetPlayerById(playerId)!.Hp;
                }

                // Ataque con objeto contra un enemigo debil: (ATK 5 + objeto 10 - DEF 0) x 1.5 = 23
                Combate fight = NewFight(heroId, grassId, 100, 3, 0, new Random(1));
                TurnReport report = fight.PlayerUseItem(heroOrbRow);
                log.Check("An item attack against a weak enemy deals 23 damage (15 x 1.5)", report.Success && fight.Enemy.Hp == 77);
                log.Check("The weak hit is reported as Weak", report.Lines.Any(l => l.Contains("Weak")) && report.Lines.Any(l => l.Contains("Fire Orb")));
                log.Check("The enemy counterattacks (ATK 3 - DEF 2 = 1 damage)", HpOf(heroId) == 49 && fight.Round == 1 && fight.Outcome == BattleOutcome.Ongoing);
                log.Check("Using an item consumes one unit (3 -> 2)", QuantityOf(heroId, orbId) == 2);

                // Enemigo resistente: 15 x 0.5 = 7.5 -> 8
                fight = NewFight(heroId, waterId, 100, 3, 0, new Random(1));
                report = fight.PlayerUseItem(heroOrbRow);
                log.Check("An item attack against a resistant enemy deals 8 damage (15 x 0.5)", report.Success && fight.Enemy.Hp == 92 && report.Lines.Any(l => l.Contains("Resistant")));
                log.Check("The second unit is consumed (2 -> 1)", QuantityOf(heroId, orbId) == 1);

                // Enemigo inmune: 0 de dano, pero el objeto se consume y el enemigo contraataca. La ultima unidad elimina el registro
                fight = NewFight(heroId, stoneId, 100, 3, 0, new Random(1));
                report = fight.PlayerUseItem(heroOrbRow);
                log.Check("An immune enemy takes no damage", report.Success && fight.Enemy.Hp == 100 && report.Lines.Any(l => l.Contains("immune")));
                log.Check("The last unit is consumed and the inventory row disappears",
                    QuantityOf(heroId, orbId) == 0 && !new DataInventory().translateInventory(heroId).Any(d => d.ItemId == orbId));
                log.Check("The enemy still counterattacked after an immune hit", HpOf(heroId) == 47);

                // Un objeto agotado ya no se puede usar y no cambia nada
                fight = NewFight(heroId, earthId, 100, 3, 0, new Random(1));
                report = fight.PlayerUseItem(heroOrbRow);
                log.Check("A consumed item cannot be used again", !report.Success && report.Message.Length > 0);
                log.Check("A failed turn changes nothing (no round, no damage, no counterattack)", fight.Round == 0 && fight.Enemy.Hp == 100 && HpOf(heroId) == 47);
                report = fight.PlayerUseItem(999999);
                log.Check("An inventory record that does not exist is rejected", !report.Success && fight.Round == 0);
                BattleActionResult atomic = new DataBattle().CommitTurn(new TurnCommit { PlayerId = heroId, InventoryId = 999999, DamageToPlayer = 10 }, out Player? ignoredPlayer);
                log.Check("A turn that fails saves nothing (the damage is not applied)", atomic == BattleActionResult.ItemUnavailable && HpOf(heroId) == 47);

                // Objeto de otro elemento contra un enemigo sin vinculos: (5 + 4 - 1) x 1 = 8
                fight = NewFight(heroId, earthId, 100, 1, 1, new Random(1));
                report = fight.PlayerUseItem(heroGemRow);
                log.Check("An item attack against a normal enemy deals 8 damage ((5 + 4 - 1) x 1.0)", report.Success && fight.Enemy.Hp == 92 && HpOf(heroId) == 46 && QuantityOf(heroId, gemId) == 0);

                // Ataque normal: elemento al azar. Contra un enemigo sin vinculos siempre hace (5 - 1) x 1 = 4
                Combate normalFight = NewFight(tankId, earthId, 1000, 1, 1, new Random(7));
                HashSet<string> elementsUsed = new HashSet<string>();
                bool allNormal = true;
                for (int i = 0; i < 40; i++)
                {
                    TurnReport attack = normalFight.PlayerAttack();
                    allNormal &= attack.Success;
                    foreach (string line in attack.Lines)
                    {
                        System.Text.RegularExpressions.Match match = System.Text.RegularExpressions.Regex.Match(line, @"Normal attack \[([^\]]+)\]");
                        if (match.Success)
                        {
                            elementsUsed.Add(match.Groups[1].Value);
                        }
                    }
                }
                log.Check("40 normal attacks deal 4 damage each against a normal enemy", allNormal && normalFight.Enemy.Hp == 840 && normalFight.Round == 40 && HpOf(tankId) == 460);
                log.Check("The normal attack uses different random elements", elementsUsed.Count >= 3);
                log.Check("Normal attacks do not consume items", new DataInventory().GetInventoryByCharacter(tankId).Count == 0);
                Combate armored = NewFight(tankId, earthId, 100, 1, 50, new Random(3));
                armored.PlayerAttack();
                log.Check("A normal hit against a very high defense still deals at least 1 damage", armored.Enemy.Hp == 99);

                // Sincronizacion: el formulario de inventario se actualiza solo al usar un objeto
                ActivePlayerSession.SetActivePlayer(uiHeroId);
                inventoryForm = new Inventory();
                inventoryForm.MdiParent = owner;
                inventoryForm.Show();
                DataGridView invGrid = (DataGridView)inventoryForm.Controls.Find("dgInventory", true)[0];
                int OrbShownInInventory()
                {
                    return invGrid.Rows.Cast<DataGridViewRow>().Select(r => (InventoryDTO)r.DataBoundItem).Where(d => d.Name == "Fire Orb").Sum(d => d.Quantity);
                }
                log.Check("The inventory form shows 3 orbs before the battle", OrbShownInInventory() == 3);
                DataChange received = DataChange.None;
                Action<DataChange> recorder = change => received |= change;
                DataSync.Changed += recorder;
                Combate uiFight = NewFight(uiHeroId, earthId, 1000, 1, 1, new Random(5));
                uiFight.PlayerUseItem(uiOrbRow);
                DataSync.Changed -= recorder;
                Application.DoEvents();
                log.Check("Using an item notifies players and inventory changes", (received & DataChange.Players) != DataChange.None && (received & DataChange.Inventory) != DataChange.None);
                log.Check("The inventory form updates by itself (3 -> 2)", OrbShownInInventory() == 2);

                // Formulario de batalla: ataque normal y ataque con objeto desde los botones
                battleForm = new Battle();
                log.Check("The battle form starts against an enemy from the database", battleForm.Begin() && BattleSession.IsInBattle(uiHeroId));
                battleForm.MdiParent = owner;
                battleForm.Show();
                ListBox logBox = (ListBox)battleForm.Controls.Find("lstLog", true)[0];
                DataGridView itemGrid = (DataGridView)battleForm.Controls.Find("dgItems", true)[0];
                Button attackButton = (Button)battleForm.Controls.Find("btnAttack", true)[0];
                Button itemButton = (Button)battleForm.Controls.Find("btnUseItem", true)[0];
                log.Check("The battle form lists the player's items and enables both actions", itemGrid.Rows.Count == 1 && attackButton.Enabled && itemButton.Enabled);
                attackButton.PerformClick();
                log.Check("The normal attack button adds the turn to the battle log", logBox.Items.Count >= 4);
                itemGrid.CurrentCell = itemGrid.Rows[0].Cells["Name"];
                itemButton.PerformClick();
                Application.DoEvents();
                log.Check("The item button consumes one unit (2 -> 1)", QuantityOf(uiHeroId, orbId) == 1);
                log.Check("The battle form and the inventory form both show the new quantity",
                    ((InventoryDTO)itemGrid.Rows[0].DataBoundItem).Quantity == 1 && OrbShownInInventory() == 1);
                battleForm.Close();
                log.Check("Closing the battle frees the player", !BattleSession.IsInBattle(uiHeroId));
                inventoryForm.Close();
                log.Check("No leaked subscriptions after the turn tests", DataSync.SubscriberCount == baseline);
            }
            catch (Exception ex)
            {
                log.Check("Unexpected exception in turn tests: " + ex.Message, false);
            }
            finally
            {
                BattleSession.End(heroId);
                BattleSession.End(tankId);
                BattleSession.End(uiHeroId);
                if (battleForm != null && !battleForm.IsDisposed)
                {
                    battleForm.Close();
                }
                if (inventoryForm != null && !inventoryForm.IsDisposed)
                {
                    inventoryForm.Close();
                }
                RestoreDatabase(originalConnection, tempPath);
            }
        }

        // ---------------------------------------------------------------- 7) Combate: recompensas y fin de batalla
        private static void RunBattleCompletionTests(Form owner, TestLog log)
        {
            log.Section("Combat: rewards, battle end and combat state (temporary database)");
            string originalConnection = AppDbContext.ConnectionString;
            string tempPath = string.Empty;
            int baseline = DataSync.SubscriberCount;
            List<int> playerIds = new List<int>();
            Stats? statsForm = null;
            Battle? battleForm = null;
            try
            {
                tempPath = UseTempDatabase();

                // Datos de prueba: Earth no tiene vinculos (multiplicador 1.0), Fire es fuerte contra Grass.
                // El unico enemigo de la base de datos es Dummy con estadisticas base 10 / 1 / 0 (total base 11)
                int earthId, orbId, orbRowHeroId = 0;
                using (var context = new AppDbContext())
                {
                    context.Database.EnsureCreated();
                    var fire = new Element { Name = "Fire" };
                    var grass = new Element { Name = "Grass" };
                    var earth = new Element { Name = "Earth" };
                    context.Elements.AddRange(fire, grass, earth);
                    context.SaveChanges();
                    fire.AdvantageId = grass.Id;
                    context.Enemies.Add(new Enemy { Name = "Dummy", Hp = 10, Atk = 1, Def = 0, ElementId = earth.Id });
                    var orb = new Item { Name = "Fire Orb", Type = fire.Id, Value = 10 };
                    context.Items.Add(orb);
                    context.SaveChanges();
                    earthId = earth.Id;
                    orbId = orb.Id;
                }

                // Crea un jugador de prueba (vida actual, vida maxima, ataque, defensa y nivel) y devuelve su Id
                int NewPlayer(string name, int hp, int maxHp, int atk, int def, int level)
                {
                    using (var context = new AppDbContext())
                    {
                        var player = new Player { Name = name, Hp = hp, MaxHp = maxHp, Atk = atk, Def = def, Nivel = level, Exp = 0, Gold = 100, Alive = true };
                        context.Players.Add(player);
                        context.SaveChanges();
                        playerIds.Add(player.Id);
                        return player.Id;
                    }
                }
                // Crea una batalla contra un enemigo base con las estadisticas y el nivel indicados
                Combate NewFight(int playerId, int hp, int atk, int def, int level)
                {
                    Enemy baseEnemy = new Enemy { Name = "Dummy", Hp = hp, Atk = atk, Def = def, ElementId = earthId };
                    return new Combate(playerId, CombatLogic.CreateScaledEnemy(baseEnemy, level), new Random(1));
                }
                Player PlayerOf(int id)
                {
                    return new DataPlayer().GetPlayerById(id)!;
                }
                int QuantityOf(int playerId)
                {
                    return new DataInventory().GetInventoryByCharacter(playerId).Where(r => r.ItemId == orbId).Sum(r => r.Quantity);
                }

                // Formulas de recompensa (funciones puras)
                log.Check("Reward formula: base total 11 at level 1 gives 6 gold and 6 EXP",
                    CombatLogic.CalculateGoldReward(11, 1) == 6 && CombatLogic.CalculateExpReward(11, 1) == 6);
                log.Check("Reward formula: a very low base total (3) still gives a small reward (2 gold, 2 EXP)",
                    CombatLogic.CalculateGoldReward(3, 1) == 2 && CombatLogic.CalculateExpReward(3, 1) == 2);
                log.Check("Reward formula: a base total of 0 never gives less than 1",
                    CombatLogic.CalculateGoldReward(0, 1) == 1 && CombatLogic.CalculateExpReward(0, 1) == 1);
                log.Check("Reward formula: a high base total (300) at level 1 gives 150 gold and 150 EXP",
                    CombatLogic.CalculateGoldReward(300, 1) == 150 && CombatLogic.CalculateExpReward(300, 1) == 150);
                log.Check("Reward formula: base 300 at level 10 gives 285 gold (x1.9) and 1500 EXP (x10)",
                    CombatLogic.CalculateGoldReward(300, 10) == 285 && CombatLogic.CalculateExpReward(300, 10) == 1500);
                log.Check("Reward formula: absurd values are capped",
                    CombatLogic.CalculateGoldReward(100000000, 50) == CombatLogic.MaxReward && CombatLogic.CalculateExpReward(100000000, 50) == CombatLogic.MaxReward);

                // 1) Victoria: el jugador ya esta en combate (la tienda esta bloqueada) y el turno derrota al enemigo
                int victorId = NewPlayer("Victor", 40, 50, 50, 2, 1);
                Combate fight = NewFight(victorId, 10, 1, 0, 1);
                log.Check("The player starts the battle", BattleSession.TryStart(victorId));
                log.Check("The shop refuses health during the battle even if the player is hurt", new DataShop().BuyHealth(victorId, 1) == PurchaseResult.InBattle);
                DataChange received = DataChange.None;
                Action<DataChange> recorder = change => received |= change;
                DataSync.Changed += recorder;
                TurnReport report = fight.PlayerAttack();
                DataSync.Changed -= recorder;
                log.Check("Defeating the enemy ends the battle with a victory", report.Success && fight.IsFinished && fight.Outcome == BattleOutcome.Victory && report.Outcome == BattleOutcome.Victory);
                log.Check("The report shows 6 gold and 6 EXP and the log mentions them",
                    report.GoldReward == 6 && report.ExpReward == 6 && report.Lines.Any(l => l.Contains("6 gold") && l.Contains("6 EXP")) && report.Lines.Any(l => l.Contains("defeated")));
                Player after = PlayerOf(victorId);
                log.Check("The rewards are saved (gold 100 -> 106, EXP 0 -> 6) and the enemy did not counterattack", after.Gold == 106 && after.Exp == 6 && after.Hp == 40 && fight.Round == 1);
                log.Check("The player is free after the victory", !BattleSession.IsInBattle(victorId) && !BattleSession.IsAnyBattleActive);
                log.Check("The players notification was sent", (received & DataChange.Players) != DataChange.None);

                // 7) Terminar la batalla mas de una vez: ninguna accion posterior entrega nada ni cambia datos
                TurnReport again = fight.PlayerAttack();
                TurnReport againItem = fight.PlayerUseItem(1);
                fight.Abort();
                after = PlayerOf(victorId);
                log.Check("A finished battle rejects more turns and gives no second reward", !again.Success && !againItem.Success && after.Gold == 106 && after.Exp == 6 && fight.Round == 1 && !fight.WasAborted);
                log.Check("A stale finished battle does not release a newer battle of the same player", BattleSession.TryStart(victorId) && !fight.PlayerAttack().Success && BattleSession.IsInBattle(victorId));
                BattleSession.End(victorId);
                log.Check("The shop works again after the battle (HP 40 -> 41, 2 gold)", new DataShop().BuyHealth(victorId, 1) == PurchaseResult.Success && PlayerOf(victorId).Hp == 41 && PlayerOf(victorId).Gold == 104);

                // 2) Derrota: el contraataque deja al jugador sin vida. No hay recompensas y el combate no continua
                int weakId = NewPlayer("Weakling", 3, 3, 1, 0, 1);
                BattleSession.TryStart(weakId);
                fight = NewFight(weakId, 1000, 20, 0, 1);
                report = fight.PlayerAttack();
                after = PlayerOf(weakId);
                log.Check("Losing ends the battle with a defeat", report.Success && fight.IsFinished && fight.Outcome == BattleOutcome.Defeat && report.Outcome == BattleOutcome.Defeat);
                log.Check("A defeat gives no rewards (gold and EXP unchanged)", report.GoldReward == 0 && report.ExpReward == 0 && after.Gold == 100 && after.Exp == 0 && after.Hp == 0);
                log.Check("The player is free after the defeat", !BattleSession.IsInBattle(weakId));
                int roundAfterDefeat = fight.Round;
                log.Check("The battle does not continue after the defeat", !fight.PlayerAttack().Success && fight.Round == roundAfterDefeat);

                // 3) Enemigo con estadisticas base bajas (total 3): 2 de oro y 2 de EXP
                int lowId = NewPlayer("LowBase", 50, 50, 50, 5, 1);
                fight = NewFight(lowId, 1, 1, 1, 1);
                fight.PlayerAttack();
                after = PlayerOf(lowId);
                log.Check("A weak enemy (base total 3) gives a small reward", fight.Outcome == BattleOutcome.Victory && after.Gold == 102 && after.Exp == 2);

                // 4) Enemigo con estadisticas base altas (total 300): 150 de oro y 150 de EXP
                int highId = NewPlayer("HighBase", 500, 500, 500, 10, 1);
                fight = NewFight(highId, 100, 100, 100, 1);
                fight.PlayerAttack();
                after = PlayerOf(highId);
                log.Check("A strong enemy (base total 300) gives a large reward", fight.Outcome == BattleOutcome.Victory && after.Gold == 250 && after.Exp == 150);

                // 5) Jugador de nivel muy superior al enemigo original: el enemigo se escala, pero la recompensa usa las estadisticas BASE
                int elderId = NewPlayer("Elder", 500, 500, 500, 10, 30);
                int elderLevel = CombatLogic.PickEnemyLevel(30, new Random(3));
                fight = NewFight(elderId, 10, 1, 0, elderLevel);
                int expectedGold = CombatLogic.CalculateGoldReward(11, elderLevel);
                int expectedExp = CombatLogic.CalculateExpReward(11, elderLevel);
                fight.PlayerAttack();
                after = PlayerOf(elderId);
                log.Check("A high level player fights an enemy of level 27 to 33", elderLevel >= 27 && elderLevel <= 33);
                log.Check("The scaled enemy has more HP than the base, but the reward uses the base total (11)", fight.Enemy.MaxHp > 10 && fight.Enemy.BaseStatsTotal == 11);
                log.Check("The reward matches the formulas for the enemy level and is within limits",
                    fight.Outcome == BattleOutcome.Victory && after.Gold == 100 + expectedGold && after.Exp == expectedExp && expectedGold >= 1 && expectedExp <= CombatLogic.MaxReward);
                Enemy storedEnemy = new DataEnemy().GetAllEnemies().Single();
                log.Check("The enemy stored in the database keeps its base stats", storedEnemy.Hp == 10 && storedEnemy.Atk == 1 && storedEnemy.Def == 0);

                // 6) Varios objetos en una misma batalla: cada uso gasta una unidad y la recompensa se entrega una sola vez
                int heroId = NewPlayer("Hero", 50, 50, 5, 2, 1);
                using (var context = new AppDbContext())
                {
                    var row = new Inventario { CharacterId = heroId, ItemId = orbId, Quantity = 3 };
                    context.Inventarios.Add(row);
                    context.SaveChanges();
                    orbRowHeroId = row.Id;
                }
                BattleSession.TryStart(heroId);
                fight = NewFight(heroId, 40, 3, 0, 1);
                TurnReport first = fight.PlayerUseItem(orbRowHeroId);
                bool firstOk = first.Success && fight.Outcome == BattleOutcome.Ongoing && QuantityOf(heroId) == 2 && fight.Enemy.Hp == 25;
                TurnReport second = fight.PlayerUseItem(orbRowHeroId);
                bool secondOk = second.Success && fight.Outcome == BattleOutcome.Ongoing && QuantityOf(heroId) == 1 && fight.Enemy.Hp == 10 && BattleSession.IsInBattle(heroId);
                TurnReport third = fight.PlayerUseItem(orbRowHeroId);
                after = PlayerOf(heroId);
                log.Check("The first two item attacks consume one unit each and the battle goes on", firstOk && secondOk);
                log.Check("The third item attack defeats the enemy and the last unit is consumed exactly once", third.Success && fight.Outcome == BattleOutcome.Victory && QuantityOf(heroId) == 0);
                log.Check("The reward for base total 43 (22 gold, 22 EXP) is given once and the two counterattacks were applied (HP 50 -> 48)",
                    third.GoldReward == 22 && third.ExpReward == 22 && after.Gold == 122 && after.Exp == 22 && after.Hp == 48);
                log.Check("The player is free after using several items", !BattleSession.IsInBattle(heroId));

                // 9) Excepcion durante la batalla: no se guarda nada, no se entregan recompensas y el jugador puede quedar libre
                int errorId = NewPlayer("Faulty", 50, 50, 50, 2, 1);
                BattleSession.TryStart(errorId);
                fight = NewFight(errorId, 10, 1, 0, 1);
                string goodConnection = AppDbContext.ConnectionString;
                AppDbContext.ConnectionString = "Data Source=" + Path.Combine(Path.GetTempPath(), "dto_missing_" + Guid.NewGuid().ToString("N"), "x.db");
                bool threw = false;
                try
                {
                    fight.PlayerAttack();
                }
                catch (Exception)
                {
                    threw = true;
                }
                AppDbContext.ConnectionString = goodConnection;
                after = PlayerOf(errorId);
                log.Check("A database failure during a turn raises an exception", threw);
                log.Check("The failed turn changed nothing and the battle is still valid", !fight.IsFinished && fight.Round == 0 && after.Gold == 100 && after.Exp == 0 && after.Hp == 50);
                TurnReport retry = NewFight(errorId, 10, 1, 0, 1).PlayerAttack();
                log.Check("The next turn is accepted again after the failure (the turn guard was released)", retry.Success && PlayerOf(errorId).Gold == 106);
                BattleSession.End(errorId);
                BattleSession.TryStart(errorId);
                fight = NewFight(errorId, 10, 1, 0, 1);
                fight.Abort();
                log.Check("Cancelling a battle frees the player and gives no rewards", fight.IsFinished && fight.WasAborted && !BattleSession.IsInBattle(errorId) && PlayerOf(errorId).Gold == 106);
                log.Check("A cancelled battle accepts no more turns", !fight.PlayerAttack().Success && PlayerOf(errorId).Gold == 106);

                // 10) Segunda batalla simultanea y acceso a PlayerCRUD: el jugador en combate no se puede eliminar
                int doomedId = NewPlayer("Doomed", 50, 50, 5, 2, 1);
                log.Check("The first battle starts", BattleSession.TryStart(doomedId));
                log.Check("A second battle cannot start while one is active", !BattleSession.TryStart(doomedId) && BattleSession.IsAnyBattleActive);
                new DataPlayer().DeletePlayer(doomedId);
                log.Check("A player in a battle cannot be deleted", new DataPlayer().GetPlayerById(doomedId) != null);
                BattleSession.End(doomedId);
                log.Check("After the battle a new one can start", BattleSession.TryStart(doomedId));
                BattleSession.End(doomedId);
                new DataPlayer().DeletePlayer(doomedId);
                log.Check("After the battle the player can be deleted", new DataPlayer().GetPlayerById(doomedId) == null);

                // Sincronizacion con formularios abiertos: Stats y Battle (con los mensajes desactivados)
                int uiId = NewPlayer("UiHero", 500, 500, 5000, 5, 1);
                ActivePlayerSession.SetActivePlayer(uiId);
                statsForm = new Stats();
                statsForm.MdiParent = owner;
                statsForm.Show();
                Label goldLabel = (Label)statsForm.Controls.Find("lbValGold", true)[0];
                Label expLabel = (Label)statsForm.Controls.Find("lbValExp", true)[0];
                log.Check("The stats form starts with 100 gold and 0 EXP", goldLabel.Text == "100" && expLabel.Text == "0");

                battleForm = new Battle();
                battleForm.SuppressDialogs = true;
                log.Check("The battle form starts", battleForm.Begin() && BattleSession.IsInBattle(uiId) && battleForm.IsBattleOngoing);
                battleForm.MdiParent = owner;
                battleForm.Show();
                Button attackButton = (Button)battleForm.Controls.Find("btnAttack", true)[0];
                Button newBattleButton = (Button)battleForm.Controls.Find("btnNewBattle", true)[0];
                log.Check("During the battle the new battle button is disabled and the form cannot be left", !newBattleButton.Enabled && attackButton.Enabled && battleForm.IsBattleOngoing);
                log.Check("The battle form refuses to start a second battle for the same player", !battleForm.Begin() && BattleSession.IsInBattle(uiId));
                attackButton.PerformClick();
                Application.DoEvents();
                Player uiAfter = PlayerOf(uiId);
                log.Check("The victory from the form gives gold and EXP", uiAfter.Gold > 100 && uiAfter.Exp > 0);
                log.Check("The stats form shows the new gold and EXP by itself", goldLabel.Text == uiAfter.Gold.ToString() && expLabel.Text == uiAfter.Exp.ToString());
                log.Check("After the victory the player is free, attacks are disabled and a new battle is offered",
                    !BattleSession.IsInBattle(uiId) && !attackButton.Enabled && newBattleButton.Enabled && !battleForm.IsBattleOngoing);
                int firstGold = uiAfter.Gold;
                newBattleButton.PerformClick();
                Application.DoEvents();
                log.Check("The new battle button starts another battle", BattleSession.IsInBattle(uiId) && battleForm.IsBattleOngoing && attackButton.Enabled && !newBattleButton.Enabled);
                attackButton.PerformClick();
                Application.DoEvents();
                log.Check("The second victory adds a second reward", PlayerOf(uiId).Gold > firstGold && !BattleSession.IsInBattle(uiId));
                battleForm.Close();
                statsForm.Close();
                log.Check("No leaked subscriptions after the battle completion tests", DataSync.SubscriberCount == baseline);
            }
            catch (Exception ex)
            {
                log.Check("Unexpected exception in battle completion tests: " + ex.Message, false);
            }
            finally
            {
                foreach (int id in playerIds)
                {
                    BattleSession.End(id);
                }
                if (battleForm != null && !battleForm.IsDisposed)
                {
                    battleForm.Close();
                }
                if (statsForm != null && !statsForm.IsDisposed)
                {
                    statsForm.Close();
                }
                RestoreDatabase(originalConnection, tempPath);
            }
        }

        // ---------------------------------------------------------------- 8) Experiencia, subida de nivel y formulario Stats
        private static void RunExperienceTests(Form owner, TestLog log)
        {
            log.Section("Experience, level up and stats form (temporary database)");
            string originalConnection = AppDbContext.ConnectionString;
            string tempPath = string.Empty;
            int baseline = DataSync.SubscriberCount;
            List<int> playerIds = new List<int>();
            Stats? statsForm = null;
            try
            {
                tempPath = UseTempDatabase();

                int earthId;
                using (var context = new AppDbContext())
                {
                    context.Database.EnsureCreated();
                    var earth = new Element { Name = "Earth" };
                    context.Elements.Add(earth);
                    context.SaveChanges();
                    earthId = earth.Id;
                }

                // Crea un jugador de prueba (vida actual, vida maxima, ataque, defensa, nivel y experiencia) y devuelve su Id
                int NewPlayer(string name, int hp, int maxHp, int atk, int def, int level, int exp, bool alive = true)
                {
                    using (var context = new AppDbContext())
                    {
                        var player = new Player { Name = name, Hp = hp, MaxHp = maxHp, Atk = atk, Def = def, Nivel = level, Exp = exp, Gold = 100, Alive = alive };
                        context.Players.Add(player);
                        context.SaveChanges();
                        playerIds.Add(player.Id);
                        return player.Id;
                    }
                }
                Player PlayerOf(int id)
                {
                    return new DataPlayer().GetPlayerById(id)!;
                }
                // Guarda un turno que solo entrega experiencia (el mismo camino y la misma transaccion que usa el combate)
                BattleActionResult lastResult = BattleActionResult.Success;
                TurnCommit GiveExp(int id, int exp)
                {
                    TurnCommit turn = new TurnCommit { PlayerId = id, ExpReward = exp };
                    lastResult = new DataBattle().CommitTurn(turn, out Player? ignored);
                    return turn;
                }

                // Formula y calculo (funciones puras)
                log.Check("Formula: level 1 needs 30 EXP, level 2 needs 85 and level 3 needs 156",
                    ExperienceLogic.GetExpForNextLevel(1) == 30 && ExperienceLogic.GetExpForNextLevel(2) == 85 && ExperienceLogic.GetExpForNextLevel(3) == 156);
                bool increasing = true;
                for (int level = 1; level < ExperienceLogic.MaxLevel; level++)
                {
                    if (ExperienceLogic.GetExpForNextLevel(level + 1) <= ExperienceLogic.GetExpForNextLevel(level))
                    {
                        increasing = false;
                    }
                }
                log.Check("Formula: the EXP needed grows with every level (never the same twice)", increasing);
                ExperienceResult pure = ExperienceLogic.AddExperience(1, 0, 30 + 85 + 156 + 7);
                log.Check("Calculation: 278 EXP from level 1 gives level 4 with 7 left over", pure.Level == 4 && pure.Exp == 7 && pure.LevelsGained == 3);
                pure = ExperienceLogic.AddExperience(ExperienceLogic.MaxLevel, 10, 20);
                log.Check("Calculation: at the maximum level the EXP is kept and the level does not change", pure.Level == ExperienceLogic.MaxLevel && pure.Exp == 30 && pure.LevelsGained == 0);

                // 1) EXP insuficiente
                int lowId = NewPlayer("LowXp", 50, 50, 5, 2, 1, 0);
                TurnCommit turn1 = GiveExp(lowId, 29);
                Player low = PlayerOf(lowId);
                log.Check("1) Insufficient EXP: 29 EXP at level 1 keeps level 1 with 29 EXP and no level up reported",
                    lastResult == BattleActionResult.Success && low.Nivel == 1 && low.Exp == 29 && turn1.LevelsGained == 0 && turn1.NewLevel == 0);

                // 2) EXP exacta
                TurnCommit turn2 = GiveExp(lowId, 1);
                low = PlayerOf(lowId);
                log.Check("2) Exact EXP: reaching exactly 30 EXP gives level 2 with 0 EXP left",
                    low.Nivel == 2 && low.Exp == 0 && turn2.LevelsGained == 1 && turn2.NewLevel == 2);

                // 3) EXP que supera lo necesario: se conserva la sobrante
                int overId = NewPlayer("OverXp", 50, 50, 5, 2, 1, 10);
                TurnCommit turn3 = GiveExp(overId, 35);
                Player over = PlayerOf(overId);
                log.Check("3) More than needed: 10 + 35 EXP gives level 2 and keeps the 15 EXP left over",
                    over.Nivel == 2 && over.Exp == 15 && turn3.LevelsGained == 1);

                // 4) EXP para varios niveles en un solo evento
                int manyId = NewPlayer("ManyXp", 50, 50, 5, 2, 1, 0);
                TurnCommit turn4 = GiveExp(manyId, 30 + 85 + 156 + 7);
                Player many = PlayerOf(manyId);
                log.Check("4) Several levels at once: 278 EXP gives level 4 with 7 EXP left over and reports 3 levels",
                    many.Nivel == 4 && many.Exp == 7 && turn4.LevelsGained == 3 && turn4.NewLevel == 4);

                // Un turno fallido o un jugador muerto no cambian nivel ni experiencia
                int atomicId = NewPlayer("AtomicXp", 50, 50, 5, 2, 1, 20);
                BattleActionResult atomic = new DataBattle().CommitTurn(new TurnCommit { PlayerId = atomicId, InventoryId = 999999, ExpReward = 500 }, out Player? atomicPlayer);
                Player atomicAfter = PlayerOf(atomicId);
                log.Check("A failed turn (missing item) does not give EXP or levels",
                    atomic == BattleActionResult.ItemUnavailable && atomicAfter.Nivel == 1 && atomicAfter.Exp == 20);
                int deadXpId = NewPlayer("DeadXp", 0, 50, 5, 2, 1, 0, false);
                TurnCommit deadTurn = GiveExp(deadXpId, 500);
                Player deadXp = PlayerOf(deadXpId);
                log.Check("A dead player receives no EXP and does not level up",
                    lastResult == BattleActionResult.PlayerDead && deadXp.Nivel == 1 && deadXp.Exp == 0 && deadTurn.LevelsGained == 0);
                int fallenId = NewPlayer("FallenXp", 5, 50, 5, 2, 1, 0);
                new DataBattle().CommitTurn(new TurnCommit { PlayerId = fallenId, DamageToPlayer = 99, ExpReward = 500 }, out Player? fallenPlayer);
                Player fallen = PlayerOf(fallenId);
                log.Check("A player defeated in the same turn receives no EXP", !fallen.Alive && fallen.Nivel == 1 && fallen.Exp == 0);

                // 5) Cambio entre jugadores con el formulario de estadisticas abierto
                int aId = NewPlayer("StatsA", 40, 50, 5, 2, 1, 15);
                int bId = NewPlayer("StatsB", 30, 60, 7, 3, 3, 100);
                int deadId = NewPlayer("StatsDead", 0, 20, 5, 2, 4, 0, false);
                ActivePlayerSession.SetActivePlayer(aId);
                statsForm = new Stats();
                statsForm.MdiParent = owner;
                statsForm.Show();
                string TextOf(string controlName)
                {
                    return statsForm!.Controls.Find(controlName, true)[0].Text;
                }
                ProgressBar bar = (ProgressBar)statsForm.Controls.Find("pbExp", true)[0];
                log.Check("The stats form shows only the active player (name, level, EXP, EXP needed, gold, HP and status)",
                    TextOf("lbValName") == "StatsA" && TextOf("lbValLevel") == "1" && TextOf("lbValExp") == "15" && TextOf("lbValExpNeeded") == "30"
                    && TextOf("lbValGold") == "100" && TextOf("lbValHp") == "40 / 50" && TextOf("lbValStatus") == "Alive");
                log.Check("The progress bar shows 15 of 30 (50%)", bar.Maximum == 30 && bar.Value == 15 && TextOf("lbValExpPercent") == "50%");

                log.Check("Switching to another alive player works", ActivePlayerSession.SetActivePlayer(bId));
                Application.DoEvents();
                log.Check("The stats form updates by itself with the new player's level, EXP and progress",
                    TextOf("lbValName") == "StatsB" && TextOf("lbValLevel") == "3" && TextOf("lbValExp") == "100" && TextOf("lbValExpNeeded") == "156"
                    && bar.Maximum == 156 && bar.Value == 100 && TextOf("lbValExpPercent") == "64%" && TextOf("lbValHp") == "30 / 60");

                // 6) Jugador muerto
                log.Check("A dead player cannot be selected and the active player does not change",
                    !ActivePlayerSession.SetActivePlayer(deadId) && ActivePlayerSession.ActivePlayerId == bId);
                log.Check("The selector list does not include dead players", !ActivePlayerSession.GetSelectablePlayers().Any(p => p.Id == deadId));

                // Cambio de jugador durante una batalla
                BattleSession.TryStart(bId);
                log.Check("The active player cannot be changed while a battle exists (rule used by Stats and the selector)",
                    !ActivePlayerSession.CanChangeActivePlayer() && !ActivePlayerSession.SetActivePlayer(aId) && ActivePlayerSession.ActivePlayerId == bId);
                BattleSession.End(bId);
                log.Check("The active player can be changed again after the battle", ActivePlayerSession.CanChangeActivePlayer() && ActivePlayerSession.SetActivePlayer(aId));
                Application.DoEvents();

                // 7) y 8) EXP despues de ganar una batalla y sincronizacion con el formulario abierto.
                // El enemigo Dummy (base 10 / 1 / 0, total 11, nivel 1) da 6 EXP; el jugador tiene 24, asi que sube justo a nivel 2
                int heroId = NewPlayer("XpHero", 100, 100, 50, 5, 1, 24);
                ActivePlayerSession.SetActivePlayer(heroId);
                Application.DoEvents();
                log.Check("The stats form shows the hero before the battle (level 1, 24 EXP)", TextOf("lbValName") == "XpHero" && TextOf("lbValLevel") == "1" && TextOf("lbValExp") == "24");
                Enemy baseEnemy = new Enemy { Name = "Dummy", Hp = 10, Atk = 1, Def = 0, ElementId = earthId };
                Combate fight = new Combate(heroId, CombatLogic.CreateScaledEnemy(baseEnemy, 1), new Random(1));
                BattleSession.TryStart(heroId);
                DataChange received = DataChange.None;
                Action<DataChange> recorder = change => received |= change;
                DataSync.Changed += recorder;
                TurnReport report = fight.PlayerAttack();
                DataSync.Changed -= recorder;
                Application.DoEvents();
                Player heroAfter = PlayerOf(heroId);
                log.Check("7) The victory gives EXP and the level up is reported (6 EXP, 1 level, now level 2)",
                    report.Success && report.Outcome == BattleOutcome.Victory && report.ExpReward == 6 && report.LevelsGained == 1 && report.NewLevel == 2);
                log.Check("7) The new level and the leftover EXP are saved in the database (level 2, 0 EXP)", heroAfter.Nivel == 2 && heroAfter.Exp == 0);
                log.Check("7) The battle log mentions the level up", report.Lines.Any(line => line.Contains("leveled up")));
                log.Check("8) The other forms are notified of the player change", (received & DataChange.Players) != DataChange.None);
                log.Check("8) The stats form shows the new level, EXP, EXP needed and progress without restarting",
                    TextOf("lbValLevel") == "2" && TextOf("lbValExp") == "0" && TextOf("lbValExpNeeded") == "85" && bar.Maximum == 85 && bar.Value == 0 && TextOf("lbValExpPercent") == "0%");
                Control levelUpLabel = statsForm.Controls.Find("lbLevelUp", true)[0];
                log.Check("8) The stats form shows the level up message", levelUpLabel.Visible && levelUpLabel.Text.Contains("level 2"));

                // El mismo evento no puede subir de nivel dos veces: una batalla terminada no acepta mas turnos
                TurnReport again = fight.PlayerAttack();
                heroAfter = PlayerOf(heroId);
                log.Check("The same victory cannot level up twice (a finished battle accepts no more turns)", !again.Success && heroAfter.Nivel == 2 && heroAfter.Exp == 0);

                // Una segunda victoria que no alcanza para subir de nivel solo suma EXP y quita el aviso
                Combate secondFight = new Combate(heroId, CombatLogic.CreateScaledEnemy(baseEnemy, 1), new Random(1));
                BattleSession.TryStart(heroId);
                TurnReport secondReport = secondFight.PlayerAttack();
                Application.DoEvents();
                heroAfter = PlayerOf(heroId);
                log.Check("A victory that is not enough for a level only adds EXP (level 2, 6 EXP)", secondReport.Success && secondReport.LevelsGained == 0 && heroAfter.Nivel == 2 && heroAfter.Exp == 6);
                log.Check("The stats form updates the progress (6 of 85, 7%) and hides the level up message",
                    TextOf("lbValExp") == "6" && bar.Value == 6 && TextOf("lbValExpPercent") == "7%" && !levelUpLabel.Visible);

                // 9) Persistencia: se cierran las conexiones y se vuelve a leer la base de datos como si el programa se reiniciara
                Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
                Player manyReloaded = PlayerOf(manyId);
                Player heroReloaded = PlayerOf(heroId);
                log.Check("9) The level and EXP are still there after closing and reopening the database",
                    manyReloaded.Nivel == 4 && manyReloaded.Exp == 7 && heroReloaded.Nivel == 2 && heroReloaded.Exp == 6);

                statsForm.Close();
                log.Check("No leaked subscriptions after the experience tests", DataSync.SubscriberCount == baseline);
            }
            catch (Exception ex)
            {
                log.Check("Unexpected exception in experience tests: " + ex.Message, false);
            }
            finally
            {
                foreach (int id in playerIds)
                {
                    BattleSession.End(id);
                }
                if (statsForm != null && !statsForm.IsDisposed)
                {
                    statsForm.Close();
                }
                RestoreDatabase(originalConnection, tempPath);
            }
        }

        // ---------------------------------------------------------------- 9) Mejora de estadisticas al subir de nivel
        private static void RunLevelUpStatTests(Form owner, TestLog log)
        {
            log.Section("Level-up stat gains (temporary database)");
            string originalConnection = AppDbContext.ConnectionString;
            string tempPath = string.Empty;
            int baseline = DataSync.SubscriberCount;
            List<int> playerIds = new List<int>();
            Stats? statsForm = null;
            try
            {
                tempPath = UseTempDatabase();
                int earthId;
                using (var context = new AppDbContext())
                {
                    context.Database.EnsureCreated();
                    var earth = new Element { Name = "Earth" };
                    context.Elements.Add(earth);
                    context.SaveChanges();
                    earthId = earth.Id;
                }
                // Crea un jugador de prueba y devuelve su Id
                int NewPlayer(string name, int hp, int maxHp, int atk, int def, int level, int exp, bool alive = true)
                {
                    using (var context = new AppDbContext())
                    {
                        var player = new Player { Name = name, Hp = hp, MaxHp = maxHp, Atk = atk, Def = def, Nivel = level, Exp = exp, Gold = 100, Alive = alive };
                        context.Players.Add(player);
                        context.SaveChanges();
                        playerIds.Add(player.Id);
                        return player.Id;
                    }
                }
                Player PlayerOf(int id)
                {
                    return new DataPlayer().GetPlayerById(id)!;
                }
                // Guarda un turno que solo entrega experiencia (el mismo camino y la misma transaccion que usa el combate)
                BattleActionResult lastResult = BattleActionResult.Success;
                TurnCommit GiveExp(int id, int exp)
                {
                    TurnCommit turn = new TurnCommit { PlayerId = id, ExpReward = exp };
                    lastResult = new DataBattle().CommitTurn(turn, out _);
                    return turn;
                }
                // Indica si cada mejora esta entre 0 y 5 por cada nivel subido
                bool InRange(StatGains gains, int levels)
                {
                    int max = ExperienceLogic.MaxStatGainPerLevel * levels;
                    return gains.Hp >= 0 && gains.Hp <= max && gains.Atk >= 0 && gains.Atk <= max && gains.Def >= 0 && gains.Def <= max;
                }

                // Calculo puro del azar
                log.Check("The gains are 0 to 5 per stat per level", ExperienceLogic.MinStatGainPerLevel == 0 && ExperienceLogic.MaxStatGainPerLevel == 5);
                log.Check("No levels gained means no stat gains", ExperienceLogic.RollStatGains(0, new Random(1)).Total == 0 && ExperienceLogic.RollStatGains(-2, new Random(1)).Total == 0);
                bool oneLevelInRange = true;
                bool threeLevelsInRange = true;
                HashSet<int> hpSeen = new HashSet<int>();
                HashSet<int> atkSeen = new HashSet<int>();
                HashSet<int> defSeen = new HashSet<int>();
                for (int seed = 0; seed < 2000; seed++)
                {
                    StatGains one = ExperienceLogic.RollStatGains(1, new Random(seed));
                    oneLevelInRange &= InRange(one, 1);
                    hpSeen.Add(one.Hp);
                    atkSeen.Add(one.Atk);
                    defSeen.Add(one.Def);
                    threeLevelsInRange &= InRange(ExperienceLogic.RollStatGains(3, new Random(seed)), 3);
                }
                log.Check("One level: every gain stays between 0 and 5 (2000 random rolls)", oneLevelInRange);
                log.Check("Three levels: every gain stays between 0 and 15 (2000 random rolls)", threeLevelsInRange);
                log.Check("Every value from 0 to 5 can come up for HP, ATK and DEF (the range is really random)",
                    hpSeen.SetEquals(new[] { 0, 1, 2, 3, 4, 5 }) && atkSeen.SetEquals(new[] { 0, 1, 2, 3, 4, 5 }) && defSeen.SetEquals(new[] { 0, 1, 2, 3, 4, 5 }));

                // Subir un nivel: las mejoras se guardan en la base de datos junto con el nivel
                int aId = NewPlayer("GainA", 40, 50, 5, 2, 1, 0);
                TurnCommit turnA = GiveExp(aId, 30);
                Player a = PlayerOf(aId);
                log.Check("One level up gives 0 to 5 more of each stat", lastResult == BattleActionResult.Success && a.Nivel == 2 && turnA.LevelsGained == 1 && InRange(turnA.Gains, 1));
                log.Check("The gains reported by the turn are exactly what was saved (max HP, ATK and DEF)",
                    a.MaxHp == 50 + turnA.Gains.Hp && a.Atk == 5 + turnA.Gains.Atk && a.Def == 2 + turnA.Gains.Def);
                log.Check("Leveling up does not heal: the current HP rises by the same amount as the max HP and never passes it",
                    a.Hp == 40 + turnA.Gains.Hp && a.Hp <= a.MaxHp && a.MaxHp - a.Hp == 10);

                // Varios niveles de una vez: una tirada por nivel
                int bId = NewPlayer("GainB", 10, 10, 1, 1, 1, 0);
                TurnCommit turnB = GiveExp(bId, 30 + 85 + 156 + 7);
                Player b = PlayerOf(bId);
                log.Check("Three levels at once give up to 15 more of each stat",
                    b.Nivel == 4 && turnB.LevelsGained == 3 && InRange(turnB.Gains, 3) && b.MaxHp == 10 + turnB.Gains.Hp && b.Atk == 1 + turnB.Gains.Atk && b.Def == 1 + turnB.Gains.Def);

                // Sin subir de nivel no cambia ninguna estadistica
                int cId = NewPlayer("GainC", 40, 50, 5, 2, 1, 0);
                TurnCommit turnC = GiveExp(cId, 29);
                Player c = PlayerOf(cId);
                log.Check("No level up means no stat changes", c.Nivel == 1 && c.MaxHp == 50 && c.Hp == 40 && c.Atk == 5 && c.Def == 2 && turnC.Gains.Total == 0);

                // Un turno fallido, un jugador muerto o uno derrotado en el mismo turno no mejoran nada
                int failId = NewPlayer("GainFail", 40, 50, 5, 2, 1, 0);
                TurnCommit failTurn = new TurnCommit { PlayerId = failId, InventoryId = 999999, ExpReward = 500 };
                BattleActionResult failResult = new DataBattle().CommitTurn(failTurn, out _);
                Player fail = PlayerOf(failId);
                log.Check("A failed turn gives no stat gains", failResult == BattleActionResult.ItemUnavailable && fail.Nivel == 1 && fail.MaxHp == 50 && fail.Atk == 5 && fail.Def == 2 && failTurn.Gains.Total == 0);
                int deadId = NewPlayer("GainDead", 0, 50, 5, 2, 1, 0, false);
                TurnCommit deadTurn = GiveExp(deadId, 500);
                Player dead = PlayerOf(deadId);
                log.Check("A dead player gets no level and no stat gains", lastResult == BattleActionResult.PlayerDead && dead.Nivel == 1 && dead.MaxHp == 50 && dead.Atk == 5 && deadTurn.Gains.Total == 0);
                int fallenId = NewPlayer("GainFallen", 5, 50, 5, 2, 1, 0);
                TurnCommit fallenTurn = new TurnCommit { PlayerId = fallenId, DamageToPlayer = 99, ExpReward = 500 };
                new DataBattle().CommitTurn(fallenTurn, out _);
                Player fallen = PlayerOf(fallenId);
                log.Check("A player defeated in the same turn gets no level and no stat gains", !fallen.Alive && fallen.Nivel == 1 && fallen.MaxHp == 50 && fallen.Atk == 5 && fallenTurn.Gains.Total == 0);

                // Combate real con el formulario Stats abierto
                int heroId = NewPlayer("GainHero", 100, 100, 50, 5, 1, 24);
                ActivePlayerSession.SetActivePlayer(heroId);
                statsForm = new Stats();
                statsForm.MdiParent = owner;
                statsForm.Show();
                string TextOf(string controlName)
                {
                    return statsForm!.Controls.Find(controlName, true)[0].Text;
                }
                Enemy baseEnemy = new Enemy { Name = "Dummy", Hp = 10, Atk = 1, Def = 0, ElementId = earthId };
                Combate fight = new Combate(heroId, CombatLogic.CreateScaledEnemy(baseEnemy, 1), new Random(1));
                BattleSession.TryStart(heroId);
                TurnReport report = fight.PlayerAttack();
                Application.DoEvents();
                Player hero = PlayerOf(heroId);
                log.Check("A victory that levels up reports the stat gains and saves them (HP, ATK, DEF)",
                    report.Success && report.LevelsGained == 1 && InRange(report.Gains, 1) && hero.MaxHp == 100 + report.Gains.Hp && hero.Atk == 50 + report.Gains.Atk && hero.Def == 5 + report.Gains.Def);
                log.Check("The battle log mentions the stat increase", report.Lines.Any(line => line.Contains("Stats increased")));
                log.Check("The stats form shows the new max HP, ATK and DEF without restarting",
                    TextOf("lbValHp") == $"{hero.Hp} / {hero.MaxHp}" && TextOf("lbValAtk") == hero.Atk.ToString() && TextOf("lbValDef") == hero.Def.ToString());
                Control levelUpLabel = statsForm.Controls.Find("lbLevelUp", true)[0];
                log.Check("The stats form level up message lists the gains", levelUpLabel.Visible && levelUpLabel.Text == $"Level up! Now level 2. {Combate.DescribeGains(report.Gains)}");

                // Persistencia
                Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
                Player bReloaded = PlayerOf(bId);
                Player heroReloaded = PlayerOf(heroId);
                log.Check("The new stats are still there after closing and reopening the database",
                    bReloaded.MaxHp == b.MaxHp && bReloaded.Atk == b.Atk && bReloaded.Def == b.Def && heroReloaded.MaxHp == hero.MaxHp && heroReloaded.Atk == hero.Atk && heroReloaded.Def == hero.Def);

                statsForm.Close();
                log.Check("No leaked subscriptions after the stat gain tests", DataSync.SubscriberCount == baseline);
            }
            catch (Exception ex)
            {
                log.Check("Unexpected exception in stat gain tests: " + ex.Message, false);
            }
            finally
            {
                foreach (int id in playerIds)
                {
                    BattleSession.End(id);
                }
                if (statsForm != null && !statsForm.IsDisposed)
                {
                    statsForm.Close();
                }
                RestoreDatabase(originalConnection, tempPath);
            }
        }

        // ---------------------------------------------------------------- 10) Muerte permanente, seleccion de jugadores y restricciones
        private static void RunPermanentDeathTests(Form owner, TestLog log)
        {
            log.Section("Permanent death, player selection and restrictions (temporary database)");
            string originalConnection = AppDbContext.ConnectionString;
            string tempPath = string.Empty;
            int baseline = DataSync.SubscriberCount;
            List<int> playerIds = new List<int>();
            Stats? statsForm = null;
            Inventory? inventoryForm = null;
            Shop? shopForm = null;
            Battle? battleForm = null;
            try
            {
                tempPath = UseTempDatabase();
                int earthId, potionId;
                using (var context = new AppDbContext())
                {
                    context.Database.EnsureCreated();
                    var earth = new Element { Name = "Earth" };
                    context.Elements.Add(earth);
                    context.SaveChanges();
                    // Un enemigo muy fuerte (ataque 50, vida 1000): cualquier jugador debil muere de un golpe
                    context.Enemies.Add(new Enemy { Name = "Brute", Hp = 1000, Atk = 50, Def = 0, ElementId = earth.Id });
                    var potion = new Item { Name = "Potion", Type = earth.Id, Value = 5 };
                    context.Items.Add(potion);
                    context.SaveChanges();
                    earthId = earth.Id;
                    potionId = potion.Id;
                }
                // Crea un jugador de prueba (con 100 de oro) y devuelve su Id
                int NewPlayer(string name, int hp, int maxHp, int atk, int def, int level, int exp, bool alive = true)
                {
                    using (var context = new AppDbContext())
                    {
                        var player = new Player { Name = name, Hp = hp, MaxHp = maxHp, Atk = atk, Def = def, Nivel = level, Exp = exp, Gold = 100, Alive = alive };
                        context.Players.Add(player);
                        context.SaveChanges();
                        playerIds.Add(player.Id);
                        return player.Id;
                    }
                }
                // Agrega 2 pociones al inventario del jugador
                void AddPotions(int playerId)
                {
                    using (var context = new AppDbContext())
                    {
                        context.Inventarios.Add(new Inventario { CharacterId = playerId, ItemId = potionId, Quantity = 2 });
                        context.SaveChanges();
                    }
                }
                Player PlayerOf(int id)
                {
                    return new DataPlayer().GetPlayerById(id)!;
                }
                bool HasItems(int playerId)
                {
                    return new DataInventory().GetInventoryByCharacter(playerId).Any();
                }
                Combate NewFight(int playerId)
                {
                    Enemy brute = new Enemy { Name = "Brute", Hp = 1000, Atk = 50, Def = 0, ElementId = earthId };
                    return new Combate(playerId, CombatLogic.CreateScaledEnemy(brute, 1), new Random(1));
                }

                // 1) El jugador pierde toda su vida durante un combate, con Stats, Inventario y Tienda abiertos
                int victimId = NewPlayer("Victim", 5, 20, 5, 0, 3, 40);
                AddPotions(victimId);
                int survivorId = NewPlayer("Survivor", 30, 30, 5, 2, 1, 0);
                ActivePlayerSession.SetActivePlayer(victimId);
                statsForm = new Stats();
                statsForm.MdiParent = owner;
                statsForm.Show();
                inventoryForm = new Inventory();
                inventoryForm.MdiParent = owner;
                inventoryForm.Show();
                shopForm = new Shop();
                shopForm.MdiParent = owner;
                shopForm.Show();
                Application.DoEvents();
                log.Check("Stats, Inventory and Shop are open for the active player", !statsForm.IsDisposed && !inventoryForm.IsDisposed && !shopForm.IsDisposed);

                Combate fight = NewFight(victimId);
                BattleSession.TryStart(victimId);
                DataChange received = DataChange.None;
                Action<DataChange> recorder = change => received |= change;
                DataSync.Changed += recorder;
                TurnReport report = fight.PlayerAttack();
                DataSync.Changed -= recorder;
                Application.DoEvents();
                Player dead = PlayerOf(victimId);
                log.Check("1) The player loses all their HP in combat: the report is a defeat and says the player died",
                    report.Success && report.Outcome == BattleOutcome.Defeat && report.PlayerDied && report.Lines.Any(line => line.Contains("has died")));
                log.Check("2) Alive is false in the database and the HP is 0", !dead.Alive && dead.Hp == 0);
                log.Check("The combat ends immediately and the player is free of BattleSession",
                    fight.IsFinished && fight.Outcome == BattleOutcome.Defeat && !BattleSession.IsInBattle(victimId) && !fight.PlayerAttack().Success);
                log.Check("A defeat gives no rewards (gold, EXP and level unchanged)", report.GoldReward == 0 && report.ExpReward == 0 && dead.Gold == 100 && dead.Exp == 40 && dead.Nivel == 3);
                log.Check("The inventory is lost with the death", !HasItems(victimId));
                log.Check("4) The dead active player is deselected", ActivePlayerSession.ActivePlayerId == null && ActivePlayerSession.GetActivePlayer() == null);
                log.Check("No other player is selected automatically even though another one is alive",
                    ActivePlayerSession.ActivePlayerId == null && PlayerOf(survivorId).Alive);
                log.Check("All forms are notified (players, inventory and active player)",
                    (received & DataChange.Players) != DataChange.None && (received & DataChange.Inventory) != DataChange.None && (received & DataChange.ActivePlayer) != DataChange.None);
                log.Check("Stats, Inventory and Shop close by themselves when the active player dies", statsForm.IsDisposed && inventoryForm.IsDisposed && shopForm.IsDisposed);

                // 3) Seleccion de jugadores
                log.Check("3) A dead player cannot be selected and nothing becomes active", !ActivePlayerSession.SetActivePlayer(victimId) && ActivePlayerSession.ActivePlayerId == null);
                log.Check("The selection list only has alive players", ActivePlayerSession.GetSelectablePlayers().Select(p => p.Id).SequenceEqual(new[] { survivorId }));
                log.Check("Another alive player can be selected manually", ActivePlayerSession.SetActivePlayer(survivorId) && ActivePlayerSession.ActivePlayerId == survivorId);
                ActivePlayerSession.Clear();

                // 7) Comprar con un jugador muerto no lo revive ni le cobra
                log.Check("7) A dead player cannot buy health", new DataShop().BuyHealth(victimId, 1) == PurchaseResult.PlayerDead);
                log.Check("A dead player cannot buy items", new DataShop().BuyItem(victimId, potionId, 5) == PurchaseResult.PlayerDead);
                dead = PlayerOf(victimId);
                log.Check("Buying did not revive the player or charge gold (still dead, HP 0, 100 gold, no items)", !dead.Alive && dead.Hp == 0 && dead.Gold == 100 && !HasItems(victimId));
                TurnReport deadAttack = NewFight(victimId).PlayerAttack();
                log.Check("A dead player cannot fight", !deadAttack.Success && deadAttack.Message.Contains("dead"));

                // 5) Ningun formulario que necesite un jugador activo se abre sin jugador activo
                Func<Form>[] factories = { () => new Stats(), () => new Inventory(), () => new Shop() };
                string[] names = { "Stats", "Inventory", "Shop" };
                for (int i = 0; i < factories.Length; i++)
                {
                    Form attempt = factories[i]();
                    attempt.MdiParent = owner;
                    attempt.Show();
                    Application.DoEvents();
                    bool closed = attempt.IsDisposed;
                    if (!closed)
                    {
                        attempt.Close();
                    }
                    log.Check($"5) {names[i]} cannot stay open without an active player", closed);
                }
                Battle noPlayerBattle = new Battle();
                noPlayerBattle.SuppressDialogs = true;
                log.Check("5) Battle cannot start without an active player", !noPlayerBattle.Begin() && !BattleSession.IsAnyBattleActive);
                noPlayerBattle.Dispose();
                log.Check("The player-required message is clear", ActivePlayerSession.NoActivePlayerMessage.Contains("alive player first"));
                log.Check("No leaked subscriptions after the forms were refused", DataSync.SubscriberCount == baseline);

                // Muerte desde el formulario de batalla
                int formVictimId = NewPlayer("FormVictim", 5, 20, 5, 0, 1, 0);
                AddPotions(formVictimId);
                ActivePlayerSession.SetActivePlayer(formVictimId);
                statsForm = new Stats();
                statsForm.MdiParent = owner;
                statsForm.Show();
                battleForm = new Battle();
                battleForm.SuppressDialogs = true;
                log.Check("The battle form starts for the active player", battleForm.Begin() && BattleSession.IsInBattle(formVictimId));
                battleForm.MdiParent = owner;
                battleForm.Show();
                Button attackButton = (Button)battleForm.Controls.Find("btnAttack", true)[0];
                Button newBattleButton = (Button)battleForm.Controls.Find("btnNewBattle", true)[0];
                ListBox logBox = (ListBox)battleForm.Controls.Find("lstLog", true)[0];
                attackButton.PerformClick();
                Application.DoEvents();
                log.Check("The player dies from the battle form: alive is false in the database", !PlayerOf(formVictimId).Alive && PlayerOf(formVictimId).Hp == 0);
                log.Check("The battle form ends the combat: no actions, no new battle offered and the form can be closed",
                    !attackButton.Enabled && !newBattleButton.Enabled && !battleForm.IsBattleOngoing && !BattleSession.IsAnyBattleActive);
                log.Check("The battle log says the player died", logBox.Items.Cast<object>().Any(item => item.ToString()!.Contains("has died")));
                log.Check("The player is deselected and Stats closed", ActivePlayerSession.ActivePlayerId == null && statsForm.IsDisposed);
                battleForm.Close();
                log.Check("The battle form closes after the defeat", battleForm.IsDisposed);

                // Ya no queda ningun jugador vivo: se informa y no se puede seleccionar a nadie
                new DataBattle().CommitTurn(new TurnCommit { PlayerId = survivorId, DamageToPlayer = 999 }, out _);
                log.Check("With no alive players the selection list is empty and nobody can be selected",
                    ActivePlayerSession.GetSelectablePlayers().Count == 0 && !ActivePlayerSession.SetActivePlayer(survivorId) && !ActivePlayerSession.SetActivePlayer(victimId));
                log.Check("The no-players message is clear", ActivePlayerSession.NoAlivePlayersMessage.Contains("no alive players"));

                // 6) Reinicio del programa: se cierran las conexiones, se limpia la sesion y se vuelve a leer la base de datos
                Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
                ActivePlayerSession.Clear();
                log.Check("6) After a restart the dead players are still dead", !PlayerOf(victimId).Alive && !PlayerOf(formVictimId).Alive && !PlayerOf(survivorId).Alive);
                log.Check("6) After a restart nobody is selectable and there is no active player", new DataPlayer().GetAlivePlayers().Count == 0 && ActivePlayerSession.GetActivePlayer() == null);
                log.Check("The startup check finds nothing to fix when the data is consistent", new DataPlayer().NormalizeDeadPlayers() == 0 && !PlayerOf(victimId).Alive);

                // Datos de versiones anteriores: un jugador "vivo" con 0 de vida se corrige al arrancar
                int legacyId = NewPlayer("Legacy", 0, 20, 5, 2, 1, 0);
                AddPotions(legacyId);
                int healthyId = NewPlayer("Healthy", 10, 10, 5, 2, 1, 0);
                log.Check("The startup check fixes an alive player with 0 HP (dead, no inventory) and does not touch healthy players",
                    new DataPlayer().NormalizeDeadPlayers() == 1 && !PlayerOf(legacyId).Alive && !HasItems(legacyId) && PlayerOf(healthyId).Alive && PlayerOf(healthyId).Hp == 10);

                // Un jugador nuevo no puede crearse con 0 de vida
                bool rejected = false;
                try
                {
                    new PlayerValidations().ValidatePlayer(new Player { Name = "Zeroone", Hp = 0, Atk = 1, Def = 1, Alive = true }, new ErrorProvider(), new TextBox(), new Label());
                }
                catch (ArgumentException ex)
                {
                    rejected = ex.Message.Contains("at least 1 HP");
                }
                log.Check("A new player cannot be created with 0 HP", rejected);
                log.Check("No leaked subscriptions after the permanent death tests", DataSync.SubscriberCount == baseline);
            }
            catch (Exception ex)
            {
                log.Check("Unexpected exception in permanent death tests: " + ex.Message, false);
            }
            finally
            {
                foreach (int id in playerIds)
                {
                    BattleSession.End(id);
                }
                foreach (Form form in new Form?[] { statsForm, inventoryForm, shopForm, battleForm })
                {
                    if (form != null && !form.IsDisposed)
                    {
                        form.Close();
                    }
                }
                RestoreDatabase(originalConnection, tempPath);
            }
        }

        // ---------------------------------------------------------------- 11) La tienda no se reactiva sola despues de una batalla
        private static void RunShopAfterBattleTests(Form owner, TestLog log)
        {
            log.Section("Shop closed by battles (temporary database)");
            string originalConnection = AppDbContext.ConnectionString;
            string tempPath = string.Empty;
            int baseline = DataSync.SubscriberCount;
            int heroId = 0;
            Battle? battleForm = null;
            Shop? shopForm = null;
            PlayerCRUD? playersForm = null;
            try
            {
                tempPath = UseTempDatabase();
                using (var context = new AppDbContext())
                {
                    context.Database.EnsureCreated();
                    var earth = new Element { Name = "Earth" };
                    context.Elements.Add(earth);
                    context.SaveChanges();
                    context.Enemies.Add(new Enemy { Name = "Dummy", Hp = 10, Atk = 1, Def = 0, ElementId = earth.Id });
                    context.Items.Add(new Item { Name = "Orb", Type = earth.Id, Value = 10 });
                    var hero = new Player { Name = "ShopHero", Hp = 100, MaxHp = 100, Atk = 5000, Def = 5, Nivel = 1, Exp = 0, Gold = 100, Alive = true };
                    context.Players.Add(hero);
                    context.SaveChanges();
                    heroId = hero.Id;
                }
                ActivePlayerSession.SetActivePlayer(heroId);
                // Abre una tienda nueva y devuelve el boton de comprar objetos
                Button OpenShop()
                {
                    shopForm = new Shop();
                    shopForm.MdiParent = owner;
                    shopForm.Show();
                    Application.DoEvents();
                    return (Button)shopForm.Controls.Find("btnBuyItem", true)[0];
                }

                battleForm = new Battle();
                battleForm.SuppressDialogs = true;
                log.Check("The battle starts", battleForm.Begin());
                battleForm.MdiParent = owner;
                battleForm.Show();
                Button attackButton = (Button)battleForm.Controls.Find("btnAttack", true)[0];
                Button newBattleButton = (Button)battleForm.Controls.Find("btnNewBattle", true)[0];
                attackButton.PerformClick();
                Application.DoEvents();
                log.Check("The first battle is won and the player is free", !BattleSession.IsAnyBattleActive && newBattleButton.Enabled);

                // La tienda se abre despues de la victoria y despues se empieza otra batalla desde el formulario de batalla
                Button buyButton = OpenShop();
                playersForm = new PlayerCRUD();
                playersForm.MdiParent = owner;
                playersForm.Show();
                log.Check("The shop and the players form can be opened between battles", !shopForm!.IsDisposed && buyButton.Enabled && !playersForm.IsDisposed);
                newBattleButton.PerformClick();
                Application.DoEvents();
                log.Check("Starting a new battle closes the open shop and the players form",
                    battleForm.IsBattleOngoing && shopForm.IsDisposed && playersForm.IsDisposed && !Application.OpenForms.OfType<Shop>().Any());
                attackButton.PerformClick();
                Application.DoEvents();
                log.Check("After winning that battle the shop is NOT back: it has to be opened again",
                    !BattleSession.IsAnyBattleActive && !Application.OpenForms.OfType<Shop>().Any() && !Application.OpenForms.OfType<PlayerCRUD>().Any());
                buyButton = OpenShop();
                log.Check("A newly opened shop works after the battle", !shopForm!.IsDisposed && buyButton.Enabled);

                // Defensa adicional: una tienda abierta se cierra sola si hay una batalla en curso
                BattleSession.TryStart(heroId);
                DataSync.Notify(DataChange.Players);
                Application.DoEvents();
                log.Check("An open shop closes by itself if a battle exists when the data changes", shopForm.IsDisposed);
                BattleSession.End(heroId);
                Application.DoEvents();
                log.Check("It does not come back when the battle ends", !Application.OpenForms.OfType<Shop>().Any());

                battleForm.Close();
                log.Check("No leaked subscriptions after the shop and battle tests", DataSync.SubscriberCount == baseline);
            }
            catch (Exception ex)
            {
                log.Check("Unexpected exception in shop and battle tests: " + ex.Message, false);
            }
            finally
            {
                BattleSession.End(heroId);
                foreach (Form form in new Form?[] { battleForm, shopForm, playersForm })
                {
                    if (form != null && !form.IsDisposed)
                    {
                        form.Close();
                    }
                }
                RestoreDatabase(originalConnection, tempPath);
            }
        }

        // ---------------------------------------------------------------- 12) Eliminar elementos reasignando enemigos y objetos
        private static void RunElementDeleteTests(Form owner, TestLog log)
        {
            log.Section("Deleting elements and reassigning enemies and items (temporary database)");
            string originalConnection = AppDbContext.ConnectionString;
            string tempPath = string.Empty;
            int baseline = DataSync.SubscriberCount;
            ElementCRUD? elementForm = null;
            try
            {
                tempPath = UseTempDatabase();
                int fireId, waterId, grassId, earthId;
                using (var context = new AppDbContext())
                {
                    context.Database.EnsureCreated();
                    var fire = new Element { Name = "Fire" };
                    var water = new Element { Name = "Water" };
                    var grass = new Element { Name = "Grass" };
                    var earth = new Element { Name = "Earth" };
                    context.Elements.AddRange(fire, water, grass, earth);
                    context.SaveChanges();
                    // Vinculos entre elementos (un vinculo al propio elemento significa "sin vinculo")
                    fire.AdvantageId = grass.Id; fire.ResistanceId = fire.Id; fire.NullId = fire.Id;
                    water.AdvantageId = fire.Id; water.ResistanceId = earth.Id; water.NullId = water.Id;
                    grass.AdvantageId = grass.Id; grass.ResistanceId = water.Id; grass.NullId = grass.Id;
                    earth.AdvantageId = water.Id; earth.ResistanceId = earth.Id; earth.NullId = earth.Id;
                    context.SaveChanges();
                    fireId = fire.Id; waterId = water.Id; grassId = grass.Id; earthId = earth.Id;

                    // 3 enemigos de fuego, 2 de agua, 1 de hierba y 1 de tierra; 2 objetos de fuego, 1 de agua y 1 de hierba; un movimiento de fuego y otro de agua
                    foreach (string name in new[] { "F1", "F2", "F3" })
                    {
                        context.Enemies.Add(new Enemy { Name = name, Hp = 10, Atk = 1, Def = 1, ElementId = fireId });
                    }
                    foreach (string name in new[] { "W1", "W2" })
                    {
                        context.Enemies.Add(new Enemy { Name = name, Hp = 10, Atk = 1, Def = 1, ElementId = waterId });
                    }
                    context.Enemies.Add(new Enemy { Name = "G1", Hp = 10, Atk = 1, Def = 1, ElementId = grassId });
                    context.Enemies.Add(new Enemy { Name = "E1", Hp = 10, Atk = 1, Def = 1, ElementId = earthId });
                    context.Items.Add(new Item { Name = "I1", Type = fireId, Value = 1 });
                    context.Items.Add(new Item { Name = "I2", Type = fireId, Value = 1 });
                    context.Items.Add(new Item { Name = "I3", Type = waterId, Value = 1 });
                    context.Items.Add(new Item { Name = "I4", Type = grassId, Value = 1 });
                    context.Moves.Add(new Moves { Name = "Burn", Power = 1, ElementId = fireId });
                    context.Moves.Add(new Moves { Name = "Splash", Power = 1, ElementId = waterId });
                    context.SaveChanges();
                }
                DataElement dataElement = new DataElement();
                int EnemiesOf(int elementId)
                {
                    return new DataEnemy().GetAllEnemies().Count(enemy => enemy.ElementId == elementId);
                }
                int ItemsOf(int elementId)
                {
                    return new dataItem().GetItems().Count(item => item.Type == elementId);
                }
                Element LoadElement(int elementId)
                {
                    return dataElement.GetAllElements().First(el => el.Id == elementId);
                }
                // Cuenta las referencias a elementos que ya no existen (enemigos, objetos, movimientos y vinculos entre elementos)
                int InvalidReferences()
                {
                    using (var context = new AppDbContext())
                    {
                        List<int> ids = context.Elements.Select(el => el.Id).ToList();
                        int bad = context.Enemies.ToList().Count(enemy => !ids.Contains(enemy.ElementId));
                        bad += context.Items.ToList().Count(item => !ids.Contains(item.Type));
                        bad += context.Moves.ToList().Count(move => !ids.Contains(move.ElementId));
                        foreach (Element el in context.Elements.ToList())
                        {
                            foreach (int link in new[] { el.AdvantageId, el.ResistanceId, el.NullId })
                            {
                                if (!ids.Contains(link))
                                {
                                    bad++;
                                }
                            }
                        }
                        return bad;
                    }
                }
                log.Check("The starting data has no invalid references", InvalidReferences() == 0 && EnemiesOf(fireId) == 3 && ItemsOf(fireId) == 2);
                log.Check("The first available element excludes the one being deleted (Water -> Fire, Fire -> Water)",
                    dataElement.GetFirstOtherElement(waterId)?.Id == fireId && dataElement.GetFirstOtherElement(fireId)?.Id == waterId);

                DataChange received = DataChange.None;
                Action<DataChange> recorder = change => received |= change;
                DataSync.Changed += recorder;

                // 8) Eliminar un elemento asociado a varios enemigos y objetos: pasan al primer elemento disponible (Fire)
                ElementDeleteResult first = dataElement.DeleteElement(waterId);
                DataSync.Changed -= recorder;
                log.Check("8) Deleting Water succeeds and reassigns to the first available element (Fire)", first.Status == ElementDeleteStatus.Success && first.ReplacementName == "Fire");
                log.Check("8) The 2 enemies, 1 item and 1 move of Water were reassigned, not deleted",
                    first.EnemiesReassigned == 2 && first.ItemsReassigned == 1 && first.MovesReassigned == 1
                    && EnemiesOf(fireId) == 5 && ItemsOf(fireId) == 3 && new DataEnemy().GetAllEnemies().Count == 7 && new dataItem().GetItems().Count == 4);
                log.Check("Links that pointed to Water were cleared only in that field (Grass resists and Earth strong-against become self links)",
                    first.LinksCleared == 2 && LoadElement(grassId).ResistanceId == grassId && LoadElement(earthId).AdvantageId == earthId
                    && LoadElement(fireId).AdvantageId == grassId && LoadElement(earthId).ResistanceId == earthId);
                log.Check("12) No invalid references remain and Water is gone", InvalidReferences() == 0 && dataElement.GetAllElements().All(el => el.Id != waterId));
                log.Check("The other forms are notified (elements, enemies and items)",
                    (received & DataChange.Elements) != DataChange.None && (received & DataChange.Enemies) != DataChange.None && (received & DataChange.Items) != DataChange.None);

                // Eliminar el primer elemento: se reasigna al siguiente disponible (Grass)
                ElementDeleteResult second = dataElement.DeleteElement(fireId);
                log.Check("Deleting Fire reassigns to the next available element (Grass)", second.Status == ElementDeleteStatus.Success && second.ReplacementName == "Grass");
                log.Check("The 5 enemies, 3 items and 2 moves of Fire went to Grass without deleting anything",
                    second.EnemiesReassigned == 5 && second.ItemsReassigned == 3 && second.MovesReassigned == 2
                    && EnemiesOf(grassId) == 6 && EnemiesOf(earthId) == 1 && ItemsOf(grassId) == 4 && new DataEnemy().GetAllEnemies().Count == 7 && InvalidReferences() == 0);

                // 11) Error durante la reasignacion: un disparador de SQLite hace fallar el borrado del elemento DESPUES de preparar la reasignacion
                using (var context = new AppDbContext())
                {
                    context.Database.ExecuteSqlRaw("CREATE TRIGGER block_element_delete BEFORE DELETE ON Elements BEGIN SELECT RAISE(ABORT, 'forced failure'); END;");
                }
                received = DataChange.None;
                DataSync.Changed += recorder;
                ElementDeleteResult failed = dataElement.DeleteElement(grassId);
                DataSync.Changed -= recorder;
                log.Check("11) A database error is reported and the element is not deleted", failed.Status == ElementDeleteStatus.Error && dataElement.GetAllElements().Any(el => el.Id == grassId));
                log.Check("11) The transaction was rolled back: enemies and items still use Grass and nothing was lost",
                    EnemiesOf(grassId) == 6 && EnemiesOf(earthId) == 1 && ItemsOf(grassId) == 4 && ItemsOf(earthId) == 0 && new DataEnemy().GetAllEnemies().Count == 7 && InvalidReferences() == 0);
                log.Check("A failed deletion does not notify the other forms", (received & DataChange.Elements) == DataChange.None);
                using (var context = new AppDbContext())
                {
                    context.Database.ExecuteSqlRaw("DROP TRIGGER block_element_delete;");
                }

                // 9) Solo existe otro elemento disponible (Earth): todo pasa a el
                ElementDeleteResult third = dataElement.DeleteElement(grassId);
                log.Check("9) With only one other element available the deletion works and everything goes to it (Earth)",
                    third.Status == ElementDeleteStatus.Success && third.ReplacementName == "Earth" && third.EnemiesReassigned == 6 && third.ItemsReassigned == 4
                    && EnemiesOf(earthId) == 7 && ItemsOf(earthId) == 4 && dataElement.GetAllElements().Count == 1 && InvalidReferences() == 0);

                // 10) Intentar eliminar el ultimo elemento
                received = DataChange.None;
                DataSync.Changed += recorder;
                ElementDeleteResult last = dataElement.DeleteElement(earthId);
                DataSync.Changed -= recorder;
                log.Check("10) The last element cannot be deleted", last.Status == ElementDeleteStatus.NoReplacement && dataElement.GetAllElements().Count == 1);
                log.Check("10) The message explains why", last.GetMessage().Contains("only one"));
                log.Check("10) Enemies and items are untouched and nothing is notified", EnemiesOf(earthId) == 7 && ItemsOf(earthId) == 4 && (received & DataChange.Elements) == DataChange.None);
                bool blocked = false;
                try
                {
                    new ElementValidations().isElementDeletable(earthId, new ErrorProvider(), new ComboBox());
                }
                catch (InvalidOperationException)
                {
                    blocked = true;
                }
                log.Check("10) The validation used by the form also blocks it", blocked);
                log.Check("Deleting an element that no longer exists reports it", dataElement.DeleteElement(99999).Status == ElementDeleteStatus.NotFound);

                // El formulario ya no vuelve a crear elementos al abrirse con 1 solo elemento
                elementForm = new ElementCRUD();
                elementForm.MdiParent = owner;
                elementForm.Show();
                log.Check("The element form does not add default elements when one already exists", dataElement.GetAllElements().Count == 1);
                elementForm.Close();
                log.Check("12) At the end there are no invalid references", InvalidReferences() == 0);
                log.Check("No leaked subscriptions after the element tests", DataSync.SubscriberCount == baseline);
            }
            catch (Exception ex)
            {
                log.Check("Unexpected exception in element tests: " + ex.Message, false);
            }
            finally
            {
                if (elementForm != null && !elementForm.IsDisposed)
                {
                    elementForm.Close();
                }
                RestoreDatabase(originalConnection, tempPath);
            }
        }
    }
}
#endif
