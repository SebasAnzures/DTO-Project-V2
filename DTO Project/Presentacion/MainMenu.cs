using DTO_Project.Presentacion;

namespace DTO_Project
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
        }

        private void btnExit_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }



        private void MainMenu_Load(object sender, EventArgs e)
        {

        }

        private void btnPlayer_Click(object sender, EventArgs e)
        {
            PlayerCRUD playerCRUD = new PlayerCRUD();
            playerCRUD.MdiParent = this;
            playerCRUD.Show();
        }

        private void btnEnemy_Click(object sender, EventArgs e)
        {
            EnemyCRUD enemyCRUD = new EnemyCRUD();
            enemyCRUD.MdiParent = this;
            enemyCRUD.Show();
        }

        private void btnElement_Click(object sender, EventArgs e)
        {
            ElementCRUD elementCRUD = new ElementCRUD();
            elementCRUD.MdiParent = this;
            elementCRUD.Show();
        }
    }
}
