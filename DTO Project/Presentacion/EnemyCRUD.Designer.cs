namespace DTO_Project.Presentacion
{
    partial class EnemyCRUD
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
            btnAdd = new Button();
            errorProvider1 = new ErrorProvider(components);
            btnDelete = new Button();
            btnRead = new Button();
            btnUpdate = new Button();
            dgEnemyIndex = new DataGridView();
            lbName = new Label();
            txtName = new TextBox();
            lbStats = new Label();
            lbHp = new Label();
            numHp = new NumericUpDown();
            lbAtk = new Label();
            numAtk = new NumericUpDown();
            lbDef = new Label();
            numDef = new NumericUpDown();
            lbElement = new Label();
            cbElement = new ComboBox();
            dgEnemyCUD = new DataGridView();
            btnAddEnemy = new Button();
            btnClean = new Button();
            lbUpdateEnemy = new Label();
            cbEnemy = new ComboBox();
            btnUpdateEnemy = new Button();
            btnDeleteEnemy = new Button();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgEnemyIndex).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numHp).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAtk).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDef).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgEnemyCUD).BeginInit();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 466);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 23);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(392, 466);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 23);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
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
            // btnUpdate
            // 
            btnUpdate.Location = new Point(264, 466);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(120, 23);
            btnUpdate.TabIndex = 3;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // dgEnemyIndex
            // 
            dgEnemyIndex.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgEnemyIndex.Location = new Point(12, 12);
            dgEnemyIndex.Name = "dgEnemyIndex";
            dgEnemyIndex.Size = new Size(500, 448);
            dgEnemyIndex.TabIndex = 4;
            // 
            // lbName
            // 
            lbName.AutoSize = true;
            lbName.Location = new Point(12, 12);
            lbName.Name = "lbName";
            lbName.Size = new Size(78, 15);
            lbName.TabIndex = 5;
            lbName.Text = "Enemy Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(12, 30);
            txtName.Name = "txtName";
            txtName.Size = new Size(246, 23);
            txtName.TabIndex = 6;
            // 
            // lbStats
            // 
            lbStats.AutoSize = true;
            lbStats.Location = new Point(12, 56);
            lbStats.Name = "lbStats";
            lbStats.Size = new Size(32, 15);
            lbStats.TabIndex = 7;
            lbStats.Text = "Stats";
            // 
            // lbHp
            // 
            lbHp.AutoSize = true;
            lbHp.Location = new Point(12, 71);
            lbHp.Name = "lbHp";
            lbHp.Size = new Size(23, 15);
            lbHp.TabIndex = 8;
            lbHp.Text = "Hp";
            // 
            // numHp
            // 
            numHp.Location = new Point(12, 89);
            numHp.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            numHp.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numHp.Name = "numHp";
            numHp.Size = new Size(120, 23);
            numHp.TabIndex = 9;
            numHp.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lbAtk
            // 
            lbAtk.AutoSize = true;
            lbAtk.Location = new Point(138, 71);
            lbAtk.Name = "lbAtk";
            lbAtk.Size = new Size(41, 15);
            lbAtk.TabIndex = 10;
            lbAtk.Text = "Attack";
            // 
            // numAtk
            // 
            numAtk.Location = new Point(138, 89);
            numAtk.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            numAtk.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numAtk.Name = "numAtk";
            numAtk.Size = new Size(120, 23);
            numAtk.TabIndex = 11;
            numAtk.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lbDef
            // 
            lbDef.AutoSize = true;
            lbDef.Location = new Point(264, 71);
            lbDef.Name = "lbDef";
            lbDef.Size = new Size(49, 15);
            lbDef.TabIndex = 12;
            lbDef.Text = "Defense";
            // 
            // numDef
            // 
            numDef.Location = new Point(264, 89);
            numDef.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            numDef.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numDef.Name = "numDef";
            numDef.Size = new Size(120, 23);
            numDef.TabIndex = 13;
            numDef.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lbElement
            // 
            lbElement.AutoSize = true;
            lbElement.Location = new Point(392, 71);
            lbElement.Name = "lbElement";
            lbElement.Size = new Size(50, 15);
            lbElement.TabIndex = 14;
            lbElement.Text = "Element";
            // 
            // cbElement
            // 
            cbElement.FormattingEnabled = true;
            cbElement.Location = new Point(392, 89);
            cbElement.Name = "cbElement";
            cbElement.Size = new Size(120, 23);
            cbElement.TabIndex = 15;
            // 
            // dgEnemyCUD
            // 
            dgEnemyCUD.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgEnemyCUD.Location = new Point(12, 118);
            dgEnemyCUD.Name = "dgEnemyCUD";
            dgEnemyCUD.Size = new Size(500, 313);
            dgEnemyCUD.TabIndex = 16;
            // 
            // btnAddEnemy
            // 
            btnAddEnemy.Location = new Point(12, 437);
            btnAddEnemy.Name = "btnAddEnemy";
            btnAddEnemy.Size = new Size(120, 23);
            btnAddEnemy.TabIndex = 17;
            btnAddEnemy.Text = "Add Enemy";
            btnAddEnemy.UseVisualStyleBackColor = true;
            btnAddEnemy.Click += btnAddEnemy_Click;
            // 
            // btnClean
            // 
            btnClean.Location = new Point(138, 437);
            btnClean.Name = "btnClean";
            btnClean.Size = new Size(120, 23);
            btnClean.TabIndex = 18;
            btnClean.Text = "Clean";
            btnClean.UseVisualStyleBackColor = true;
            btnClean.Click += btnClean_Click;
            // 
            // lbUpdateEnemy
            // 
            lbUpdateEnemy.AutoSize = true;
            lbUpdateEnemy.Location = new Point(264, 12);
            lbUpdateEnemy.Name = "lbUpdateEnemy";
            lbUpdateEnemy.Size = new Size(77, 15);
            lbUpdateEnemy.TabIndex = 19;
            lbUpdateEnemy.Text = "Select Enemy";
            // 
            // cbEnemy
            // 
            cbEnemy.FormattingEnabled = true;
            cbEnemy.Location = new Point(264, 30);
            cbEnemy.Name = "cbEnemy";
            cbEnemy.Size = new Size(248, 23);
            cbEnemy.TabIndex = 20;
            cbEnemy.SelectedIndexChanged += cbEnemy_SelectedIndexChanged;
            // 
            // btnUpdateEnemy
            // 
            btnUpdateEnemy.Location = new Point(264, 437);
            btnUpdateEnemy.Name = "btnUpdateEnemy";
            btnUpdateEnemy.Size = new Size(120, 23);
            btnUpdateEnemy.TabIndex = 21;
            btnUpdateEnemy.Text = "Update Enemy";
            btnUpdateEnemy.UseVisualStyleBackColor = true;
            btnUpdateEnemy.Click += btnUpdateEnemy_Click;
            // 
            // btnDeleteEnemy
            // 
            btnDeleteEnemy.Location = new Point(390, 437);
            btnDeleteEnemy.Name = "btnDeleteEnemy";
            btnDeleteEnemy.Size = new Size(120, 23);
            btnDeleteEnemy.TabIndex = 22;
            btnDeleteEnemy.Text = "Delete Enemy";
            btnDeleteEnemy.UseVisualStyleBackColor = true;
            btnDeleteEnemy.Click += btnDeleteEnemy_Click;
            // 
            // EnemyCRUD
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(524, 501);
            Controls.Add(btnDeleteEnemy);
            Controls.Add(btnUpdateEnemy);
            Controls.Add(cbEnemy);
            Controls.Add(lbUpdateEnemy);
            Controls.Add(btnClean);
            Controls.Add(btnAddEnemy);
            Controls.Add(dgEnemyCUD);
            Controls.Add(cbElement);
            Controls.Add(lbElement);
            Controls.Add(numDef);
            Controls.Add(lbDef);
            Controls.Add(numAtk);
            Controls.Add(lbAtk);
            Controls.Add(numHp);
            Controls.Add(lbHp);
            Controls.Add(lbStats);
            Controls.Add(txtName);
            Controls.Add(lbName);
            Controls.Add(dgEnemyIndex);
            Controls.Add(btnUpdate);
            Controls.Add(btnRead);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximumSize = new Size(540, 540);
            MinimumSize = new Size(500, 500);
            Name = "EnemyCRUD";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Enemies";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgEnemyIndex).EndInit();
            ((System.ComponentModel.ISupportInitialize)numHp).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAtk).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDef).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgEnemyCUD).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAdd;
        private Button button3;
        private ErrorProvider errorProvider1;
        private Button btnRead;
        private Button btnDelete;
        private DataGridView dgEnemyIndex;
        private Button btnUpdate;
        private NumericUpDown numDef;
        private Label lbDef;
        private NumericUpDown numAtk;
        private Label lbAtk;
        private NumericUpDown numHp;
        private Label lbHp;
        private Label lbStats;
        private TextBox txtName;
        private Label lbName;
        private ComboBox cbElement;
        private Label lbElement;
        private Button btnClean;
        private Button btnAddEnemy;
        private DataGridView dgEnemyCUD;
        private Button btnUpdateEnemy;
        private ComboBox cbEnemy;
        private Label lbUpdateEnemy;
        private Button btnDeleteEnemy;
    }
}