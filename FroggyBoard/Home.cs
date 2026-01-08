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
using static FroggyBoard.DatabaseHelper; // 🚨 NEW: เพื่อเรียกใช้เมธอดฐานข้อมูลและโครงสร้างข้อมูล

namespace FroggyBoard
{
    public partial class Home : Form
    {
        //เก็บ UserID ที่รับมาจากหน้า Login
        private int _currentUserID;

        // รับ UserID (ใช้เมื่อล็อกอินสำเร็จ)
        public Home(int userId)
        {
            InitializeComponent();
            _currentUserID = userId; // เก็บ UserID ไว้ใช้เมื่อไปหน้า Account
        }


        public Home()
        {
            InitializeComponent();
        }

        private void pictureBox_ads_Click(object sender, EventArgs e)
        {

        }

        private void button_allitem_Click(object sender, EventArgs e)
        {
            Allitem allitemForm = new Allitem(_currentUserID); // <--- ส่ง UserID!
            allitemForm.Show();
            this.Hide();
        }

        private void FroggyBoard1_Click(object sender, EventArgs e)
        {
            // คงไว้
        }

        private void button_contact_Click(object sender, EventArgs e)
        {
            // ฟอร์ม Contact พร้อมส่ง UserID
            Contact contactForm = new Contact(_currentUserID);
            contactForm.Show();
            this.Hide();
        }

        private void button_accout_Click(object sender, EventArgs e)
        {
            Account accountForm = new Account(_currentUserID); // <--- ส่ง UserID!
            accountForm.Show();
            this.Hide();
        }

        // 🚨 MODIFIED: เพิ่ม Logic โหลดสินค้าขายดี
        private void Home_Load(object sender, EventArgs e)
        {
            // 🟢 1. โหลด Banner (Logic เดิม)
            List<string> savedPaths = DatabaseHelper.GetAllBannerPaths();

            if (savedPaths != null && savedPaths.Count == 4)
            {
                GlobalBannerManager.SetBanners(savedPaths);
            }

            if (GlobalBannerManager.IsBannerConfigured && GlobalBannerManager.BannerImagePaths.Count > 0)
            {
                LoadCurrentBannerImage();
                bannerTimer.Start();
            }

            // 🟢 2. NEW: โหลดสินค้าขายดี
            LoadBestsellerProducts();
        }

