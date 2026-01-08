using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using static FroggyBoard.DatabaseHelper; // คงไว้ตามโค้ดที่คุณให้มา

namespace FroggyBoard
{
    public partial class Allitem : Form
    {
        // ----------------------------------------------------------
        // 💡 ฟิลด์ (Fields) - เพิ่มตัวแปรสถานะ
        // ----------------------------------------------------------
        private int _currentUserID;
        private string _sortOrder = "DATE";

        // 🚨 TEMP FIX ที่เคยมี: ถูกลบออกเพื่อให้ใช้ flowLayoutPanel1 จาก Designer แทน
        // 🚨 NOTE: flowLayoutPanel1 จะถูกอ้างอิงถึงในโค้ด Logic แทน flowLayoutPanel_Categories

        // ----------------------------------------------------------
        // 💡 Constructor
        // ----------------------------------------------------------
        public Allitem(int userId)
        {
            InitializeComponent();
            _currentUserID = userId;
        }

        public Allitem()
        {
            InitializeComponent();
        }

        private void Allitem_Load(object sender, EventArgs e)
        {
            // 🟢 โหลด CheckBoxs หมวดหมู่แบบ Dynamic
            LoadCategoryCheckboxes();
            // 🟢 โหลดสินค้าทั้งหมดเมื่อฟอร์มเปิด
            LoadFilteredProducts();
        }

        // 🟢 NEW: เมธอดสำหรับสร้าง CheckBoxs หมวดหมู่จาก DB
        private void LoadCategoryCheckboxes()
        {
            // 🛑 ใช้ flowLayoutPanel1 ซึ่งมีอยู่ใน Designer
            if (flowLayoutPanel1 != null)
            {
                flowLayoutPanel1.Controls.Clear();

                // 🚨 ต้องแน่ใจว่า DatabaseHelper.GetAllCategories() และ class Category มีอยู่
                List<Category> categories = DatabaseHelper.GetAllCategories();

                foreach (var cat in categories)
                {
                    CheckBox cb = new CheckBox
                    {
                        Text = cat.CategoryName,
                        Tag = cat.CategoryName,
                        AutoSize = true,
                        Font = new Font("Tahoma", 13.8F),
                        // Margin: จัดให้ชิดซ้ายในพื้นที่ (48, 215)
                        Margin = new Padding(15, 5, 3, 5),
                        BackColor = Color.White
                    };
                    cb.CheckedChanged += CheckBox_CheckedChanged;
                    flowLayoutPanel1.Controls.Add(cb); // 🛑 ใช้ flowLayoutPanel1
                }
            }
        }

