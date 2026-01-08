using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO; // ต้องเพิ่ม: สำหรับการจัดการรูปภาพ
using System.Globalization; // 🟢 NEW: สำหรับการจัดรูปแบบตัวเลข

namespace FroggyBoard
{
    public partial class CartWin : Form
    {
        private readonly int _currentUserID;

        // 🚨 TEMP FIX: เพิ่มการประกาศ Controls ที่หายไปจาก Designer เพื่อแก้ Error CS103
        //    โดยปกติ Controls เหล่านี้จะถูกประกาศใน CartWin.Designer.cs
        //    คุณอาจต้องลบบรรทัดเหล่านี้ออกหากคุณแก้ไข Designer.cs ให้มี Controls เหล่านี้แล้ว
        public System.Windows.Forms.TextBox textBox_Total;
        public System.Windows.Forms.TextBox textBox_bath;
        
        // -----------------

        // 🟢 Constructor ที่รับ UserID
        public CartWin(int userId)
        {
            InitializeComponent();
            _currentUserID = userId;
        }

        // Constructor เดิม (ถ้าจำเป็นต้องมี)
        public CartWin()
        {
            InitializeComponent();
        }

        private void CartWin_Load(object sender, EventArgs e)
        {
            // 🟢 โหลดรายการสินค้าในตะกร้าเมื่อฟอร์มเปิด
            LoadCartItems();
            // 🟢 อัปเดตส่วนสรุปราคาเมื่อโหลดฟอร์ม
            UpdateCartSummary();

        }

        // ==========================================================
        // 1. เมธอดหลัก: โหลดและแสดงรายการสินค้าในตะกร้า
        // ==========================================================
        private void LoadCartItems()
        {
            // 🚨 ตรวจสอบ: FlowLayoutPanel ต้องชื่อ flowLayoutPanel_Cart
            flowLayoutPanel_Cart.Controls.Clear();

            if (GlobalCartManager.CartItems.Count == 0)
            {
                // แสดงข้อความเมื่อตะกร้าว่าง
                Label emptyLabel = new Label();
                emptyLabel.Text = "ตะกร้าสินค้าว่างเปล่า";
                emptyLabel.AutoSize = false;
                emptyLabel.Size = new Size(flowLayoutPanel_Cart.Width - 20, 40);
                emptyLabel.TextAlign = ContentAlignment.MiddleCenter;
                emptyLabel.Font = new Font("Tahoma", 16, FontStyle.Bold);
                emptyLabel.Margin = new Padding(0, 150, 0, 0);
                flowLayoutPanel_Cart.Controls.Add(emptyLabel);

                UpdateTotalDisplay();
                return;
            }

            // วนลูปเพื่อสร้าง Panel ของรายการสินค้าแต่ละชิ้น
            foreach (var item in GlobalCartManager.CartItems)
            {
                Panel itemPanel = CreateCartItemPanel(item);
                flowLayoutPanel_Cart.Controls.Add(itemPanel);
            }

            // อัปเดตราคารวมทั้งหมด
            UpdateTotalDisplay();
        }

        // 2. เมธอดตัวช่วย: อัปเดตราคารวมที่ด้านล่างของฟอร์ม (ปรับให้เรียก UpdateCartSummary)
        private void UpdateTotalDisplay()
        {
            // เมธอดเดิมใช้ total = GlobalCartManager.GetCartTotal()
            // เราจะเปลี่ยนให้เมธอดนี้เรียก UpdateCartSummary() เพื่อรวมตรรกะคูปอง
            UpdateCartSummary();

            // ใช้ค่า Total เดิม (Total สินค้าทั้งหมดก่อนส่วนลด) เพื่ออัปเดต TextBox เดิม (ถ้ามี)
            decimal total = GlobalCartManager.GetCartTotal();
            // 🚨 ตรวจสอบ: TextBox ต้องชื่อ textBox_TotalAmount
            // 💡 เนื่องจากไม่มี textBox_TotalAmount ใน designer.cs ที่ให้มา แต่มีในโค้ดเก่า, ผมจะใช้ตัวแปรที่ประกาศด้านบนแทน
            if (textBox_Total != null) // ใช้ textBox_Total แทน textBox_TotalAmount
                textBox_Total.Text = $"฿ {total:N2}";
        }

