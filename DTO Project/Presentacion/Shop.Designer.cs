namespace DTO_Project.Presentacion
{
    partial class Shop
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
            gbItems = new GroupBox();
            btnBuyItem = new Button();
            dgOffers = new DataGridView();
            gbHealth = new GroupBox();
            btnBuyHealth = new Button();
            lbHealPrice = new Label();
            numHeal = new NumericUpDown();
            lbHealInfo = new Label();
            lbStatus = new Label();
            gbItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgOffers).BeginInit();
            gbHealth.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numHeal).BeginInit();
            SuspendLayout();
            // 
            // lbPlayer
            // 
            lbPlayer.AutoSize = true;
            lbPlayer.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lbPlayer.Location = new Point(8, 7);
            lbPlayer.Margin = new Padding(2, 0, 2, 0);
            lbPlayer.Name = "lbPlayer";
            lbPlayer.Size = new Size(58, 21);
            lbPlayer.TabIndex = 0;
            lbPlayer.Text = "Player";
            // 
            // gbItems
            // 
            gbItems.Controls.Add(btnBuyItem);
            gbItems.Controls.Add(dgOffers);
            gbItems.Location = new Point(8, 34);
            gbItems.Margin = new Padding(2, 2, 2, 2);
            gbItems.Name = "gbItems";
            gbItems.Padding = new Padding(2, 2, 2, 2);
            gbItems.Size = new Size(529, 162);
            gbItems.TabIndex = 1;
            gbItems.TabStop = false;
            gbItems.Text = "Today's items (select one to buy it)";
            // 
            // btnBuyItem
            // 
            btnBuyItem.Location = new Point(8, 126);
            btnBuyItem.Margin = new Padding(2, 2, 2, 2);
            btnBuyItem.Name = "btnBuyItem";
            btnBuyItem.Size = new Size(154, 26);
            btnBuyItem.TabIndex = 1;
            btnBuyItem.Text = "Buy selected item";
            btnBuyItem.UseVisualStyleBackColor = true;
            btnBuyItem.Click += btnBuyItem_Click;
            // 
            // dgOffers
            // 
            dgOffers.Location = new Point(8, 17);
            dgOffers.Margin = new Padding(2, 2, 2, 2);
            dgOffers.Name = "dgOffers";
            dgOffers.Size = new Size(512, 102);
            dgOffers.TabIndex = 0;
            // 
            // gbHealth
            // 
            gbHealth.Controls.Add(btnBuyHealth);
            gbHealth.Controls.Add(lbHealPrice);
            gbHealth.Controls.Add(numHeal);
            gbHealth.Controls.Add(lbHealInfo);
            gbHealth.Location = new Point(8, 202);
            gbHealth.Margin = new Padding(2, 2, 2, 2);
            gbHealth.Name = "gbHealth";
            gbHealth.Padding = new Padding(2, 2, 2, 2);
            gbHealth.Size = new Size(529, 90);
            gbHealth.TabIndex = 2;
            gbHealth.TabStop = false;
            gbHealth.Text = "Health";
            // 
            // btnBuyHealth
            // 
            btnBuyHealth.Location = new Point(8, 61);
            btnBuyHealth.Margin = new Padding(2, 2, 2, 2);
            btnBuyHealth.Name = "btnBuyHealth";
            btnBuyHealth.Size = new Size(154, 24);
            btnBuyHealth.TabIndex = 3;
            btnBuyHealth.Text = "Buy health";
            btnBuyHealth.UseVisualStyleBackColor = true;
            btnBuyHealth.Click += btnBuyHealth_Click;
            // 
            // lbHealPrice
            // 
            lbHealPrice.AutoSize = true;
            lbHealPrice.Location = new Point(105, 41);
            lbHealPrice.Margin = new Padding(2, 0, 2, 0);
            lbHealPrice.Name = "lbHealPrice";
            lbHealPrice.Size = new Size(33, 15);
            lbHealPrice.TabIndex = 2;
            lbHealPrice.Text = "Price";
            // 
            // numHeal
            // 
            numHeal.Location = new Point(8, 40);
            numHeal.Margin = new Padding(2, 2, 2, 2);
            numHeal.Name = "numHeal";
            numHeal.Size = new Size(84, 23);
            numHeal.TabIndex = 1;
            numHeal.ValueChanged += numHeal_ValueChanged;
            // 
            // lbHealInfo
            // 
            lbHealInfo.AutoSize = true;
            lbHealInfo.Location = new Point(8, 19);
            lbHealInfo.Margin = new Padding(2, 0, 2, 0);
            lbHealInfo.Name = "lbHealInfo";
            lbHealInfo.Size = new Size(134, 15);
            lbHealInfo.TabIndex = 0;
            lbHealInfo.Text = "Health points to recover";
            // 
            // lbStatus
            // 
            lbStatus.AutoSize = true;
            lbStatus.Location = new Point(8, 299);
            lbStatus.Margin = new Padding(2, 0, 2, 0);
            lbStatus.Name = "lbStatus";
            lbStatus.Size = new Size(0, 15);
            lbStatus.TabIndex = 3;
            // 
            // Shop
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(546, 324);
            Controls.Add(lbStatus);
            Controls.Add(gbHealth);
            Controls.Add(gbItems);
            Controls.Add(lbPlayer);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(2, 2, 2, 2);
            Name = "Shop";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Shop";
            gbItems.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgOffers).EndInit();
            gbHealth.ResumeLayout(false);
            gbHealth.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numHeal).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbPlayer;
        private GroupBox gbItems;
        private DataGridView dgOffers;
        private Button btnBuyItem;
        private GroupBox gbHealth;
        private Label lbHealInfo;
        private NumericUpDown numHeal;
        private Label lbHealPrice;
        private Button btnBuyHealth;
        private Label lbStatus;
    }
}
