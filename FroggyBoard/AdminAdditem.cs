using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
// ต้องเพิ่ม MySql.Data.MySqlClient และ System.IO สำหรับการจัดการไฟล์
using System.IO;

namespace FroggyBoard
{
    public partial class AdminAdditem : Form
    {
        // ฟิลด์สำหรับเก็บ URL รูปภาพชั่วคราว (สูงสุด 4 รูป)
        private string[] _imagePaths = new string[4] { string.Empty, string.Empty, string.Empty, string.Empty };
        // ฟิลด์สำหรับเก็บจำนวนสินค้า
        private int _stockCount = 0;

        public AdminAdditem()
        {
            InitializeComponent();
            // 🟢 เพิ่ม: โหลดรายการหมวดหมู่และจำนวนผู้เล่น
            LoadComboBoxItems();
            // เรียกเมธอดเริ่มต้นค่า
            UpdateStockTextBox();
        }

        // ==========================================================
        // 🆕 0. โหลดรายการ ComboBox (โค้ดใหม่)
        // ==========================================================
        private void LoadComboBoxItems()
        {
            // 1. โหลดหมวดหมู่สินค้า
            comboBox_categories.Items.Clear();
            comboBox_categories.Items.Add("ดูโอ้");
            comboBox_categories.Items.Add("ครอบครัว");
            comboBox_categories.Items.Add("วางแผน");
            comboBox_categories.Items.Add("สงคราม");
            comboBox_categories.Items.Add("สยองขวัญ");
            comboBox_categories.Items.Add("อุปกรณ์");

            // 2. โหลดจำนวนผู้เล่น (สมมติตั้งแต่ 1 ถึง 8+)
            comboBox_number.Items.Clear();
            comboBox_number.Items.Add("1-2");
            comboBox_number.Items.Add("2-4");
            comboBox_number.Items.Add("2-6");
            comboBox_number.Items.Add("2-8");
            comboBox_number.Items.Add("3-4");
            comboBox_number.Items.Add("4-6");
            comboBox_number.Items.Add("4-8");
            comboBox_number.Items.Add("8+");

            // 3. ตั้งค่าเริ่มต้น
            if (comboBox_categories.Items.Count > 0)
            {
                comboBox_categories.SelectedIndex = 0; // เลือก "ดูโอ้" เป็นค่าเริ่มต้น
            }
            if (comboBox_number.Items.Count > 0)
            {
                comboBox_number.SelectedIndex = 0; // เลือก "1-2" เป็นค่าเริ่มต้น 
            }
        }

        // ==========================================================
        // 💡 1. การจัดการรูปภาพ (pictureBox_01_Click ถึง pictureBox_04_Click)
        // ==========================================================
        private void UploadImage(int index, PictureBox pictureBox)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Image Files(*.jpg; *.jpeg; *.gif; *.bmp; *.png)|*.jpg; *.jpeg; *.gif; *.bmp; *.png";

            if (open.ShowDialog() == DialogResult.OK)
            {
                // 1. บันทึกเส้นทางไฟล์ชั่วคราว
                _imagePaths[index] = open.FileName;
                // 2. แสดงภาพใน PictureBox
                try
                {
                    pictureBox.Image = new Bitmap(open.FileName);
                    pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ไม่สามารถโหลดรูปภาพได้: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void pictureBox_01_Click(object sender, EventArgs e)
        {
            UploadImage(0, (PictureBox)sender);
        }

        private void pictureBox02_Click(object sender, EventArgs e)
        {
            UploadImage(1, (PictureBox)sender);
        }

        private void pictureBox03_Click(object sender, EventArgs e)
        {
            UploadImage(2, (PictureBox)sender);
        }

        private void pictureBox04_Click(object sender, EventArgs e)
        {
            UploadImage(3, (PictureBox)sender);
        }

        // ==========================================================
        // 💡 2. การจัดการจำนวนสินค้า (Stock Count)
        // ==========================================================
        private void UpdateStockTextBox()
        {
            // 🚨 สมมติว่าชื่อ TextBox สำหรับจำนวนคือ 'textBox_Number' 
            // หากคุณยังไม่ได้ตั้งชื่อ ต้องแน่ใจว่าได้แก้ชื่อใน Designer แล้ว
            textBox_Number.Text = _stockCount.ToString();
        }

        private void textBox_Number_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(textBox_Number.Text, out int newCount))
            {
                _stockCount = Math.Max(0, newCount);
            }
            else if (!string.IsNullOrEmpty(textBox_Number.Text))
            {
                // ถ้ากรอกไม่ใช่ตัวเลข ให้กลับไปเป็นค่าเดิม
                textBox_Number.Text = _stockCount.ToString();
            }
        }