        // 🟢 NEW METHOD: อัปเดตส่วนสรุปราคาทั้งหมด (Total, Discount, Net Total)
        private void UpdateCartSummary()
        {
            decimal rawTotal = GlobalCartManager.GetCartTotal();
            decimal discountAmount = GlobalCartManager.CalculateDiscountAmount();
            decimal discountedTotal = GlobalCartManager.GetDiscountedTotal();

            // 1. ราคารวมสินค้าทั้งหมด (ก่อนส่วนลด)
            if (textBox_Total != null)
                textBox_Total.Text = rawTotal.ToString("N2", CultureInfo.GetCultureInfo("th-TH"));

            // 2. ส่วนลดคูปอง
            if (textBox_discount_coupons != null)
                textBox_discount_coupons.Text = discountAmount.ToString("N2", CultureInfo.GetCultureInfo("th-TH"));

            // 3. ยอดรวมสุทธิ
            if (textBox_bath != null)
                textBox_bath.Text = discountedTotal.ToString("N2", CultureInfo.GetCultureInfo("th-TH"));

            // 💡 แสดงโค้ดคูปองที่ถูกใช้แล้ว
            if (textBox_coupon_entry_field != null)
                textBox_coupon_entry_field.Text = GlobalCartManager.AppliedCoupon?.CouponCode ?? "";
        }


        // ==========================================================
        // 3. เมธอดสำหรับสร้าง UI Panel ของสินค้า 1 รายการ (แนวนอน)
        // ==========================================================
        private Panel CreateCartItemPanel(CartItem item)
        {
            // ... existing CreateCartItemPanel logic
            Panel panel = new Panel();
            // 💡 ต้องแก้ปัญหาถ้า flowLayoutPanel_Cart เป็น null (ถ้า Form ยังไม่ถูกสร้าง)
            int panelWidth = flowLayoutPanel_Cart?.Width ?? 1000;

            panel.Size = new Size(panelWidth - 25, 100);
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Margin = new Padding(5);
            panel.Tag = item.ProductID;

            int x = 10;

            // A. PictureBox (รูปภาพ)
            PictureBox picBox = new PictureBox();
            picBox.Size = new Size(80, 80);
            picBox.Location = new Point(x, 10);
            picBox.SizeMode = PictureBoxSizeMode.Zoom;

            string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProductImages", item.PictureFileName);
            if (File.Exists(imagePath))
            {
                // 💡 ใช้ MemoryStream เพื่อป้องกันการ Lock ไฟล์
                try
                {
                    byte[] bytes = File.ReadAllBytes(imagePath);
                    using (MemoryStream ms = new MemoryStream(bytes))
                    {
                        picBox.Image = Image.FromStream(ms);
                    }
                }
                catch (Exception)
                {
                    picBox.Image = null;
                }
            }
            panel.Controls.Add(picBox);

            x += 90;

            // B. ชื่อสินค้า
            Label nameLabel = new Label();
            nameLabel.Text = item.Name;
            nameLabel.Location = new Point(x, 30);
            nameLabel.Font = new Font("Tahoma", 20);
            nameLabel.AutoSize = false;
            nameLabel.Size = new Size(300, 50);
            panel.Controls.Add(nameLabel);

            // C. ราคาต่อชิ้น
            Label priceLabel = new Label();
            priceLabel.Text = $"฿ {item.UnitPrice:N2}";
            priceLabel.Location = new Point(x + 350, 40);
            priceLabel.Font = new Font("Tahoma", 12);
            priceLabel.AutoSize = true;
            panel.Controls.Add(priceLabel);

            // D. จำนวน (TextBox)
            x = 620;
            Label quantityLabel = new Label();
            quantityLabel.Location = new Point(x, 40);
            quantityLabel.AutoSize = true;
            panel.Controls.Add(quantityLabel);

            TextBox qtyTextBox = new TextBox();
            qtyTextBox.Text = item.Quantity.ToString();
            qtyTextBox.Location = new Point(x + 50, 37);
            qtyTextBox.Size = new Size(40, 25);
            qtyTextBox.Tag = item.ProductID; // เก็บ ID
            qtyTextBox.TextChanged += QtyTextBox_TextChanged; // Event สำหรับอัปเดตจำนวน
            panel.Controls.Add(qtyTextBox);

            //ราคารวมย่อย
            Label subtotalValueLabel = new Label();
            subtotalValueLabel.Text = $"฿ {item.Subtotal:N2}";
            subtotalValueLabel.Location = new Point(x + 200, 40);
            subtotalValueLabel.Font = new Font("Tahoma", 12, FontStyle.Bold);
            subtotalValueLabel.AutoSize = true;
            subtotalValueLabel.Tag = "SUBTOTAL"; // Tag สำหรับค้นหาและอัปเดต
            panel.Controls.Add(subtotalValueLabel);

            // F. ปุ่มลบสินค้า
            x = panel.Width - 100;
            Button btnRemove = new Button();
            btnRemove.Text = "ลบ";
            btnRemove.Location = new Point(x, 35);
            btnRemove.Tag = item.ProductID; // เก็บ ID สินค้า
            btnRemove.Click += ButtonRemoveItem_Click;
            panel.Controls.Add(btnRemove);

            return panel;
        }

