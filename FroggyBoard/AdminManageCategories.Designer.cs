namespace FroggyBoard
{
    partial class AdminManageCategories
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
            this.textBox_NewCategory = new System.Windows.Forms.TextBox();
            this.dataGridView_Categories = new System.Windows.Forms.DataGridView();
            this.button_DeleteSelected = new System.Windows.Forms.Button();
            this.button_AddCategory = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Categories)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // textBox_NewCategory
            // 
            this.textBox_NewCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(86)))), ((int)(((byte)(65)))));
            this.textBox_NewCategory.Font = new System.Drawing.Font("Tahoma", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_NewCategory.ForeColor = System.Drawing.Color.White;
            this.textBox_NewCategory.Location = new System.Drawing.Point(30, 228);
            this.textBox_NewCategory.Name = "textBox_NewCategory";
            this.textBox_NewCategory.Size = new System.Drawing.Size(350, 52);
            this.textBox_NewCategory.TabIndex = 0;
            // 
            // dataGridView_Categories
            // 
            this.dataGridView_Categories.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView_Categories.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Categories.Location = new System.Drawing.Point(395, 123);
            this.dataGridView_Categories.Name = "dataGridView_Categories";
            this.dataGridView_Categories.RowHeadersWidth = 51;
            this.dataGridView_Categories.RowTemplate.Height = 24;
            this.dataGridView_Categories.Size = new System.Drawing.Size(500, 374);
            this.dataGridView_Categories.TabIndex = 1;
            // 
            // button_DeleteSelected
            // 
            this.button_DeleteSelected.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(86)))), ((int)(((byte)(65)))));
            this.button_DeleteSelected.Font = new System.Drawing.Font("Tahoma", 18F);
            this.button_DeleteSelected.ForeColor = System.Drawing.Color.White;
            this.button_DeleteSelected.Location = new System.Drawing.Point(30, 417);
            this.button_DeleteSelected.Name = "button_DeleteSelected";
            this.button_DeleteSelected.Size = new System.Drawing.Size(350, 50);
            this.button_DeleteSelected.TabIndex = 2;
            this.button_DeleteSelected.Text = "ลบ";
            this.button_DeleteSelected.UseVisualStyleBackColor = false;
            // 
            // button_AddCategory
            // 
            this.button_AddCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(86)))), ((int)(((byte)(65)))));
            this.button_AddCategory.Font = new System.Drawing.Font("Tahoma", 18F);
            this.button_AddCategory.ForeColor = System.Drawing.Color.White;
            this.button_AddCategory.Location = new System.Drawing.Point(30, 338);
            this.button_AddCategory.Name = "button_AddCategory";
            this.button_AddCategory.Size = new System.Drawing.Size(350, 50);
            this.button_AddCategory.TabIndex = 3;
            this.button_AddCategory.Text = "เพิ่ม";
            this.button_AddCategory.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.textBox2);
            this.panel1.Controls.Add(this.textBox_NewCategory);
            this.panel1.Controls.Add(this.dataGridView_Categories);
            this.panel1.Controls.Add(this.button_DeleteSelected);
            this.panel1.Controls.Add(this.button_AddCategory);
            this.panel1.Location = new System.Drawing.Point(43, 23);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(900, 500);
            this.panel1.TabIndex = 116;
            // 
            // textBox2
            // 
            this.textBox2.BackColor = System.Drawing.Color.White;
            this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox2.Font = new System.Drawing.Font("Tahoma", 22.2F);
            this.textBox2.ForeColor = System.Drawing.Color.Black;
            this.textBox2.Location = new System.Drawing.Point(25, 158);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(355, 45);
            this.textBox2.TabIndex = 5;
            this.textBox2.Text = "ชื่อหมวดหมู่สินค้า\r\n";
            this.textBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(86)))), ((int)(((byte)(65)))));
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox1.Font = new System.Drawing.Font("Tahoma", 22.2F);
            this.textBox1.ForeColor = System.Drawing.Color.White;
            this.textBox1.Location = new System.Drawing.Point(3, 26);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(897, 45);
            this.textBox1.TabIndex = 4;
            this.textBox1.Text = "เพิ่มหมวดหมู่สินค้า";
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(86)))), ((int)(((byte)(65)))));
            this.panel2.Controls.Add(this.textBox1);
            this.panel2.Location = new System.Drawing.Point(43, 40);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(900, 100);
            this.panel2.TabIndex = 117;
            // 
            // AdminManageCategories
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.BackgroundImage = global::FroggyBoard.Properties.Resources.BGadmin;
            this.ClientSize = new System.Drawing.Size(982, 553);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "AdminManageCategories";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Categories)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox textBox_NewCategory;
        private System.Windows.Forms.DataGridView dataGridView_Categories;
        private System.Windows.Forms.Button button_DeleteSelected;
        private System.Windows.Forms.Button button_AddCategory;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox textBox2;
    }
}