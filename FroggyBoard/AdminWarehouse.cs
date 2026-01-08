using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO; // สำหรับการจัดการรูปภาพ

namespace FroggyBoard
{
    public partial class AdminWarehouse : Form
    {
        // 💡 ลบฟิลด์ _currentUserID ออก เพื่อให้สอดคล้องกับ Constructor ที่ไม่มีพารามิเตอร์
        // (เนื่องจากปัญหา CS1729 ที่เคยเกิดขึ้น)

        public AdminWarehouse()
        {
            InitializeComponent();
            LoadProducts(); // โหลดสินค้าเมื่อฟอร์มเปิด
        }

        // ==========================================================
        // 🟢 แก้ไข: เมธอดสำหรับดึงและแสดงสินค้าทั้งหมด (เป็น public เพื่อให้ฟอร์ม AdminEditproduct เรียกได้)
        // ==========================================================
        public void LoadProducts()
        {
            try
            {
                List<Product> allProducts = DatabaseHelper.GetAllActiveProducts();

                // 🚨 ต้องแน่ใจว่า FlowLayoutPanel ชื่อ 'flowLayoutPanel_AdminItems' ใน Designer
                flowLayoutPanel_AdminItems.Controls.Clear();

                if (allProducts.Count == 0)
                {
                    // สามารถแสดงข้อความ 'ไม่มีสินค้า' แทนใน Panel ได้
                    return;
                }

                foreach (var product in allProducts)
                {
                    Panel productPanel = CreateProductPanel(product);
                    flowLayoutPanel_AdminItems.Controls.Add(productPanel);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ข้อผิดพลาดในการโหลดสินค้าคลังสินค้า: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==========================================================
        // 💡 เมธอดสำหรับสร้าง UI Panel ของสินค้าแต่ละชิ้น
        // ==========================================================
        private Panel CreateProductPanel(Product product)
        {
            // 1. กำหนดขนาดและสไตล์ของกล่องสินค้า
            Panel panel = new Panel();
            panel.Size = new Size(200, 320); // ปรับความสูง
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Margin = new Padding(15);

            // 2. เตรียมที่อยู่รูปภาพ
            string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProductImages", product.picture1);

            // 3. สร้าง PictureBox
            PictureBox picBox = new PictureBox();
            picBox.Size = new Size(180, 180);
            picBox.Location = new Point(10, 10);
            picBox.SizeMode = PictureBoxSizeMode.Zoom;

            if (File.Exists(imagePath))
            {
                try { picBox.Image = Image.FromFile(imagePath); }
                catch (Exception) { picBox.Image = null; }
            }

            // 4. ชื่อสินค้า (Tahoma 14, Bold)
            Label nameLabel = new Label();
            nameLabel.Text = product.name;
            nameLabel.Location = new Point(10, 200);
            nameLabel.AutoSize = false;
            nameLabel.Size = new Size(180, 20);
            nameLabel.Font = new Font("Tahoma", 14, FontStyle.Bold);

            // 5. ราคา (Tahoma 16, Bold)
            Label priceLabel = new Label();
            priceLabel.Text = $"฿ {product.price:N2} บาท";
            priceLabel.Location = new Point(10, 225);
            priceLabel.Font = new Font("Tahoma", 12);
            //priceLabel.ForeColor = Color.DarkRed;

            // 6. ปุ่ม Edit (สำหรับ Admin)
            Button btnEdit = new Button();
            btnEdit.Text = "แก้ไข";
            btnEdit.Size = new Size(85, 30);
            btnEdit.Location = new Point(10, 275);
            btnEdit.Tag = product.productID;
            btnEdit.Click += new EventHandler(ButtonEdit_Click); // 🟢 เชื่อมต่อ Event Handler

            // 7. ปุ่ม Delete/Disable (สำหรับ Admin)
            Button btnDelete = new Button();
            btnDelete.Text = "ลบ";
            btnDelete.Size = new Size(85, 30);
            btnDelete.Location = new Point(105, 275);
            btnDelete.Tag = product.productID;

            // 8. เพิ่ม Control ทั้งหมดเข้า Panel
            panel.Controls.Add(picBox);
            panel.Controls.Add(nameLabel);
            panel.Controls.Add(priceLabel);
            panel.Controls.Add(btnEdit);
            panel.Controls.Add(btnDelete);

            return panel;
        }

        // 🟢 NEW METHOD: Event Handler สำหรับปุ่มแก้ไข/สต็อก
        private void ButtonEdit_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null || btn.Tag == null)
            {
                return;
            }

            // แปลง Tag เป็น int (ProductID)
            if (int.TryParse(btn.Tag.ToString(), out int productIDToEdit))
            {
                // นำทางไป AdminEditproduct พร้อมส่ง ProductID และส่งฟอร์มปัจจุบันไป
                AdminEditproduct editForm = new AdminEditproduct(productIDToEdit, this);
                editForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("ข้อผิดพลาด: รหัสสินค้าไม่ถูกต้อง", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void comboBox_categories_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button_Sales3_Click(object sender, EventArgs e)
        {
            AdminTotal totalForm = new AdminTotal(); // 🎯 ไม่ส่ง ID
            totalForm.Show();
            this.Hide();
        }

        private void button_Add_products3_Click(object sender, EventArgs e)
        {
            AdminAdditem additemForm = new AdminAdditem(); // 🎯 ไม่ส่ง ID
            additemForm.Show();
            this.Hide();
        }

        private void button_warehouse3_Click(object sender, EventArgs e)
        {
            // อยู่หน้าเดิม
        }

        private void button_Product_delivery3_Click(object sender, EventArgs e)
        {
            AdminProductdelivery deliveryForm = new AdminProductdelivery(); // 🎯 ไม่ส่ง ID
            deliveryForm.Show();
            this.Hide();
        }

        private void button_coupon3_Click(object sender, EventArgs e)
        {
            AdminCoupon couponForm = new AdminCoupon(); // 🎯 ไม่ส่ง ID
            couponForm.Show();
            this.Hide();
        }

        private void button_Edit_product3_Click(object sender, EventArgs e)
        {
            // ไม่ต้องทำอะไรแล้ว เพราะใช้ปุ่มใน Panel
            MessageBox.Show(
                "โปรดใช้ปุ่ม 'แก้ไข/สต็อก' ที่อยู่ในกล่องสินค้าแต่ละชิ้น",
                "ใช้ฟังก์ชันแก้ไข",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void button_Logout3_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Close();
        }

        private void flowLayoutPanel_AdminItems_Paint(object sender, PaintEventArgs e)
        {

        }

        private void AdminWarehouse_Load_1(object sender, EventArgs e)
        {

        }
    }
}