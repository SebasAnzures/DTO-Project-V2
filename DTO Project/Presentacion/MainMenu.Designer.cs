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
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            btnElement = new Button();
            btnEnemy = new Button();
            btnPlayer = new Button();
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
            // button2
            // 
            button2.Location = new Point(12, 816);
            button2.Name = "button2";
            button2.Size = new Size(300, 100);
            button2.TabIndex = 14;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(12, 710);
            button3.Name = "button3";
            button3.Size = new Size(300, 100);
            button3.TabIndex = 15;
            button3.Text = "button3";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(12, 604);
            button4.Name = "button4";
            button4.Size = new Size(300, 100);
            button4.TabIndex = 16;
            button4.Text = "button4";
            button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Location = new Point(12, 498);
            button5.Name = "button5";
            button5.Size = new Size(300, 100);
            button5.TabIndex = 17;
            button5.Text = "button5";
            button5.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            button6.Location = new Point(12, 392);
            button6.Name = "button6";
            button6.Size = new Size(300, 100);
            button6.TabIndex = 18;
            button6.Text = "button6";
            button6.UseVisualStyleBackColor = true;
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
            // MainMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1904, 1041);
            Controls.Add(btnPlayer);
            Controls.Add(btnEnemy);
            Controls.Add(btnElement);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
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
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button btnElement;
        private Button btnEnemy;
        private Button btnPlayer;
    }
}
