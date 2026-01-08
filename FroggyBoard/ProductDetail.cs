using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO; // 🟢 NEW: ต้องเพิ่มสำหรับจัดการไฟล์รูปภาพ

namespace FroggyBoard
{
    public partial class ProductDetail : Form
    {
        // 🟢 1. ฟิลด์สำหรับเก็บ ProductID ที่ส่งมาจาก Allitem
        private int _productID;
        // 🚨 NEW: ฟิลด์สำหรับเก็บ UserID
        private int _currentUserID;

        // 🟢 NEW FIELDS สำหรับการจัดการรูปภาพ
        private List<string> _imageFileNames; // เก็บชื่อไฟล์รูปภาพ 4 ไฟล์
        private int _currentImageIndex = 0;   // ดัชนีรูปภาพที่กำลังแสดง (0 ถึง 3)

        // 🟢 NEW: 2. Constructor ที่รับ ProductID และ UserID
        public ProductDetail(int productID, int userId)
        {
            InitializeComponent();
            _productID = productID;
            _currentUserID = userId; // เก็บ UserID ไว้ใช้เมื่อนำทาง
            // 💡 เชื่อมโยงเมธอดโหลดข้อมูลเข้ากับ Event Load ของฟอร์ม
            this.Load += new EventHandler(this.ProductDetail_Load);
        }

        // Constructor เดิม (คงไว้)
        public ProductDetail()
        {
            InitializeComponent();
            // ถ้าเรียก Constructor นี้โดยไม่มี ID จะไม่มีข้อมูลแสดง
        }

        // ==========================================================
        // 🟢 NEW: 3. Event Handler เมื่อฟอร์มโหลด
        // ==========================================================
        private void ProductDetail_Load(object sender, EventArgs e)
        {

            textBox_Product_details.ScrollBars = ScrollBars.Vertical;
            // 💡 เรียกเมธอดหลักในการโหลดข้อมูล
            LoadProductDetails();
        }

