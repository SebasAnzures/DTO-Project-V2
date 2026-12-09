namespace DTO_Project.Presentacion
{
    partial class Inventory
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgInventory = new DataGridView();
            lbPlayer = new Label();
            ((System.ComponentModel.ISupportInitialize)dgInventory).BeginInit();
            SuspendLayout();
            // 
            // dgInventory
            // 
            dgInventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgInventory.Location = new Point(12, 45);
            dgInventory.Name = "dgInventory";
            dgInventory.Size = new Size(500, 444);
            dgInventory.TabIndex = 0;
            // 
            // lbPlayer
            // 
            lbPlayer.AutoSize = true;
            lbPlayer.Location = new Point(12, 15);
            lbPlayer.Name = "lbPlayer";
            lbPlayer.Size = new Size(0, 15);
            lbPlayer.TabIndex = 1;
            // 
            // Inventory
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(524, 501);
            Controls.Add(lbPlayer);
            Controls.Add(dgInventory);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Inventory";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Inventory";
            ((System.ComponentModel.ISupportInitialize)dgInventory).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgInventory;
        private Label lbPlayer;
    }
}