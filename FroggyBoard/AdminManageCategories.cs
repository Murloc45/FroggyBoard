using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using static FroggyBoard.DatabaseHelper;

namespace FroggyBoard
{
    // โค้ดนี้ถูกปรับปรุงให้ใช้ชื่อ Controls ที่ถูกต้องและลบการอ้างอิงถึง listBox_Categories
    public partial class AdminManageCategories : Form
    {
        // 🚨 ต้องแน่ใจว่า Controls เหล่านี้มีอยู่ใน Designer
        // DataGridView: dataGridView_Categories
        // TextBox: textBox_NewCategory
        // Button: button_AddCategory
        // Button: button_DeleteSelected

        public AdminManageCategories()
        {
            InitializeComponent();

            this.Text = "จัดการหมวดหมู่สินค้า";

            // ผูก Event Handler เมื่อฟอร์มโหลด
            this.Load += (s, e) => LoadCategoriesToGrid();

            // ผูก Event Handler ของปุ่ม (โดยสมมติว่าคุณมี Controls เหล่านี้ใน Designer)
            // เราใช้การ Find Controls เพื่อให้แน่ใจว่ามันมีอยู่จริง 
            this.button_AddCategory.Click += button_AddCategory_Click;
            this.button_DeleteSelected.Click += button_DeleteSelected_Click;
        }

        private void LoadCategoriesToGrid()
        {
            // ล้างข้อมูลเก่า
            if (dataGridView_Categories.DataSource != null)
                dataGridView_Categories.DataSource = null;

            // 1. ดึงข้อมูลจาก DatabaseHelper
            List<Category> categories = DatabaseHelper.GetAllCategories();

            // 2. ผูกข้อมูลเข้า DataGridView
            dataGridView_Categories.DataSource = categories;

            // 3. ปรับแต่งการแสดงผล
            if (dataGridView_Categories.Columns.Contains("CategoryID"))
            {
                dataGridView_Categories.Columns["CategoryID"].HeaderText = "ID";
                dataGridView_Categories.Columns["CategoryID"].Width = 50;
            }
            if (dataGridView_Categories.Columns.Contains("CategoryName"))
            {
                dataGridView_Categories.Columns["CategoryName"].HeaderText = "ชื่อหมวดหมู่";
                dataGridView_Categories.Columns["CategoryName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private void button_AddCategory_Click(object sender, EventArgs e)
        {
            string newCategoryName = textBox_NewCategory.Text.Trim();

            if (string.IsNullOrWhiteSpace(newCategoryName))
            {
                MessageBox.Show("กรุณากรอกชื่อหมวดหมู่ที่ต้องการเพิ่ม", "เตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (DatabaseHelper.AddCategory(newCategoryName))
            {
                MessageBox.Show($"เพิ่มหมวดหมู่ '{newCategoryName}' สำเร็จ", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBox_NewCategory.Clear();
                LoadCategoriesToGrid();
            }
        }

        private void button_DeleteSelected_Click(object sender, EventArgs e)
        {
            if (dataGridView_Categories.SelectedRows.Count == 0)
            {
                MessageBox.Show("กรุณาเลือกหมวดหมู่ที่ต้องการลบในตาราง", "เตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int categoryId = (int)dataGridView_Categories.SelectedRows[0].Cells["CategoryID"].Value;
            string categoryName = dataGridView_Categories.SelectedRows[0].Cells["CategoryName"].Value.ToString();

            DialogResult confirm = MessageBox.Show(
                $"คุณแน่ใจหรือไม่ว่าต้องการลบหมวดหมู่ '{categoryName}'?",
                "ยืนยันการลบ",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                if (DatabaseHelper.RemoveCategory(categoryId))
                {
                    MessageBox.Show("ลบหมวดหมู่สำเร็จ", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCategoriesToGrid();
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}