        private void button_Reduce_number_Click(object sender, EventArgs e)
        {
            if (_stockCount > 0)
            {
                _stockCount--;
                UpdateStockTextBox();
            }
        }

        private void button_Add_number_Click(object sender, EventArgs e)
        {
            _stockCount++;
            UpdateStockTextBox();
        }

        // ==========================================================
        // 💡 3. บันทึกสินค้า (button_Add_products_Click_1)
        // ==========================================================
        private void button_Add_products_Click_1(object sender, EventArgs e)
        {
            

            // 1. ตรวจสอบข้อมูล
            if (string.IsNullOrWhiteSpace(textBox5.Text) ||
                !decimal.TryParse(textBox_Product_price.Text, out decimal price) || price <= 0 ||
                comboBox_categories.SelectedItem == null ||
                comboBox_number.SelectedItem == null)
            {
                MessageBox.Show("กรุณากรอกข้อมูลสินค้า (ชื่อ/ราคา) และเลือกหมวดหมู่/จำนวนผู้เล่นให้ถูกต้อง", "ข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. สร้าง Object Product
            FroggyBoard.Product newProduct = new FroggyBoard.Product
            {
                name = textBox_Product_name.Text.Trim(),
                price = price,
                // 🟢 ค่าที่เลือกจาก ComboBox ทั้งสอง
                player_range = comboBox_number.SelectedItem.ToString(),
                category_name = comboBox_categories.SelectedItem.ToString(),
                // ------------------------------------
                description = textBox_Product_details.Text,
                stock_quantity = _stockCount,
                picture1 = _imagePaths[0],
                picture2 = _imagePaths[1],
                picture3 = _imagePaths[2],
                picture4 = _imagePaths[3],
                // DateAdded และ is_active จะถูกกำหนดใน DatabaseHelper
            };

            // 3. บันทึกข้อมูล
            if (DatabaseHelper.AddProduct(newProduct))
            {
                MessageBox.Show("เพิ่มสินค้าใหม่สำเร็จแล้ว!", "บันทึกข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Information);

                AdminWarehouse warehouseForm = new AdminWarehouse();
                warehouseForm.Show();
                this.Hide();

            }
        }

        // เมธอดที่ไม่ได้ถูกใช้งานในโค้ดตัวอย่างนี้ แต่คุณอาจต้องการคงไว้
        private void textBox_Product_name_TextChanged(object sender, EventArgs e) { }
        private void button_Add_products_Click(object sender, EventArgs e) { }
        private void textBox_Product_price_TextChanged(object sender, EventArgs e) { }
        private void comboBox_categories_SelectedIndexChanged(object sender, EventArgs e) { }
        private void comboBox_number_SelectedIndexChanged(object sender, EventArgs e) { }

        // ==========================================================
        // 💡 4. การนำทาง (Navigation)
        // ==========================================================
        private void button_Sales2_Click(object sender, EventArgs e)
        {
            AdminTotal totalForm = new AdminTotal();
            totalForm.Show();
            this.Hide();
        }

        private void button_warehouse2_Click(object sender, EventArgs e)
        {
            AdminWarehouse warehouseForm = new AdminWarehouse();
            warehouseForm.Show();
            this.Hide();
        }

        private void button_Product_delivery2_Click(object sender, EventArgs e)
        {
            AdminProductdelivery deliveryForm = new AdminProductdelivery();
            deliveryForm.Show();
            this.Hide();
        }

        private void button_coupon2_Click(object sender, EventArgs e)
        {
            AdminCoupon couponForm = new AdminCoupon();
            couponForm.Show();
            this.Hide();
        }

        private void button_Edit_product2_Click(object sender, EventArgs e)
        {
            // แสดงข้อความเตือนแทนการเปิดหน้าใหม่
            MessageBox.Show(
                "กรุณาเลือกสินค้าที่ต้องการแก้ไขจากหน้าคลังสินค้าก่อน (AdminWarehouse)", // ข้อความหลัก
                "ไม่สามารถเข้าถึงได้โดยตรง", // ชื่อ Title
                MessageBoxButtons.OK, // ปุ่มที่แสดง
                MessageBoxIcon.Information // ไอคอน
            );
        }

        private void button_Logout2_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Close();
        }

        private void textBox_Product_details_TextChanged(object sender, EventArgs e) { }

        private void AdminAdditem_Load(object sender, EventArgs e)
        {
          
            // เปิดใช้งานแถบเลื่อนแนวตั้ง
            textBox_Product_details.ScrollBars = ScrollBars.Vertical;
        }

        private void textBox5_TextChanged_1(object sender, EventArgs e)
        {

        }
    }
}