        // ==========================================================
        // 4. Event Handler: ลบสินค้าออกจากตะกร้า
        // ==========================================================
        private void ButtonRemoveItem_Click(object sender, EventArgs e)
        {
            if (sender is Button button && button.Tag is int productID)
            {
                GlobalCartManager.RemoveProductFromCart(productID);
                MessageBox.Show("ลบสินค้าออกจากตะกร้าแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // รีโหลดรายการใหม่ทั้งหมด
                LoadCartItems();
                // 🟢 อัปเดตส่วนสรุปราคาเมื่อมีการเปลี่ยนแปลง
                UpdateCartSummary();
            }
        }

        // ==========================================================
        // 5. Event Handler: อัปเดตจำนวนสินค้า
        // ==========================================================
        private void QtyTextBox_TextChanged(object sender, EventArgs e)
        {
            if (sender is TextBox textBox && textBox.Tag is int productID)
            {
                // 💡 ปิดการเรียก Event ชั่วคราวเพื่อป้องกัน Loop
                textBox.TextChanged -= QtyTextBox_TextChanged;

                if (int.TryParse(textBox.Text, out int newQuantity))
                {
                    // 1. อัปเดตใน Global Cart Manager (มีการตรวจสอบสต็อกและจำนวนเป็น 0 ภายในเมธอดนี้)
                    bool success = GlobalCartManager.UpdateQuantity(productID, newQuantity);

                    if (!success)
                    {
                        // ถ้าอัปเดตล้มเหลว (เช่น จำนวนเกินสต็อก) ให้คืนค่าเดิม
                        var item = GlobalCartManager.CartItems.FirstOrDefault(i => i.ProductID == productID);
                        if (item != null)
                        {
                            textBox.Text = item.Quantity.ToString();
                        }
                        textBox.TextChanged += QtyTextBox_TextChanged; // เปิด Event กลับ
                        return; // หยุดการทำงาน
                    }

                    // 2. ถ้าจำนวนเปลี่ยนเป็น 0 (ถูกลบ) ให้รีโหลดรายการใหม่
                    if (newQuantity == 0)
                    {
                        LoadCartItems();
                        textBox.TextChanged += QtyTextBox_TextChanged; // เปิด Event กลับ
                        return;
                    }

                    // 3. อัปเดตราคารวมทั้งหมด
                    UpdateTotalDisplay(); // เรียก UpdateTotalDisplay ซึ่งจะเรียก UpdateCartSummary() ต่อ

                    // 4. อัปเดต Subtotal ในรายการปัจจุบัน
                    var itemToUpdate = GlobalCartManager.CartItems.FirstOrDefault(i => i.ProductID == productID);
                    if (itemToUpdate != null && textBox.Parent != null)
                    {
                        // ค้นหา Label ที่มี Tag เป็น "SUBTOTAL" ใน Panel เดียวกัน
                        Label subtotalLabel = textBox.Parent.Controls.OfType<Label>()
                                                     .FirstOrDefault(l => l.Tag != null && l.Tag.ToString() == "SUBTOTAL");

                        if (subtotalLabel != null)
                        {
                            subtotalLabel.Text = $"฿ {itemToUpdate.Subtotal:N2}";
                        }
                    }
                }

                textBox.TextChanged += QtyTextBox_TextChanged; // เปิด Event กลับ
                // ถ้ากรอกค่าที่ไม่ใช่ตัวเลข: ปล่อยให้ระบบแจ้งเตือนหรือคืนค่าเดิม
            }
        }

        // ==========================================================
        // 🟢 NEW: 6. การจัดการคูปอง (ต้องผูกกับปุ่ม/Event ใน Designer)
        // ==========================================================

        /// <summary>
        /// 🟢 Event Handler สำหรับปุ่ม "Apply" หรือการใช้คูปอง (ต้องผูกใน Designer)
        /// </summary>
        private void button_apply_coupon_Click(object sender, EventArgs e)
        {
            if (textBox_coupon_entry_field == null) return;

            string couponCode = textBox_coupon_entry_field.Text.Trim();

            // 1. พยายามใช้คูปอง (GlobalCartManager จะตรวจสอบและแสดง MessageBox เอง)
            GlobalCartManager.ApplyCoupon(couponCode, _currentUserID);

            // 2. อัปเดตสรุปราคา
            UpdateCartSummary();
        }

        // ==========================================================
        // 7. เมธอดนำทาง (Navigation)
        // ==========================================================

        private void button_allitem_Click(object sender, EventArgs e)
        {
            Allitem allitemForm = new Allitem(_currentUserID);
            allitemForm.Show();
            this.Hide();
        }

        private void FroggyBoard1_Click(object sender, EventArgs e)
        {
            Home homeForm = new Home(_currentUserID);
            homeForm.Show();
            this.Hide();
        }

        private void button_account_Click(object sender, EventArgs e)
        {
            Account accountForm = new Account(_currentUserID);
            accountForm.Show();
            this.Hide();
        }

        private void button_contact_Click(object sender, EventArgs e)
        {
            Contact contactForm = new Contact(_currentUserID);
            contactForm.Show();
            this.Hide();
        }

     
        private void button_Pay_Click(object sender, EventArgs e)
        {
            // 1. ตรวจสอบว่ามีสินค้าในตะกร้าหรือไม่ (ถ้าไม่มี ควรแจ้งเตือน)
            if (GlobalCartManager.CartItems.Count == 0)
            {
                MessageBox.Show("กรุณาเลือกสินค้าที่ต้องการซื้อก่อนค่ะ", "ตะกร้าว่างเปล่า", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. ดึงค่าส่วนลดและยอดรวมสุดท้ายจาก GlobalCartManager
            // 🚨 Check 1: ต้องมีการคำนวณส่วนลดก่อน
            decimal discountAmount = GlobalCartManager.CalculateDiscountAmount();
            // 🚨 Check 2: ยอดรวมหลังหักส่วนลด (นี่คือค่าที่ต้องนำไปคำนวณ VAT ต่อ)
            decimal totalToPay = GlobalCartManager.GetDiscountedTotal();

            // 3. สร้างฟอร์ม Pay และส่งค่าสำคัญ
            // 💡 ส่ง UserID, ยอดรวมหลังหักส่วนลด, และ ยอดส่วนลด
            Pay payForm = new Pay(_currentUserID, totalToPay, discountAmount);

            payForm.Show();
            this.Hide();
        }

        // ==========================================================
        // 8. เมธอด TextChanged เดิม (คงไว้เพื่อป้องกันข้อผิดพลาด Designer)
        // ==========================================================
        private void textBox_Total_TextChanged(object sender, EventArgs e) { }
        private void textBox_bath_TextChanged(object sender, EventArgs e) { }
        private void textBox_item2_TextChanged(object sender, EventArgs e) { }
        private void pictureBox4_Click(object sender, EventArgs e) { }
        private void textBox_item1_TextChanged(object sender, EventArgs e) { }
        private void textBox_price_per_piece_TextChanged(object sender, EventArgs e) { }
        private void textBox_discount_coupons_TextChanged(object sender, EventArgs e) { }
        private void textBox_coupon_entry_field_TextChanged(object sender, EventArgs e)
        {
            // 💡 การหน่วงเวลา (Debounce) เล็กน้อยเพื่อไม่ให้เรียก DB บ่อยเกินไปขณะที่ผู้ใช้กำลังพิมพ์
            // เนื่องจากเราไม่สามารถใช้ Timer ได้ง่ายๆ ใน Event นี้ เราจะเรียกใช้เมธอด Apply เลย

            // 1. ตรวจสอบว่าช่องว่างหรือไม่ (ถ้าว่างถือเป็นการยกเลิกคูปอง)
            string couponCode = textBox_coupon_entry_field.Text.Trim();

            // 2. ถ้าช่องว่าง หรือยาวพอที่จะเป็นรหัสคูปอง
            if (string.IsNullOrWhiteSpace(couponCode) || couponCode.Length >= 4) // สมมติรหัสคูปองยาวอย่างน้อย 4 ตัว
            {
                // 🚨 เรียกตรรกะการ Apply คูปองทันที (เหมือนกดปุ่ม Apply)
                // GlobalCartManager จะจัดการการตรวจสอบและแสดง MessageBox เอง
                GlobalCartManager.ApplyCoupon(couponCode, _currentUserID);

                // 3. อัปเดตส่วนสรุปราคาเพื่อให้แสดงส่วนลดใหม่ทันที
                UpdateCartSummary();
            }
        }
        private void textBox_total_number_products_TextChanged(object sender, EventArgs e) { }

        private void button_c_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel_Cart_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            Account accountForm = new Account(_currentUserID); // <--- ส่ง UserID!
            accountForm.Show();
            this.Hide();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            // 1. สร้าง Instance ของฟอร์ม Coupon พร้อมส่ง UserID
            Coupon couponForm = new Coupon(_currentUserID);
            // 2. แสดงฟอร์ม Coupon และซ่อนฟอร์มปัจจุบัน (Account)
            couponForm.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            // นำทางไป Address
            Address addressForm = new Address(_currentUserID); // 💡 ส่ง _currentUserID
            addressForm.Show();
            this.Hide();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            Contact contactForm = new Contact(_currentUserID);
            contactForm.Show();
            this.Hide();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Close();
        }

        private void button_account_Click_1(object sender, EventArgs e)
        {
            Account accountForm = new Account(_currentUserID); // <--- ส่ง UserID!
            accountForm.Show();
            this.Hide();
        }

        private void FroggyBoard1_Click_1(object sender, EventArgs e)
        {
            Home homeForm = new Home(_currentUserID);
            homeForm.Show();
            this.Hide();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Orderhistory orderForm = new Orderhistory(_currentUserID);
            orderForm.Show();
            this.Hide();
        }
    }
}