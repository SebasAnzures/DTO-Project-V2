namespace DTO_Project.Presentacion
{
    partial class ItemCRUD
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
            errorProvider1 = new ErrorProvider(components);
            btnCreate = new Button();
            btnDelete = new Button();
            btnRead = new Button();
            btnUpdate = new Button();
            dgItemRead = new DataGridView();
            lbName = new Label();
            txtName = new TextBox();
            lbElement = new Label();
            cbElement = new ComboBox();
            lbValue = new Label();
            numValue = new NumericUpDown();
            dgItemCRUD = new DataGridView();
            lbUpdateItem = new Label();
            cbItem = new ComboBox();
            btnAddItem = new Button();
            btnClear = new Button();
            btnUpdateItem = new Button();
            btnDeleteItem = new Button();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgItemRead).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numValue).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgItemCRUD).BeginInit();
            SuspendLayout();
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(12, 466);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(120, 23);
            btnCreate.TabIndex = 0;
            btnCreate.Text = "Add";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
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
            // dgItemRead
            // 
            dgItemRead.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgItemRead.Location = new Point(12, 12);
            dgItemRead.Name = "dgItemRead";
            dgItemRead.Size = new Size(500, 448);
            dgItemRead.TabIndex = 4;
            // 
            // lbName
            // 
            lbName.AutoSize = true;
            lbName.Location = new Point(12, 12);
            lbName.Name = "lbName";
            lbName.Size = new Size(66, 15);
            lbName.TabIndex = 5;
            lbName.Text = "Item Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(12, 30);
            txtName.Name = "txtName";
            txtName.Size = new Size(246, 23);
            txtName.TabIndex = 6;
            // 
            // lbElement
            // 
            lbElement.AutoSize = true;
            lbElement.Location = new Point(12, 56);
            lbElement.Name = "lbElement";
            lbElement.Size = new Size(50, 15);
            lbElement.TabIndex = 7;
            lbElement.Text = "Element";
            // 
            // cbElement
            // 
            cbElement.FormattingEnabled = true;
            cbElement.Location = new Point(12, 74);
            cbElement.Name = "cbElement";
            cbElement.Size = new Size(120, 23);
            cbElement.TabIndex = 8;
            // 
            // lbValue
            // 
            lbValue.AutoSize = true;
            lbValue.Location = new Point(138, 56);
            lbValue.Name = "lbValue";
            lbValue.Size = new Size(35, 15);
            lbValue.TabIndex = 9;
            lbValue.Text = "Value";
            // 
            // numValue
            // 
            numValue.Location = new Point(138, 75);
            numValue.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numValue.Name = "numValue";
            numValue.Size = new Size(120, 23);
            numValue.TabIndex = 10;
            numValue.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // dgItemCRUD
            // 
            dgItemCRUD.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgItemCRUD.Location = new Point(12, 104);
            dgItemCRUD.Name = "dgItemCRUD";
            dgItemCRUD.Size = new Size(500, 327);
            dgItemCRUD.TabIndex = 11;
            // 
            // lbUpdateItem
            // 
            lbUpdateItem.AutoSize = true;
            lbUpdateItem.Location = new Point(264, 12);
            lbUpdateItem.Name = "lbUpdateItem";
            lbUpdateItem.Size = new Size(65, 15);
            lbUpdateItem.TabIndex = 12;
            lbUpdateItem.Text = "Select Item";
            // 
            // cbItem
            // 
            cbItem.FormattingEnabled = true;
            cbItem.Location = new Point(264, 30);
            cbItem.Name = "cbItem";
            cbItem.Size = new Size(248, 23);
            cbItem.TabIndex = 13;
            cbItem.SelectedIndexChanged += cbItem_SelectedIndexChanged;
            // 
            // btnAddItem
            // 
            btnAddItem.Location = new Point(12, 437);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(120, 23);
            btnAddItem.TabIndex = 14;
            btnAddItem.Text = "Add Item";
            btnAddItem.UseVisualStyleBackColor = true;
            btnAddItem.Click += btnAddItem_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(138, 437);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(120, 23);
            btnClear.TabIndex = 15;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnUpdateItem
            // 
            btnUpdateItem.Location = new Point(264, 437);
            btnUpdateItem.Name = "btnUpdateItem";
            btnUpdateItem.Size = new Size(120, 23);
            btnUpdateItem.TabIndex = 16;
            btnUpdateItem.Text = "Update Item";
            btnUpdateItem.UseVisualStyleBackColor = true;
            btnUpdateItem.Click += btnUpdateItem_Click;
            // 
            // btnDeleteItem
            // 
            btnDeleteItem.Location = new Point(390, 437);
            btnDeleteItem.Name = "btnDeleteItem";
            btnDeleteItem.Size = new Size(120, 23);
            btnDeleteItem.TabIndex = 17;
            btnDeleteItem.Text = "Delete item";
            btnDeleteItem.UseVisualStyleBackColor = true;
            btnDeleteItem.Click += btnDeleteItem_Click;
            // 
            // ItemCRUD
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(524, 501);
            Controls.Add(btnDeleteItem);
            Controls.Add(btnUpdateItem);
            Controls.Add(btnClear);
            Controls.Add(btnAddItem);
            Controls.Add(cbItem);
            Controls.Add(lbUpdateItem);
            Controls.Add(dgItemCRUD);
            Controls.Add(numValue);
            Controls.Add(lbValue);
            Controls.Add(cbElement);
            Controls.Add(lbElement);
            Controls.Add(txtName);
            Controls.Add(lbName);
            Controls.Add(dgItemRead);
            Controls.Add(btnUpdate);
            Controls.Add(btnRead);
            Controls.Add(btnDelete);
            Controls.Add(btnCreate);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "ItemCRUD";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Items";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgItemRead).EndInit();
            ((System.ComponentModel.ISupportInitialize)numValue).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgItemCRUD).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ErrorProvider errorProvider1;
        private Button btnUpdate;
        private Button btnRead;
        private Button btnDelete;
        private Button btnCreate;
        private DataGridView dgItemRead;
        private DataGridView dgItemCRUD;
        private NumericUpDown numValue;
        private Label lbValue;
        private ComboBox cbElement;
        private Label lbElement;
        private TextBox txtName;
        private Label lbName;
        private Button btnAddItem;
        private ComboBox cbItem;
        private Label lbUpdateItem;
        private Button btnDeleteItem;
        private Button btnUpdateItem;
        private Button btnClear;
    }
}