        // ==========================================================
        // 🟢 NEW: 4. เมธอดสำหรับโหลดและแสดงข้อมูล
        // ==========================================================
        private void LoadProductDetails()
        {
            if (_productID <= 0)
            {
                MessageBox.Show("ไม่สามารถโหลดรายละเอียดสินค้า: Product ID ไม่ถูกต้อง", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            // 💡 เรียกใช้เมธอดจาก DatabaseHelper
            Product product = DatabaseHelper.GetProductByID(_productID);

            if (product != null)
            {
                this.Text = product.name; // ตั้งชื่อหน้าต่าง

                // 💡 แสดงข้อมูลใน Controls (ชื่อ Controls อ้างอิงจาก AdminAdditem/AdminEditproduct)
                textBox_Product_name.Text = product.name;
                textBox_Product_price.Text = product.price.ToString("N2") + " บาท";
                comboBox_categories.Text = product.category_name;
                comboBox_number.Text = product.player_range;
                textBox_Product_details.Text = product.description;

                // 💡 ตั้งค่า Controls เป็น ReadOnly สำหรับหน้าดูรายละเอียด
                textBox_Product_name.ReadOnly = true;
                textBox_Product_price.ReadOnly = true;
                comboBox_categories.Enabled = false;
                comboBox_number.Enabled = false;
                textBox_Product_details.ReadOnly = true;

                // 💡 โหลดรูปภาพทั้งหมดลงใน List (ฟิลด์ใหม่)
                _imageFileNames = new List<string>
                {
                    product.picture1,
                    product.picture2,
                    product.picture3,
                    product.picture4
                }
                .Where(f => !string.IsNullOrEmpty(f)) // กรองเฉพาะไฟล์ที่มีชื่อ
                .ToList();

                // 💡 แสดงรูปแรก
                DisplayCurrentImage();

                // 💡 ตั้งค่าจำนวนสินค้าเริ่มต้นที่ 1 (สมมติว่าคุณใช้ textBox_Number สำหรับจำนวนที่จะซื้อ)
                textBox_Number.Text = "1";
            }
            else
            {
                MessageBox.Show("ไม่พบรายละเอียดสินค้าชิ้นนี้ในฐานข้อมูล", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
            }
        }

        // 🟢 NEW: เมธอดสำหรับแสดงรูปภาพปัจจุบัน
        private void DisplayCurrentImage()
        {
            if (_imageFileNames == null || _imageFileNames.Count == 0)
            {
                pictureBox_01.Image = null;
                return;
            }

            // ตรวจสอบ Index ไม่ให้เกินขอบเขต
            if (_currentImageIndex < 0 || _currentImageIndex >= _imageFileNames.Count)
            {
                _currentImageIndex = 0;
            }

            string fileName = _imageFileNames[_currentImageIndex];
            DisplaySingleImage(pictureBox_01, fileName);

            // 💡 ควบคุมปุ่ม: ให้มีปุ่มเลื่อนรูปภาพก็ต่อเมื่อมีรูปภาพมากกว่า 1 รูป
            // (สมมติว่าคุณมีปุ่ม button_Prev และ button_Next บนฟอร์ม)
            // ถ้าไม่มีปุ่มเหล่านี้ ต้องเพิ่มใน Designer ก่อน
            if (this.Controls.Find("button_Prev", true).FirstOrDefault() is Button prevButton)
            {
                prevButton.Visible = _imageFileNames.Count > 1;
            }
            if (this.Controls.Find("button_Next", true).FirstOrDefault() is Button nextButton)
            {
                nextButton.Visible = _imageFileNames.Count > 1;
            }
        }


        // ==========================================================
        // 🟢 NEW: 5. Helper Method สำหรับโหลดรูปภาพ (ไม่มีการเปลี่ยนแปลง)
        // ==========================================================
        private void DisplaySingleImage(PictureBox pictureBox, string fileName)
        {
            if (pictureBox == null || string.IsNullOrEmpty(fileName)) return;

            string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProductImages", fileName);

            if (File.Exists(imagePath))
            {
                try
                {
                    // ป้องกันการล็อคไฟล์: Clone รูปภาพก่อนแสดง
                    if (pictureBox.Image != null) pictureBox.Image.Dispose();
                    Image originalImage = Image.FromFile(imagePath);
                    pictureBox.Image = (Image)originalImage.Clone();
                    originalImage.Dispose();

                    pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                }
                catch (Exception)
                {
                    // ถ้าเกิดข้อผิดพลาดในการโหลดรูปภาพ
                    pictureBox.Image = null;
                }
            }
            else
            {
                pictureBox.Image = null;
            }
        }


        // ==========================================================
        // 🚨 NEW: 6. Event Handlers สำหรับการเลื่อนรูปภาพ
        // ==========================================================
        // 🟢 ปุ่มเลื่อนไปรูปภาพถัดไป (Next)
        private void button_Next_Click(object sender, EventArgs e)
        {
            if (_imageFileNames != null && _imageFileNames.Count > 1)
            {
                _currentImageIndex = (_currentImageIndex + 1) % _imageFileNames.Count;
                DisplayCurrentImage();
            }
        }

        // 🟢 ปุ่มเลื่อนไปรูปภาพก่อนหน้า (Previous)
        private void button_Prev_Click(object sender, EventArgs e)
        {
            if (_imageFileNames != null && _imageFileNames.Count > 1)
            {
                // ใช้สูตร (Index - 1 + Count) % Count เพื่อให้วนกลับไปรูปสุดท้ายได้
                _currentImageIndex = (_currentImageIndex - 1 + _imageFileNames.Count) % _imageFileNames.Count;
                DisplayCurrentImage();
            }
        }


        // ==========================================================
        // เมธอดเดิมที่ปรับให้เป็นไปตามหน้าที่ของ ProductDetail
        // ==========================================================
        private void textBox_Product_name_TextChanged(object sender, EventArgs e) { }
        private void textBox_Product_price_TextChanged(object sender, EventArgs e) { }
        private void comboBox_categories_SelectedIndexChanged(object sender, EventArgs e) { }
        private void comboBox_number_SelectedIndexChanged(object sender, EventArgs e) { }
        private void textBox_Product_details_TextChanged(object sender, EventArgs e) { }

        // 💡 เมธอดที่เกี่ยวข้องกับการจัดการจำนวนสินค้าที่จะซื้อ
        private void button_Reduce_number_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox_Number.Text, out int quantity) && quantity > 1)
            {
                textBox_Number.Text = (quantity - 1).ToString();
            }
        }

