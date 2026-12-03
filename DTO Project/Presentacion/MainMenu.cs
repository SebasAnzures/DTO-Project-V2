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
    }
}
