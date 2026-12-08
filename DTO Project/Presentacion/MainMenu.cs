using DTO_Project.Presentacion;

namespace DTO_Project
{
    public partial class MainMenu : Form
    {
        // Configuracion inicial del formulario principal
        public MainMenu()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
        }
        // Evento para cerrar la aplicacion
        private void btnExit_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }



        private void MainMenu_Load(object sender, EventArgs e)
        {

        }
        // Evento para abrir el formulario de CRUD de jugadores
        private void btnPlayer_Click(object sender, EventArgs e)
        {
            var existingForm = Application.OpenForms.OfType<PlayerCRUD>().FirstOrDefault();
            existingForm?.Close();
            PlayerCRUD playerCRUD = new PlayerCRUD();
            playerCRUD.MdiParent = this;
            playerCRUD.Show();
        }
        // Evento para abrir el formulario de CRUD de enemigos
        private void btnEnemy_Click(object sender, EventArgs e)
        {
            var existingForm = Application.OpenForms.OfType<EnemyCRUD>().FirstOrDefault();
            existingForm?.Close();
            EnemyCRUD enemyCRUD = new EnemyCRUD();
            enemyCRUD.MdiParent = this;
            enemyCRUD.Show();
        }
        // Evento para abrir el formulario de CRUD de elementos
        private void btnElement_Click(object sender, EventArgs e)
        {
            var existingForm = Application.OpenForms.OfType<ElementCRUD>().FirstOrDefault();
            existingForm?.Close();
            ElementCRUD elementCRUD = new ElementCRUD();
            elementCRUD.MdiParent = this;
            elementCRUD.Show();
        }

        private void btnItems_Click(object sender, EventArgs e)
        {
            var existingForm = Application.OpenForms.OfType<ItemCRUD>().FirstOrDefault();
            existingForm?.Close();
            ItemCRUD itemCRUD = new ItemCRUD();
            itemCRUD.MdiParent = this;
            itemCRUD.Show();

        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            var existingForm = Application.OpenForms.OfType<Inventory>().FirstOrDefault();
            existingForm?.Close();
            Inventory inventory = new Inventory();
            inventory.MdiParent = this;
            inventory.Show();
        }
    }
}