        // ==========================================================
        // 📦 ส่วนที่ 1: เมธอดหลักในการโหลด กรอง และเรียงลำดับสินค้า
        // ==========================================================
        private void LoadFilteredProducts()
        {
            string searchKeyword = textBox1.Text.Trim();
            List<string> selectedCategories = GetSelectedCategories();

            // 🟢 ใช้คลาส Product โดยตรง
            List<Product> allProducts = DatabaseHelper.GetAllActiveProducts(searchKeyword, selectedCategories, _sortOrder);

            flowLayoutPanel_Items.Controls.Clear();

            if (allProducts.Count == 0)
            {
                MessageBox.Show("ไม่พบสินค้าที่ตรงตามเงื่อนไขการค้นหา/กรอง", "ข้อมูลสินค้า", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (var product in allProducts)
            {
                Panel productPanel = CreateProductPanel(product);
                flowLayoutPanel_Items.Controls.Add(productPanel);
            }
        }

        // 🟢 เมธอดช่วยในการดึง Category ที่ถูกเลือกจาก CheckBoxs ที่สร้าง Dynamic
        private List<string> GetSelectedCategories()
        {
            List<string> categories = new List<string>();

            // 🛑 ใช้ flowLayoutPanel1
            if (flowLayoutPanel1 != null)
            {
                foreach (Control control in flowLayoutPanel1.Controls)
                {
                    if (control is CheckBox cb)
                    {
                        if (cb.Checked)
                        {
                            categories.Add(cb.Text.Trim());
                        }
                    }
                }
            }
            return categories;
        }


        // 🟢 ใช้คลาส Product โดยตรงใน Parameter
        private Panel CreateProductPanel(Product product)
        {
            Panel panel = new Panel();
            panel.Size = new Size(200, 300);
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Margin = new Padding(20);

            string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProductImages", product.picture1);

            // 3. สร้าง PictureBox (แสดงรูปภาพ)
            PictureBox picBox = new PictureBox();
            picBox.Size = new Size(180, 180);
            picBox.Location = new Point(10, 10);
            picBox.SizeMode = PictureBoxSizeMode.Zoom;

            picBox.Tag = product.productID;
            picBox.Click += PicBox_Click;

            if (File.Exists(imagePath))
            {
                try
                {
                    using (var stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                    {
                        picBox.Image = Image.FromStream(stream);
                    }
                }
                catch (Exception)
                {
                    picBox.Image = null;
                }
            }

            // 4. สร้าง Label (แสดงชื่อสินค้า)
            Label nameLabel = new Label();
            nameLabel.Text = product.name;
            nameLabel.Location = new Point(10, 200);
            nameLabel.AutoSize = false;
            nameLabel.Size = new Size(180, 20);
            nameLabel.Font = new Font("Tahoma", 14, FontStyle.Bold);

            // 5. สร้าง Label (แสดงราคา)
            Label priceLabel = new Label();
            priceLabel.Text = $"฿ {product.price:N2}";
            priceLabel.Location = new Point(10, 225);
            priceLabel.Font = new Font("Tahoma", 12);


            // 6. เพิ่ม Control ทั้งหมดเข้า Panel
            panel.Controls.Add(picBox);
            panel.Controls.Add(nameLabel);
            panel.Controls.Add(priceLabel);

            // 7. ปุ่ม "เพิ่มสินค้า"
            Button btnView = new Button();
            btnView.Text = "เพิ่มสินค้า";
            btnView.Size = new Size(180, 30);
            btnView.Location = new Point(10, 260);
            btnView.Tag = product.productID;

            btnView.Click += ButtonAddToCart_Click;

            panel.Controls.Add(btnView);

            return panel;
        }

        // ==========================================================
        // 🔍 ส่วนที่ 2: Event Handlers สำหรับค้นหา กรอง และเรียงลำดับ
        // ==========================================================

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            LoadFilteredProducts();
        }

        private void button_s_Click(object sender, EventArgs e)
        {
            LoadFilteredProducts();
        }

        private void CheckBox_CheckedChanged(object sender, EventArgs e)
        {
            LoadFilteredProducts();
        }

        private void button_min_Click(object sender, EventArgs e)
        {
            _sortOrder = "PRICE_ASC";
            LoadFilteredProducts();
        }

        private void button_max_Click(object sender, EventArgs e)
        {
            _sortOrder = "PRICE_DESC";
            LoadFilteredProducts();
        }


        // ==========================================================
        // 🛒 ส่วนที่ 3: การจัดการตะกร้าสินค้าและดูรายละเอียด
        // ==========================================================

        private void ButtonAddToCart_Click(object sender, EventArgs e)
        {
            if (sender is Button button && button.Tag is int productID)
            {
                Product product = DatabaseHelper.GetProductByID(productID);

                if (product != null)
                {
                    // 🚨 ต้องแน่ใจว่า GlobalCartManager อยู่ในขอบเขต
                    var existingItem = GlobalCartManager.CartItems.FirstOrDefault(i => i.ProductID == productID);
                    int currentCartQuantity = existingItem?.Quantity ?? 0;
                    int quantityToAdd = 1;

                    if (currentCartQuantity + quantityToAdd > product.stock_quantity)
                    {
                        MessageBox.Show($"สินค้า '{product.name}' มีเหลือในสต็อกเพียง {product.stock_quantity} ชิ้น คุณมีในตะกร้าแล้ว {currentCartQuantity} ชิ้น",
                                        "สต็อกไม่พอ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    bool success = GlobalCartManager.AddProductToCart(
                        product.productID,
                        product.name,
                        product.price,
                        product.picture1,
                        product.stock_quantity,
                        quantity: quantityToAdd
                    );

                    if (success)
                    {
                        MessageBox.Show($"{product.name} ถูกเพิ่มในตะกร้าแล้ว! (รวม {GlobalCartManager.CartItems.Sum(i => i.Quantity)} ชิ้นในตะกร้า)",
                                        "เพิ่มสินค้าสำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        // 🟢 แก้ไข: เปิดฟอร์ม ProductDetail
        private void PicBox_Click(object sender, EventArgs e)
        {
            if (sender is PictureBox picBox && picBox.Tag is int productID)
            {
                // 🚨 ต้องมี Form ProductDetail ที่รับ (productID, userID)
                ProductDetail detailForm = new ProductDetail(productID, _currentUserID);
                detailForm.Show();
                // ไม่ปิดฟอร์ม Allitem เพื่อให้ผู้ใช้เลือกสินค้าอื่นต่อ
            }
        }


        // ==========================================================
        // 🌐 ส่วนที่ 4: การนำทาง (Navigation)
        // ==========================================================

        private void button_contact_Click(object sender, EventArgs e)
        {
            // 🚨 ต้องมี Form Contact ที่รับ UserID
            Contact contactForm = new Contact(_currentUserID);
            contactForm.Show();
            this.Hide();
        }

        private void button_allitem_Click(object sender, EventArgs e)
        {
            // คงเดิม (อยู่ที่หน้า Allitem อยู่แล้ว)
        }

        private void FroggyBoard1_Click(object sender, EventArgs e)
        {
            // 🚨 ต้องมี Form Home ที่รับ UserID
            Home homeForm = new Home(_currentUserID);
            homeForm.Show();
            this.Hide();
        }

        // 🟢 แก้ไข: นำทางไป Account
        private void button_account_Click(object sender, EventArgs e)
        {
            // 🚨 ต้องมี Form Account ที่รับ UserID
            Account accountForm = new Account(_currentUserID);
            accountForm.Show();
            this.Hide();
        }

        // 🟢 แก้ไข: นำทางไป CartWin
        private void button_c_Click(object sender, EventArgs e)
        {
            // 🚨 ต้องมี Form CartWin ที่รับ UserID
            CartWin cartForm = new CartWin(_currentUserID);
            cartForm.Show();
            this.Hide();
        }

        private void pictureBox14_Click(object sender, EventArgs e) { }
        private void flowLayoutPanel_Items_Paint(object sender, PaintEventArgs e) { }
    }
}