        // 🟢 เมธอดสำหรับโหลดและเปลี่ยนภาพแบนเนอร์
        private void LoadCurrentBannerImage()
        {
            if (GlobalBannerManager.IsBannerConfigured && GlobalBannerManager.BannerImagePaths.Count > 0)
            {
                int index = GlobalBannerManager.CurrentBannerIndex;
                string imagePath = GlobalBannerManager.BannerImagePaths[index];

                try
                {
                    if (File.Exists(imagePath))
                    {
                        if (pictureBox_ads.Image != null)
                        {
                            pictureBox_ads.Image.Dispose();
                        }
                        pictureBox_ads.Image = Image.FromFile(imagePath);
                    }
                    else
                    {
                        pictureBox_ads.Image = null;
                        MessageBox.Show($"ไม่พบไฟล์แบนเนอร์ที่ Path: {imagePath}", "ไฟล์ไม่ถูกต้อง", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"ข้อผิดพลาดในการโหลดแบนเนอร์: {ex.Message}", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 🟢 Event Handler สำหรับ Timer
        private void bannerTimer_Tick(object sender, EventArgs e)
        {
            GlobalBannerManager.CurrentBannerIndex++;

            if (GlobalBannerManager.CurrentBannerIndex >= GlobalBannerManager.BannerImagePaths.Count)
            {
                GlobalBannerManager.CurrentBannerIndex = 0;
            }

            LoadCurrentBannerImage();
        }

        private void button_c_Click(object sender, EventArgs e)
        {
            CartWin cartForm = new CartWin(_currentUserID);
            cartForm.Show();
            this.Hide();
        }

        private void LoadBestsellerProducts()
        {
            // 💡 flowLayoutPanel1 คือ FlowLayoutPanel ที่เตรียมไว้แสดง Bestseller ใน Designer
            if (flowLayoutPanel1 != null)
            {
                flowLayoutPanel1.Controls.Clear();
                // ดึงสินค้าขายดี 6 รายการ
                List<BestsellingProduct> bestsellers = DatabaseHelper.GetBestsellingProducts(limit: 6);

                if (bestsellers.Count == 0)
                {
                    Label emptyLabel = new Label();
                    emptyLabel.Text = "ยังไม่มีสินค้าที่มียอดสั่งซื้อ";
                    emptyLabel.AutoSize = true;
                    emptyLabel.Font = new Font("Tahoma", 16);
                    emptyLabel.Margin = new Padding(20);
                    flowLayoutPanel1.Controls.Add(emptyLabel);
                    return;
                }

                foreach (var product in bestsellers)
                {
                    Panel productPanel = CreateBestsellerPanel(product);
                    flowLayoutPanel1.Controls.Add(productPanel);
                }
            }
        }

        private Panel CreateBestsellerPanel(BestsellingProduct product)
        {
            Panel panel = new Panel();
            panel.Size = new Size(200, 250);
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Margin = new Padding(10);
            panel.BackColor = Color.White;

            string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProductImages", product.picture1);

            // 3. สร้าง PictureBox (แสดงรูปภาพ)
            PictureBox picBox = new PictureBox();
            picBox.Size = new Size(180, 150);
            picBox.Location = new Point(10, 10);
            picBox.SizeMode = PictureBoxSizeMode.Zoom;

            picBox.Tag = product.productID;
            picBox.Click += PicBox_Click_Home; // 🚨 Event Handler สำหรับ Home

            if (File.Exists(imagePath))
            {
                try
                {
                    // ต้องใช้ FileStream เพื่อป้องกันการ Lock ไฟล์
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
            nameLabel.Location = new Point(10, 165);
            nameLabel.AutoSize = false;
            nameLabel.Size = new Size(180, 20);
            nameLabel.Font = new Font("Tahoma", 12, FontStyle.Bold);

            // 5. สร้าง Label (แสดงราคา)
            Label priceLabel = new Label();
            priceLabel.Text = $"฿ {product.price:N2}";
            priceLabel.Location = new Point(10, 185);
            priceLabel.Font = new Font("Tahoma", 10);

            // 6. ปุ่ม "เพิ่มสินค้า"
            Button btnAddToCart = new Button();
            btnAddToCart.Text = "เพิ่มสินค้า";
            btnAddToCart.Size = new Size(180, 30);
            btnAddToCart.Location = new Point(10, 215);
            btnAddToCart.Tag = product.productID;
            btnAddToCart.BackColor = Color.FromArgb(207, 86, 65);
            btnAddToCart.ForeColor = Color.White;

            btnAddToCart.Click += ButtonAddToCart_Click_Home; // 🚨 Event Handler สำหรับ Home

            // 7. เพิ่ม Control ทั้งหมดเข้า Panel
            panel.Controls.Add(picBox);
            panel.Controls.Add(nameLabel);
            panel.Controls.Add(priceLabel);
            panel.Controls.Add(btnAddToCart);

            return panel;
        }


        // 🟢 NEW: Event Handler สำหรับคลิกดูรายละเอียดสินค้า (ในหน้า Home)
        private void PicBox_Click_Home(object sender, EventArgs e)
        {
            if (sender is PictureBox picBox && picBox.Tag is int productID)
            {
                // 🚨 ต้องมี Form ProductDetail ที่รับ (productID, userID)
                ProductDetail detailForm = new ProductDetail(productID, _currentUserID);
                detailForm.Show();
            }
        }

        // 🟢 NEW: Event Handler สำหรับเพิ่มลงตะกร้าในหน้า Home
        private void ButtonAddToCart_Click_Home(object sender, EventArgs e)
        {
            if (sender is Button button && button.Tag is int productID)
            {
                Product product = DatabaseHelper.GetProductByID(productID); // ต้องมี GetProductByID(int) ใน DatabaseHelper

                if (product != null)
                {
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
    }
}