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
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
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
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(392, 466);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 23);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnRead
            // 
            btnRead.Location = new Point(138, 466);
            btnRead.Name = "btnRead";
            btnRead.Size = new Size(120, 23);
            btnRead.TabIndex = 2;
            btnRead.Text = "Index";
            btnRead.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(264, 466);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(120, 23);
            btnUpdate.TabIndex = 3;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // ItemCRUD
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(524, 501);
            Controls.Add(btnUpdate);
            Controls.Add(btnRead);
            Controls.Add(btnDelete);
            Controls.Add(btnCreate);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "ItemCRUD";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Items";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ErrorProvider errorProvider1;
        private Button btnUpdate;
        private Button btnRead;
        private Button btnDelete;
        private Button btnCreate;
    }
}