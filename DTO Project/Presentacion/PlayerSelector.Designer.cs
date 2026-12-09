namespace DTO_Project.Presentacion
{
    partial class PlayerSelector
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
            lbSelect = new Label();
            cbPlayers = new ComboBox();
            btnSelect = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lbSelect
            // 
            lbSelect.AutoSize = true;
            lbSelect.Location = new Point(12, 15);
            lbSelect.Name = "lbSelect";
            lbSelect.Size = new Size(213, 15);
            lbSelect.TabIndex = 0;
            lbSelect.Text = "Select the active player (alive players only):";
            // 
            // cbPlayers
            // 
            cbPlayers.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPlayers.FormattingEnabled = true;
            cbPlayers.Location = new Point(12, 40);
            cbPlayers.Name = "cbPlayers";
            cbPlayers.Size = new Size(400, 23);
            cbPlayers.TabIndex = 1;
            // 
            // btnSelect
            // 
            btnSelect.Location = new Point(236, 80);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(85, 30);
            btnSelect.TabIndex = 2;
            btnSelect.Text = "Select";
            btnSelect.UseVisualStyleBackColor = true;
            btnSelect.Click += btnSelect_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(327, 80);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(85, 30);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // PlayerSelector
            // 
            AcceptButton = btnSelect;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(424, 123);
            Controls.Add(btnCancel);
            Controls.Add(btnSelect);
            Controls.Add(cbPlayers);
            Controls.Add(lbSelect);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PlayerSelector";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Select active player";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbSelect;
        private ComboBox cbPlayers;
        private Button btnSelect;
        private Button btnCancel;
    }
}
