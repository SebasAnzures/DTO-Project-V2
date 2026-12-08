namespace DTO_Project.Presentacion
{
    partial class ElementCRUD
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
            btnCreate = new Button();
            dgElementIndex = new DataGridView();
            lbName = new Label();
            txtName = new TextBox();
            lbAffinities = new Label();
            cbAdvantage = new ComboBox();
            cbResistance = new ComboBox();
            lbResistance = new Label();
            cbNull = new ComboBox();
            lbNull = new Label();
            lbAdvantage = new Label();
            btnRead = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            dgCRUD = new DataGridView();
            btnAddElement = new Button();
            btnClean = new Button();
            cbName = new ComboBox();
            lbUpdateName = new Label();
            txtUpdateName = new TextBox();
            btnUpdateElement = new Button();
            btnDeleteElement = new Button();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)dgElementIndex).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgCRUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(12, 466);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(120, 23);
            btnCreate.TabIndex = 0;
            btnCreate.Text = "Add";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += button1_Click;
            // 
            // dgElementIndex
            // 
            dgElementIndex.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgElementIndex.Location = new Point(12, 12);
            dgElementIndex.Name = "dgElementIndex";
            dgElementIndex.Size = new Size(500, 448);
            dgElementIndex.TabIndex = 4;
            // 
            // lbName
            // 
            lbName.AutoSize = true;
            lbName.Location = new Point(12, 12);
            lbName.Name = "lbName";
            lbName.Size = new Size(85, 15);
            lbName.TabIndex = 8;
            lbName.Text = "Element Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(12, 30);
            txtName.Name = "txtName";
            txtName.Size = new Size(246, 23);
            txtName.TabIndex = 9;
            // 
            // lbAffinities
            // 
            lbAffinities.AutoSize = true;
            lbAffinities.Location = new Point(12, 56);
            lbAffinities.Name = "lbAffinities";
            lbAffinities.Size = new Size(100, 15);
            lbAffinities.TabIndex = 10;
            lbAffinities.Text = "Element Affinities";
            // 
            // cbAdvantage
            // 
            cbAdvantage.FormattingEnabled = true;
            cbAdvantage.Location = new Point(12, 89);
            cbAdvantage.Name = "cbAdvantage";
            cbAdvantage.Size = new Size(120, 23);
            cbAdvantage.TabIndex = 12;
            // 
            // cbResistance
            // 
            cbResistance.FormattingEnabled = true;
            cbResistance.Location = new Point(138, 89);
            cbResistance.Name = "cbResistance";
            cbResistance.Size = new Size(120, 23);
            cbResistance.TabIndex = 13;
            // 
            // lbResistance
            // 
            lbResistance.AutoSize = true;
            lbResistance.Location = new Point(138, 71);
            lbResistance.Name = "lbResistance";
            lbResistance.Size = new Size(42, 15);
            lbResistance.TabIndex = 14;
            lbResistance.Text = "Resists";
            // 
            // cbNull
            // 
            cbNull.FormattingEnabled = true;
            cbNull.Location = new Point(266, 89);
            cbNull.Name = "cbNull";
            cbNull.Size = new Size(120, 23);
            cbNull.TabIndex = 15;
            // 
            // lbNull
            // 
            lbNull.AutoSize = true;
            lbNull.Location = new Point(266, 71);
            lbNull.Name = "lbNull";
            lbNull.Size = new Size(50, 15);
            lbNull.TabIndex = 16;
            lbNull.Text = "Nullifies";
            // 
            // lbAdvantage
            // 
            lbAdvantage.AutoSize = true;
            lbAdvantage.Location = new Point(12, 71);
            lbAdvantage.Name = "lbAdvantage";
            lbAdvantage.Size = new Size(85, 15);
            lbAdvantage.TabIndex = 17;
            lbAdvantage.Text = "Strong Against";
            // 
            // btnRead
            // 
            btnRead.Location = new Point(138, 466);
            btnRead.Name = "btnRead";
            btnRead.Size = new Size(120, 23);
            btnRead.TabIndex = 18;
            btnRead.Text = "Index";
            btnRead.UseVisualStyleBackColor = true;
            btnRead.Click += btnRead_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(392, 466);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 23);
            btnDelete.TabIndex = 19;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(266, 466);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(120, 23);
            btnUpdate.TabIndex = 20;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // dgCRUD
            // 
            dgCRUD.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgCRUD.Location = new Point(12, 118);
            dgCRUD.Name = "dgCRUD";
            dgCRUD.Size = new Size(500, 313);
            dgCRUD.TabIndex = 21;
            // 
            // btnAddElement
            // 
            btnAddElement.Location = new Point(12, 437);
            btnAddElement.Name = "btnAddElement";
            btnAddElement.Size = new Size(120, 23);
            btnAddElement.TabIndex = 22;
            btnAddElement.Text = "Add Element";
            btnAddElement.UseVisualStyleBackColor = true;
            btnAddElement.Click += btnAddElement_Click;
            // 
            // btnClean
            // 
            btnClean.Location = new Point(138, 437);
            btnClean.Name = "btnClean";
            btnClean.Size = new Size(120, 23);
            btnClean.TabIndex = 23;
            btnClean.Text = "Clean";
            btnClean.UseVisualStyleBackColor = true;
            btnClean.Click += btnClean_Click;
            // 
            // cbName
            // 
            cbName.FormattingEnabled = true;
            cbName.Location = new Point(12, 30);
            cbName.Name = "cbName";
            cbName.Size = new Size(120, 23);
            cbName.TabIndex = 24;
            cbName.SelectedIndexChanged += cbName_SelectedIndexChanged_1;
            // 
            // lbUpdateName
            // 
            lbUpdateName.AutoSize = true;
            lbUpdateName.Location = new Point(138, 12);
            lbUpdateName.Name = "lbUpdateName";
            lbUpdateName.Size = new Size(66, 15);
            lbUpdateName.TabIndex = 25;
            lbUpdateName.Text = "New Name";
            // 
            // txtUpdateName
            // 
            txtUpdateName.Location = new Point(138, 30);
            txtUpdateName.Name = "txtUpdateName";
            txtUpdateName.Size = new Size(248, 23);
            txtUpdateName.TabIndex = 26;
            // 
            // btnUpdateElement
            // 
            btnUpdateElement.Location = new Point(266, 437);
            btnUpdateElement.Name = "btnUpdateElement";
            btnUpdateElement.Size = new Size(120, 23);
            btnUpdateElement.TabIndex = 27;
            btnUpdateElement.Text = "Update Element";
            btnUpdateElement.UseVisualStyleBackColor = true;
            btnUpdateElement.Click += btnUpdateElement_Click;
            // 
            // btnDeleteElement
            // 
            btnDeleteElement.Location = new Point(392, 437);
            btnDeleteElement.Name = "btnDeleteElement";
            btnDeleteElement.Size = new Size(120, 23);
            btnDeleteElement.TabIndex = 28;
            btnDeleteElement.Text = "Delete Element";
            btnDeleteElement.UseVisualStyleBackColor = true;
            btnDeleteElement.Click += btnDeleteElement_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // ElementCRUD
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(524, 501);
            Controls.Add(btnDeleteElement);
            Controls.Add(btnUpdateElement);
            Controls.Add(txtUpdateName);
            Controls.Add(lbUpdateName);
            Controls.Add(cbName);
            Controls.Add(btnClean);
            Controls.Add(btnAddElement);
            Controls.Add(dgCRUD);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnRead);
            Controls.Add(lbAdvantage);
            Controls.Add(lbNull);
            Controls.Add(cbNull);
            Controls.Add(lbResistance);
            Controls.Add(cbResistance);
            Controls.Add(cbAdvantage);
            Controls.Add(lbAffinities);
            Controls.Add(txtName);
            Controls.Add(lbName);
            Controls.Add(dgElementIndex);
            Controls.Add(btnCreate);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "ElementCRUD";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Elements";
            ((System.ComponentModel.ISupportInitialize)dgElementIndex).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgCRUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCreate;
        private DataGridView dgElementIndex;
        private Label lbName;
        private TextBox txtName;
        private Label lbAffinities;
        private ComboBox cbAdvantage;
        private ComboBox cbResistance;
        private Label lbResistance;
        private ComboBox cbNull;
        private Label lbNull;
        private Label lbAdvantage;
        private Button btnRead;
        private Button btnDelete;
        private Button btnUpdate;
        private DataGridView dgCRUD;
        private Button btnAddElement;
        private Button btnClean;
        private ComboBox cbName;
        private Label lbUpdateName;
        private TextBox txtUpdateName;
        private Button btnUpdateElement;
        private Button btnDeleteElement;
        private ErrorProvider errorProvider1;
    }
}