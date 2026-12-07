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
            btnCreate = new Button();
            dgElementIndex = new DataGridView();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgElementIndex).BeginInit();
            SuspendLayout();
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(12, 466);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(120, 23);
            btnCreate.TabIndex = 0;
            btnCreate.Text = "button1";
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
            // button2
            // 
            button2.Location = new Point(138, 466);
            button2.Name = "button2";
            button2.Size = new Size(120, 23);
            button2.TabIndex = 5;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(392, 466);
            button3.Name = "button3";
            button3.Size = new Size(120, 23);
            button3.TabIndex = 6;
            button3.Text = "button3";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(266, 466);
            button4.Name = "button4";
            button4.Size = new Size(120, 23);
            button4.TabIndex = 7;
            button4.Text = "button4";
            button4.UseVisualStyleBackColor = true;
            // 
            // ElementCRUD
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(524, 501);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(dgElementIndex);
            Controls.Add(btnCreate);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "ElementCRUD";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Elements";
            ((System.ComponentModel.ISupportInitialize)dgElementIndex).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnCreate;
        private DataGridView dgElementIndex;
        private Button button2;
        private Button button3;
        private Button button4;
    }
}