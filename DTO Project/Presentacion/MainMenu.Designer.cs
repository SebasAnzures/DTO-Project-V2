namespace DTO_Project
{
    partial class MainMenu
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnExit = new Button();
            btnStats = new Button();
            btnShop = new Button();
            btnBattle = new Button();
            btnInventory = new Button();
            btnItems = new Button();
            btnElement = new Button();
            btnEnemy = new Button();
            btnPlayer = new Button();
            lbActivePlayer = new Label();
            SuspendLayout();
            // 
            // btnExit
            // 
            btnExit.Location = new Point(12, 922);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(300, 100);
            btnExit.TabIndex = 4;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click_1;
            // 
            // btnStats
            // 
            btnStats.Location = new Point(12, 816);
            btnStats.Name = "btnStats";
            btnStats.Size = new Size(300, 100);
            btnStats.TabIndex = 14;
            btnStats.Text = "Stats";
            btnStats.UseVisualStyleBackColor = true;
            btnStats.Click += btnStats_Click;
            // 
            // btnShop
            // 
            btnShop.Location = new Point(12, 710);
            btnShop.Name = "btnShop";
            btnShop.Size = new Size(300, 100);
            btnShop.TabIndex = 15;
            btnShop.Text = "Shop";
            btnShop.UseVisualStyleBackColor = true;
            btnShop.Click += btnShop_Click;
            // 
            // btnBattle
            // 
            btnBattle.Location = new Point(12, 604);
            btnBattle.Name = "btnBattle";
            btnBattle.Size = new Size(300, 100);
            btnBattle.TabIndex = 16;
            btnBattle.Text = "Battle!";
            btnBattle.UseVisualStyleBackColor = true;
            btnBattle.Click += btnBattle_Click;
            // 
            // btnInventory
            // 
            btnInventory.Location = new Point(12, 498);
            btnInventory.Name = "btnInventory";
            btnInventory.Size = new Size(300, 100);
            btnInventory.TabIndex = 17;
            btnInventory.Text = "Inventory";
            btnInventory.UseVisualStyleBackColor = true;
            btnInventory.Click += btnInventory_Click;
            // 
            // btnItems
            // 
            btnItems.Location = new Point(12, 392);
            btnItems.Name = "btnItems";
            btnItems.Size = new Size(300, 100);
            btnItems.TabIndex = 18;
            btnItems.Text = "Items";
            btnItems.UseVisualStyleBackColor = true;
            btnItems.Click += btnItems_Click;
            // 
            // btnElement
            // 
            btnElement.Location = new Point(12, 286);
            btnElement.Name = "btnElement";
            btnElement.Size = new Size(300, 100);
            btnElement.TabIndex = 19;
            btnElement.Text = "Elements";
            btnElement.UseVisualStyleBackColor = true;
            btnElement.Click += btnElement_Click;
            // 
            // btnEnemy
            // 
            btnEnemy.Location = new Point(12, 180);
            btnEnemy.Name = "btnEnemy";
            btnEnemy.Size = new Size(300, 100);
            btnEnemy.TabIndex = 20;
            btnEnemy.Text = "Enemies";
            btnEnemy.UseVisualStyleBackColor = true;
            btnEnemy.Click += btnEnemy_Click;
            // 
            // btnPlayer
            // 
            btnPlayer.Location = new Point(12, 74);
            btnPlayer.Name = "btnPlayer";
            btnPlayer.Size = new Size(300, 100);
            btnPlayer.TabIndex = 21;
            btnPlayer.Text = "Players";
            btnPlayer.UseVisualStyleBackColor = true;
            btnPlayer.Click += btnPlayer_Click;
            // 
            // lbActivePlayer
            // 
            lbActivePlayer.BorderStyle = BorderStyle.FixedSingle;
            lbActivePlayer.Location = new Point(12, 12);
            lbActivePlayer.Name = "lbActivePlayer";
            lbActivePlayer.Size = new Size(300, 56);
            lbActivePlayer.TabIndex = 22;
            lbActivePlayer.Text = "Active player: none";
            lbActivePlayer.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // MainMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1904, 1041);
            Controls.Add(lbActivePlayer);
            Controls.Add(btnPlayer);
            Controls.Add(btnEnemy);
            Controls.Add(btnElement);
            Controls.Add(btnItems);
            Controls.Add(btnInventory);
            Controls.Add(btnBattle);
            Controls.Add(btnShop);
            Controls.Add(btnStats);
            Controls.Add(btnExit);
            IsMdiContainer = true;
            MaximumSize = new Size(1920, 1080);
            MinimumSize = new Size(1918, 1030);
            Name = "MainMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DTO (Dungeons & Towers Overlord)";
            WindowState = FormWindowState.Maximized;
            Load += MainMenu_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnExit;
        private Button btnStats;
        private Button btnShop;
        private Button btnBattle;
        private Button btnInventory;
        private Button btnItems;
        private Button btnElement;
        private Button btnEnemy;
        private Button btnPlayer;
        private Label lbActivePlayer;
    }
}
