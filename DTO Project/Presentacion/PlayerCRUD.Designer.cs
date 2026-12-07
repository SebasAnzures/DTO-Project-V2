namespace DTO_Project.Presentacion
{
    partial class PlayerCRUD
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
            components = new System.ComponentModel.Container();
            dataGridView1 = new DataGridView();
            btnCreate = new Button();
            btnRead = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            errorProvider1 = new ErrorProvider(components);
            lbCName = new Label();
            txtCName = new TextBox();
            lbCStats = new Label();
            lbCAtk = new Label();
            numCAtk = new NumericUpDown();
            lbCDef = new Label();
            numCDef = new NumericUpDown();
            lbCHp = new Label();
            numCHp = new NumericUpDown();
            btnCPlayer = new Button();
            btnCClean = new Button();
            cbUPlayer = new ComboBox();
            lbUNewName = new Label();
            txtUName = new TextBox();
            dgUpdate = new DataGridView();
            btnUUpdate = new Button();
            btnDDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCAtk).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCDef).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCHp).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgUpdate).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(500, 441);
            dataGridView1.TabIndex = 0;
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(12, 466);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(120, 23);
            btnCreate.TabIndex = 1;
            btnCreate.Text = "Add";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // btnRead
            // 
            btnRead.Location = new Point(138, 466);
            btnRead.Name = "btnRead";
            btnRead.Size = new Size(120, 23);
            btnRead.TabIndex = 2;
            btnRead.Text = "Index";
            btnRead.UseVisualStyleBackColor = true;
            btnRead.Click += btnRead_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(392, 466);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 23);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(266, 466);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(120, 23);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // lbCName
            // 
            lbCName.AutoSize = true;
            lbCName.Location = new Point(12, 12);
            lbCName.Name = "lbCName";
            lbCName.Size = new Size(74, 15);
            lbCName.TabIndex = 5;
            lbCName.Text = "Player Name";
            // 
            // txtCName
            // 
            txtCName.Location = new Point(12, 30);
            txtCName.Name = "txtCName";
            txtCName.Size = new Size(246, 23);
            txtCName.TabIndex = 6;
            // 
            // lbCStats
            // 
            lbCStats.AutoSize = true;
            lbCStats.Location = new Point(12, 56);
            lbCStats.Name = "lbCStats";
            lbCStats.Size = new Size(59, 15);
            lbCStats.TabIndex = 7;
            lbCStats.Text = "Base Stats";
            // 
            // lbCAtk
            // 
            lbCAtk.AutoSize = true;
            lbCAtk.Location = new Point(12, 71);
            lbCAtk.Name = "lbCAtk";
            lbCAtk.Size = new Size(68, 15);
            lbCAtk.TabIndex = 8;
            lbCAtk.Text = "Base Attack";
            // 
            // numCAtk
            // 
            numCAtk.Location = new Point(12, 89);
            numCAtk.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numCAtk.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCAtk.Name = "numCAtk";
            numCAtk.Size = new Size(120, 23);
            numCAtk.TabIndex = 9;
            numCAtk.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lbCDef
            // 
            lbCDef.AutoSize = true;
            lbCDef.Location = new Point(138, 71);
            lbCDef.Name = "lbCDef";
            lbCDef.Size = new Size(76, 15);
            lbCDef.TabIndex = 10;
            lbCDef.Text = "Base Defense";
            // 
            // numCDef
            // 
            numCDef.Location = new Point(138, 89);
            numCDef.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numCDef.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCDef.Name = "numCDef";
            numCDef.Size = new Size(120, 23);
            numCDef.TabIndex = 11;
            numCDef.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lbCHp
            // 
            lbCHp.AutoSize = true;
            lbCHp.Location = new Point(266, 71);
            lbCHp.Name = "lbCHp";
            lbCHp.Size = new Size(105, 15);
            lbCHp.TabIndex = 12;
            lbCHp.Text = "Base Health Points";
            // 
            // numCHp
            // 
            numCHp.Location = new Point(264, 89);
            numCHp.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numCHp.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCHp.Name = "numCHp";
            numCHp.Size = new Size(120, 23);
            numCHp.TabIndex = 13;
            numCHp.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnCPlayer
            // 
            btnCPlayer.Location = new Point(12, 430);
            btnCPlayer.Name = "btnCPlayer";
            btnCPlayer.Size = new Size(120, 23);
            btnCPlayer.TabIndex = 14;
            btnCPlayer.Text = "Create New Player";
            btnCPlayer.UseVisualStyleBackColor = true;
            btnCPlayer.Click += btnCPlayer_Click;
            // 
            // btnCClean
            // 
            btnCClean.Location = new Point(138, 430);
            btnCClean.Name = "btnCClean";
            btnCClean.Size = new Size(120, 23);
            btnCClean.TabIndex = 15;
            btnCClean.Text = "Clean";
            btnCClean.UseVisualStyleBackColor = true;
            btnCClean.Click += btnCClean_Click;
            // 
            // cbUPlayer
            // 
            cbUPlayer.FormattingEnabled = true;
            cbUPlayer.Location = new Point(12, 30);
            cbUPlayer.Name = "cbUPlayer";
            cbUPlayer.Size = new Size(246, 23);
            cbUPlayer.TabIndex = 16;
            // 
            // lbUNewName
            // 
            lbUNewName.AutoSize = true;
            lbUNewName.Location = new Point(12, 56);
            lbUNewName.Name = "lbUNewName";
            lbUNewName.Size = new Size(66, 15);
            lbUNewName.TabIndex = 17;
            lbUNewName.Text = "New Name";
            // 
            // txtUName
            // 
            txtUName.Location = new Point(12, 71);
            txtUName.Name = "txtUName";
            txtUName.Size = new Size(246, 23);
            txtUName.TabIndex = 18;
            // 
            // dgUpdate
            // 
            dgUpdate.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgUpdate.Location = new Point(12, 100);
            dgUpdate.Name = "dgUpdate";
            dgUpdate.Size = new Size(500, 324);
            dgUpdate.TabIndex = 19;
            // 
            // btnUUpdate
            // 
            btnUUpdate.Location = new Point(264, 430);
            btnUUpdate.Name = "btnUUpdate";
            btnUUpdate.Size = new Size(120, 23);
            btnUUpdate.TabIndex = 20;
            btnUUpdate.Text = "Update Player";
            btnUUpdate.UseVisualStyleBackColor = true;
            btnUUpdate.Click += btnUUpdate_Click;
            // 
            // btnDDelete
            // 
            btnDDelete.Location = new Point(392, 430);
            btnDDelete.Name = "btnDDelete";
            btnDDelete.Size = new Size(120, 23);
            btnDDelete.TabIndex = 21;
            btnDDelete.Text = "Delete PLayer";
            btnDDelete.UseVisualStyleBackColor = true;
            btnDDelete.Click += btnDDelete_Click;
            // 
            // PlayerCRUD
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(524, 501);
            Controls.Add(btnDDelete);
            Controls.Add(btnUUpdate);
            Controls.Add(dgUpdate);
            Controls.Add(txtUName);
            Controls.Add(lbUNewName);
            Controls.Add(cbUPlayer);
            Controls.Add(btnCClean);
            Controls.Add(btnCPlayer);
            Controls.Add(numCHp);
            Controls.Add(lbCHp);
            Controls.Add(numCDef);
            Controls.Add(lbCDef);
            Controls.Add(numCAtk);
            Controls.Add(lbCAtk);
            Controls.Add(lbCStats);
            Controls.Add(txtCName);
            Controls.Add(lbCName);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnRead);
            Controls.Add(btnCreate);
            Controls.Add(dataGridView1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "PlayerCRUD";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Players";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCAtk).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCDef).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCHp).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgUpdate).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnCreate;
        private Button btnRead;
        private Button btnDelete;
        private Button btnUpdate;
        private ErrorProvider errorProvider1;
        private Label lbCAtk;
        private Label lbCStats;
        private TextBox txtCName;
        private Label lbCName;
        private NumericUpDown numCHp;
        private Label lbCHp;
        private NumericUpDown numCDef;
        private Label lbCDef;
        private NumericUpDown numCAtk;
        private Button btnCClean;
        private Button btnCPlayer;
        private Label lbUNewName;
        private ComboBox cbUPlayer;
        private Button btnUUpdate;
        private DataGridView dgUpdate;
        private TextBox txtUName;
        private Button btnDDelete;
    }
}