namespace DTO_Project.Presentacion
{
    partial class Battle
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
            lbPlayer = new Label();
            pbPlayerHp = new ProgressBar();
            lbPlayerHp = new Label();
            lbPlayerStats = new Label();
            lbEnemy = new Label();
            lbEnemyInfo = new Label();
            pbEnemyHp = new ProgressBar();
            lbEnemyHp = new Label();
            lstLog = new ListBox();
            gbActions = new GroupBox();
            btnAttack = new Button();
            dgItems = new DataGridView();
            btnUseItem = new Button();
            btnNewBattle = new Button();
            gbActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgItems).BeginInit();
            SuspendLayout();
            // 
            // lbPlayer
            // 
            lbPlayer.AutoSize = true;
            lbPlayer.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lbPlayer.Location = new Point(12, 10);
            lbPlayer.Margin = new Padding(2, 0, 2, 0);
            lbPlayer.Name = "lbPlayer";
            lbPlayer.Size = new Size(58, 21);
            lbPlayer.TabIndex = 0;
            lbPlayer.Text = "Player";
            // 
            // pbPlayerHp
            // 
            pbPlayerHp.Location = new Point(12, 40);
            pbPlayerHp.Name = "pbPlayerHp";
            pbPlayerHp.Size = new Size(260, 20);
            pbPlayerHp.TabIndex = 1;
            // 
            // lbPlayerHp
            // 
            lbPlayerHp.AutoSize = true;
            lbPlayerHp.Location = new Point(280, 43);
            lbPlayerHp.Margin = new Padding(2, 0, 2, 0);
            lbPlayerHp.Name = "lbPlayerHp";
            lbPlayerHp.Size = new Size(23, 15);
            lbPlayerHp.TabIndex = 2;
            lbPlayerHp.Text = "HP";
            // 
            // lbPlayerStats
            // 
            lbPlayerStats.AutoSize = true;
            lbPlayerStats.Location = new Point(12, 66);
            lbPlayerStats.Margin = new Padding(2, 0, 2, 0);
            lbPlayerStats.Name = "lbPlayerStats";
            lbPlayerStats.Size = new Size(34, 15);
            lbPlayerStats.TabIndex = 3;
            lbPlayerStats.Text = "Stats";
            // 
            // lbEnemy
            // 
            lbEnemy.AutoSize = true;
            lbEnemy.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lbEnemy.Location = new Point(12, 100);
            lbEnemy.Margin = new Padding(2, 0, 2, 0);
            lbEnemy.Name = "lbEnemy";
            lbEnemy.Size = new Size(58, 21);
            lbEnemy.TabIndex = 4;
            lbEnemy.Text = "Enemy";
            // 
            // lbEnemyInfo
            // 
            lbEnemyInfo.AutoSize = true;
            lbEnemyInfo.Location = new Point(12, 126);
            lbEnemyInfo.Margin = new Padding(2, 0, 2, 0);
            lbEnemyInfo.Name = "lbEnemyInfo";
            lbEnemyInfo.Size = new Size(61, 15);
            lbEnemyInfo.TabIndex = 5;
            lbEnemyInfo.Text = "Enemy info";
            // 
            // pbEnemyHp
            // 
            pbEnemyHp.Location = new Point(12, 148);
            pbEnemyHp.Name = "pbEnemyHp";
            pbEnemyHp.Size = new Size(260, 20);
            pbEnemyHp.TabIndex = 6;
            // 
            // lbEnemyHp
            // 
            lbEnemyHp.AutoSize = true;
            lbEnemyHp.Location = new Point(280, 151);
            lbEnemyHp.Margin = new Padding(2, 0, 2, 0);
            lbEnemyHp.Name = "lbEnemyHp";
            lbEnemyHp.Size = new Size(23, 15);
            lbEnemyHp.TabIndex = 7;
            lbEnemyHp.Text = "HP";
            // 
            // lstLog
            // 
            lstLog.FormattingEnabled = true;
            lstLog.HorizontalScrollbar = true;
            lstLog.Location = new Point(12, 396);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(536, 139);
            lstLog.TabIndex = 9;
            // 
            // gbActions
            // 
            gbActions.Controls.Add(btnNewBattle);
            gbActions.Controls.Add(btnUseItem);
            gbActions.Controls.Add(dgItems);
            gbActions.Controls.Add(btnAttack);
            gbActions.Location = new Point(12, 182);
            gbActions.Margin = new Padding(2, 2, 2, 2);
            gbActions.Name = "gbActions";
            gbActions.Padding = new Padding(2, 2, 2, 2);
            gbActions.Size = new Size(536, 204);
            gbActions.TabIndex = 8;
            gbActions.TabStop = false;
            gbActions.Text = "Your turn";
            // 
            // btnAttack
            // 
            btnAttack.Location = new Point(8, 20);
            btnAttack.Margin = new Padding(2, 2, 2, 2);
            btnAttack.Name = "btnAttack";
            btnAttack.Size = new Size(220, 28);
            btnAttack.TabIndex = 0;
            btnAttack.Text = "Normal attack (random element)";
            btnAttack.UseVisualStyleBackColor = true;
            btnAttack.Click += btnAttack_Click;
            // 
            // btnNewBattle
            // 
            btnNewBattle.Enabled = false;
            btnNewBattle.Location = new Point(308, 20);
            btnNewBattle.Margin = new Padding(2, 2, 2, 2);
            btnNewBattle.Name = "btnNewBattle";
            btnNewBattle.Size = new Size(220, 28);
            btnNewBattle.TabIndex = 3;
            btnNewBattle.Text = "Start a new battle";
            btnNewBattle.UseVisualStyleBackColor = true;
            btnNewBattle.Click += btnNewBattle_Click;
            // 
            // dgItems
            // 
            dgItems.Location = new Point(8, 56);
            dgItems.Margin = new Padding(2, 2, 2, 2);
            dgItems.Name = "dgItems";
            dgItems.Size = new Size(520, 108);
            dgItems.TabIndex = 1;
            // 
            // btnUseItem
            // 
            btnUseItem.Location = new Point(8, 170);
            btnUseItem.Margin = new Padding(2, 2, 2, 2);
            btnUseItem.Name = "btnUseItem";
            btnUseItem.Size = new Size(220, 28);
            btnUseItem.TabIndex = 2;
            btnUseItem.Text = "Attack with selected item";
            btnUseItem.UseVisualStyleBackColor = true;
            btnUseItem.Click += btnUseItem_Click;
            // 
            // Battle
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(560, 548);
            Controls.Add(lstLog);
            Controls.Add(gbActions);
            Controls.Add(lbEnemyHp);
            Controls.Add(pbEnemyHp);
            Controls.Add(lbEnemyInfo);
            Controls.Add(lbEnemy);
            Controls.Add(lbPlayerStats);
            Controls.Add(lbPlayerHp);
            Controls.Add(pbPlayerHp);
            Controls.Add(lbPlayer);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(2, 2, 2, 2);
            Name = "Battle";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Battle";
            gbActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbPlayer;
        private ProgressBar pbPlayerHp;
        private Label lbPlayerHp;
        private Label lbPlayerStats;
        private Label lbEnemy;
        private Label lbEnemyInfo;
        private ProgressBar pbEnemyHp;
        private Label lbEnemyHp;
        private ListBox lstLog;
        private GroupBox gbActions;
        private Button btnAttack;
        private DataGridView dgItems;
        private Button btnUseItem;
        private Button btnNewBattle;
    }
}