        private void textBox_Number_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox_Number.Text, out int quantity) || quantity < 1)
            {
                // ป้องกันไม่ให้จำนวนน้อยกว่า 1
                textBox_Number.Text = "1";
            }
        }

        private void button_Add_number_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox_Number.Text, out int quantity))
            {
                textBox_Number.Text = (quantity + 1).ToString();
            }
        }

        // 🚨 เมธอดนี้ถูกแก้ไขเพื่อให้เพิ่มสินค้าลงตะกร้าตามจำนวนที่ระบุ (พร้อมตรวจสอบสต็อก)
        private void button_Add_products_Click(object sender, EventArgs e)
        {
            // 1. ตรวจสอบจำนวนที่จะซื้อ
            if (!int.TryParse(textBox_Number.Text, out int quantityToAdd) || quantityToAdd <= 0)
            {
                MessageBox.Show("กรุณาระบุจำนวนสินค้าที่ถูกต้อง (อย่างน้อย 1 ชิ้น)", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. ดึงข้อมูลสินค้าที่ครบถ้วนจาก DatabaseHelper
            Product product = DatabaseHelper.GetProductByID(_productID);

            if (product != null)
            {
                // 🚨 NEW: ตรวจสอบไม่ให้เกินสต็อกรวมกับสินค้าที่มีในตะกร้าแล้ว
                var existingItem = GlobalCartManager.CartItems.FirstOrDefault(i => i.ProductID == _productID);
                int currentCartQuantity = existingItem?.Quantity ?? 0;
                int newTotalQuantity = currentCartQuantity + quantityToAdd;

                if (newTotalQuantity > product.stock_quantity)
                {
                    MessageBox.Show($"สินค้า '{product.name}' มีเหลือในสต็อกเพียง {product.stock_quantity} ชิ้น คุณมีในตะกร้าแล้ว {currentCartQuantity} ชิ้น",
                                    "สต็อกไม่พอ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // ยกเลิกการเพิ่ม
                }

                // 3. เรียกใช้เมธอด AddProductToCart ใน GlobalCartManager
                bool success = GlobalCartManager.AddProductToCart(
                    product.productID,
                    product.name,
                    product.price,
                    product.picture1, // ใช้ picture1 เป็นรูปภาพหลัก
                    product.stock_quantity, // ส่งสต็อกที่มีอยู่เพื่อตรวจสอบ
                    quantity: quantityToAdd // ใช้จำนวนที่ผู้ใช้ระบุใน textBox_Number
                );

                if (success)
                {
                    MessageBox.Show($"{product.name} จำนวน {quantityToAdd} ชิ้น ถูกเพิ่มในตะกร้าแล้ว! (รวม {GlobalCartManager.CartItems.Sum(i => i.Quantity)} ชิ้นในตะกร้า)",
                                    "เพิ่มสินค้าสำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("ไม่พบข้อมูลสินค้า ไม่สามารถเพิ่มลงตะกร้าได้", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pictureBox_01_Click(object sender, EventArgs e)
        {
            // 💡 เมื่อคลิกที่รูปหลัก ให้เลื่อนไปรูปถัดไปได้เลย
            button_Next_Click(sender, e);
        }
    }
}