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
using System.Globalization; // 🟢 คงไว้/เพิ่มเพื่อให้การจัดรูปแบบตัวเลข (N0) ทำงานถูกต้อง

namespace FroggyBoard
{
    public partial class Coupon : Form
    {
        private int _currentUserID;

        // 🟢 Constructor ที่รับ UserID
        public Coupon(int userId)
        {
            InitializeComponent();
            _currentUserID = userId;
            this.Load += new EventHandler(this.Coupon_Load);
        }

        // Constructor เดิม (คงไว้)
        public Coupon()
        {
            InitializeComponent();
            this.Load += new EventHandler(this.Coupon_Load);
        }

        // 🟢 NEW: Event Load
        private void Coupon_Load(object sender, EventArgs e)
        {
            // 🟢 เรียกเมธอดดึงคูปองเมื่อฟอร์มโหลด
            LoadAvailableCoupons();
        }

        // ==========================================================
        // 1. เมธอดหลัก: โหลดและแสดงรายการคูปอง (คูปองที่หมดอายุจะถูกกรองใน DatabaseHelper)
        // ==========================================================
        private void LoadAvailableCoupons()
        {
            // 🚨 ต้องแน่ใจว่ามี FlowLayoutPanel ชื่อ flowLayoutPanel_Coupons (หรือ flowLayoutPanel1 ตามที่ระบุ)
            // 💡 เราจะใช้ flowLayoutPanel1 ตามที่ถามในคำขอ
            FlowLayoutPanel couponPanel = this.Controls.Find("flowLayoutPanel1", true).FirstOrDefault() as FlowLayoutPanel;

            if (couponPanel == null)
            {
                // ถ้าหา flowLayoutPanel1 ไม่เจอ ให้ลองหา flowLayoutPanel_Coupons (สำรอง)
                couponPanel = this.Controls.Find("flowLayoutPanel_Coupons", true).FirstOrDefault() as FlowLayoutPanel;
                if (couponPanel == null)
                {
                    MessageBox.Show("กรุณาเพิ่ม FlowLayoutPanel ชื่อ 'flowLayoutPanel1' หรือ 'flowLayoutPanel_Coupons' ใน Designer", "ข้อผิดพลาด UI", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            couponPanel.Controls.Clear();
            // 🟢 ดึงเฉพาะคูปองที่ยังใช้งานได้ (ไม่หมดอายุและไม่เกินลิมิต) จาก DB
            List<Coupon> activeCoupons = DatabaseHelper.GetActiveCoupons(); //

            if (activeCoupons.Count == 0)
            {
                Label emptyLabel = new Label
                {
                    Text = "ขณะนี้ไม่มีคูปองส่วนลดที่ใช้งานได้",
                    AutoSize = true,
                    Font = new Font("Tahoma", 14),
                    Padding = new Padding(20),
                    ForeColor = Color.DarkGray
                };
                couponPanel.Controls.Add(emptyLabel);
                return;
            }

            foreach (var coupon in activeCoupons)
            {
                Panel couponCard = CreateCouponCard(coupon);
                couponPanel.Controls.Add(couponCard);
            }
        }

        // ==========================================================
        // 2. เมธอดสร้าง Card คูปอง
        // ==========================================================
        private Panel CreateCouponCard(Coupon coupon)
        {
            Panel card = new Panel
            {
                Width = 400,
                Height = 150,
                Margin = new Padding(10),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.WhiteSmoke,
                Tag = coupon.CouponCode
            };

            // 1. PictureBox (Banner/Icon)
            // 💡 โค้ดเดิม LoadImage(coupon.BannerImage) จะต้องหาไฟล์ Path ตามที่บันทึก
            PictureBox banner = new PictureBox
            {
                Width = 100,
                Height = 100,
                SizeMode = PictureBoxSizeMode.Zoom,
                Location = new Point(10, 25),
                Image = LoadImage(coupon.BannerImage)
            };
            card.Controls.Add(banner);

            // 2. Code (โค้ดคูปอง)
            Label codeLabel = new Label
            {
                Text = coupon.CouponCode,
                Location = new Point(120, 15),
                Font = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = Color.Red,
                AutoSize = true
            };
            card.Controls.Add(codeLabel);

            // 3. Description (คำอธิบายส่วนลด)
            string discountText = coupon.DiscountType == "PERCENT"
                                  ? $"{coupon.DiscountValue * 100:N0}% ส่วนลด"
                                  : $"ส่วนลด {coupon.DiscountValue:N0} บาท";

            // 💡 MinOrderAmount ถูกดึงมาจาก DB แล้ว
            Label descLabel = new Label
            {
                Text = $"{discountText} | ขั้นต่ำ {coupon.MinOrderAmount:N0} บาท",
                Location = new Point(120, 45),
                Font = new Font("Tahoma", 11),
                MaximumSize = new Size(270, 0),
                AutoSize = true
            };
            card.Controls.Add(descLabel);

            // 4. Expiry Date (วันหมดอายุ)
            // 💡 DateTime.MaxValue ถูกใช้แทน NULL ใน DB
            string expiryText = coupon.ExpiryDate == DateTime.MaxValue
                                ? "ไม่หมดอายุ"
                                : $"หมดอายุ: {coupon.ExpiryDate:dd/MM/yyyy}";

            Label expiryLabel = new Label
            {
                Text = expiryText,
                Location = new Point(120, 75),
                Font = new Font("Tahoma", 9),
                ForeColor = Color.Gray,
                AutoSize = true
            };
            card.Controls.Add(expiryLabel);

            // 5. Copy Button
            Button copyButton = new Button
            {
                Text = "คัดลอกรหัส",
                Width = 120,
                Height = 35,
                Location = new Point(120, 105),
                BackColor = Color.ForestGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Tag = coupon.CouponCode
            };
            copyButton.Click += CopyButton_Click;
            card.Controls.Add(copyButton);

            return card;
        }

        // ==========================================================
        // 3. เมธอดสำหรับโหลดรูปภาพ
        // ==========================================================
        private Image LoadImage(string imagePath)
        {
            if (string.IsNullOrEmpty(imagePath) || !File.Exists(imagePath))
            {
                return new Bitmap(1, 1);
            }
            try
            {
                byte[] bytes = File.ReadAllBytes(imagePath);
                using (MemoryStream ms = new MemoryStream(bytes))
                {
                    return Image.FromStream(ms);
                }
            }
            catch
            {
                return new Bitmap(1, 1);
            }
        }

        // ==========================================================
        // 4. Event Handler: คัดลอกรหัสคูปอง
        // ==========================================================
        private void CopyButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string couponCode = btn.Tag as string;

            if (!string.IsNullOrEmpty(couponCode))
            {
                Clipboard.SetText(couponCode);
                MessageBox.Show($"คัดลอกรหัสคูปอง '{couponCode}' แล้ว คุณสามารถนำไปกรอกในหน้าตะกร้าสินค้าได้ทันที", "คัดลอกสำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ==========================================================
        // 5. เมธอด Navigation (อัปเดตเพื่อส่ง UserID)
        // ==========================================================

        // 🟢 NEW: button11_Click - ปุ่มคูปองส่วนลด (อยู่ในตัวเอง ไม่ต้องทำอะไร)
        private void button11_Click(object sender, EventArgs e)
        {
            // อยู่ที่หน้านี้แล้ว ไม่ต้องทำอะไร
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Account accountForm = new Account(_currentUserID);
            accountForm.Show();
            this.Hide();
        }

        // 🟢 NEW: button10_Click - ปุ่มประวัติการสั่งซื้อ
        private void button10_Click(object sender, EventArgs e)
        {
            // 💡 เราสมมติว่าคุณมีฟอร์ม Orderhistory
            Orderhistory orderForm = new Orderhistory(_currentUserID);
            orderForm.Show();
            this.Hide();
        }

        // 🟢 NEW: button16_Click - ปุ่มออกจากระบบ
        private void button16_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Close();
        }

        // 🟢 NEW: button15_Click - ปุ่มเครดิตผู้จัดทำ (Contact)
        private void button15_Click(object sender, EventArgs e)
        {
            Contact contactForm = new Contact(_currentUserID);
            contactForm.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            // นำทางไป Address
            Address addressForm = new Address(_currentUserID);
            addressForm.Show();
            this.Hide();
        }

        private void button_account_Click(object sender, EventArgs e)
        {
            Account accountForm = new Account(_currentUserID);
            accountForm.Show();
            this.Hide();
        }

        private void button_allitem_Click(object sender, EventArgs e)
        {
            Allitem allitemForm = new Allitem(_currentUserID);
            allitemForm.Show();
            this.Hide();
        }

        private void button_s_Click(object sender, EventArgs e)
        {
            // นำทางไป Home (สมมติว่าเป็นปุ่ม Search/Home)
            Home homeForm = new Home(_currentUserID);
            homeForm.Show();
            this.Hide();
        }

        private void button_c_Click(object sender, EventArgs e)
        {
            CartWin cartForm = new CartWin(_currentUserID);
            cartForm.Show();
            this.Hide();
        }


        private void button9_Click(object sender, EventArgs e)
        {
            // นำทางไป CartWin (ซ้ำซ้อนกับ button_c_Click แต่คงไว้)
            CartWin cartForm = new CartWin(_currentUserID);
            cartForm.Show();
            this.Hide();
        }

        private void FroggyBoard1_Click(object sender, EventArgs e)
        {
            // 1. สร้าง Instance ของฟอร์ม Home พร้อมส่ง UserID (ต้องแน่ใจว่า Home มี Constructor Home(int))
            Home homeForm = new Home(_currentUserID);
            homeForm.Show();
            this.Hide();
        }

        private void button16_Click_1(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Close();
        }

        private void button_allitem_Click_1(object sender, EventArgs e)
        {
            Allitem allitemForm = new Allitem(_currentUserID);
            allitemForm.Show();
            this.Hide();
        }

        private void button10_Click_1(object sender, EventArgs e)
        {
            Orderhistory orderForm = new Orderhistory(_currentUserID);
            orderForm.Show();
            this.Hide();
        }

        private void button15_Click_1(object sender, EventArgs e)
        {
            Contact contactForm = new Contact(_currentUserID);
            contactForm.Show();
            this.Hide();
        }

        private void button_c_Click_1(object sender, EventArgs e)
        {
            CartWin cartForm = new CartWin(_currentUserID);
            cartForm.Show();
            this.Hide();
        }
    }
}