using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
// 🟢 ต้องเพิ่ม System.IO เพื่อการทำงานกับไฟล์ (เผื่อใช้ในอนาคต)
using System.IO;
using System.Globalization; // 🟢 เพิ่ม: สำหรับ CultureInfo.InvariantCulture

namespace FroggyBoard
{
    public partial class AdminCoupon : Form
    {
        // 🟢 1. ตัวแปรสำหรับเก็บ Path ของแบนเนอร์แต่ละภาพที่ถูกเลือกมาแล้ว
        private string banner1Path = string.Empty;
        private string banner2Path = string.Empty;
        private string banner3Path = string.Empty;
        private string banner4Path = string.Empty;

        // 🟢 NEW: ตัวแปรสำหรับเก็บ Path แบนเนอร์คูปอง
        private string couponBannerPath = string.Empty;

        // 💡 ลบ mockImagePaths และ selectedBannerOrder ออก เพราะเราจะใช้ Path จริงแทน

        public AdminCoupon()
        {
            InitializeComponent();
            // 🟢 กำหนดค่าเริ่มต้นของ DateTimePicker สำหรับวันหมดอายุคูปอง (ถ้ามี Control ชื่อ dateTimePicker_Expiry)
            // สมมติว่าใช้ dateTimePicker1 สำหรับคูปอง
            dateTimePicker1.Value = DateTime.Now.AddDays(7).Date;
            dateTimePicker1.MinDate = DateTime.Now.Date;
        }

        // 🟢 2. เมธอดช่วยในการเปิด OpenFileDialog และแสดงภาพใน PictureBox
        private void SelectAndDisplayBanner(ref string bannerPath, PictureBox pictureBox)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            // กำหนด Filter ให้เลือกได้เฉพาะไฟล์รูปภาพ
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // เก็บ Path ที่ผู้ใช้เลือก
                bannerPath = openFileDialog.FileName;

                try
                {
                    // แสดงภาพใน PictureBox นั้นทันที
                    if (pictureBox.Image != null)
                    {
                        pictureBox.Image.Dispose();
                    }
                    // โหลดภาพใหม่
                    // 💡 ใช้ MemoryStream เพื่อป้องกันการ Lock ไฟล์
                    using (var stream = new FileStream(bannerPath, FileMode.Open, FileAccess.Read))
                    {
                        pictureBox.Image = Image.FromStream(stream);
                    }
                    pictureBox.SizeMode = PictureBoxSizeMode.StretchImage; // ปรับให้ภาพเต็ม PictureBox

                    MessageBox.Show($"ภาพแบนเนอร์ถูกเลือกจาก: {bannerPath}\nกรุณากด 'บันทึก' เพื่อใช้งาน",
                                    "อัปโหลดสำเร็จ",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ไม่สามารถโหลดรูปภาพได้: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ==========================================================
        // 📦 ส่วนที่ 1: การจัดการคูปอง (NEW LOGIC)
        // ==========================================================

        /// <summary>
        /// 🟢 NEW: Event Handler สำหรับปุ่มเลือกรูปภาพแบนเนอร์คูปอง
        /// </summary>
        private void button_select_coupon_banner_Click(object sender, EventArgs e)
        {
            // 🚨 สมมติว่า PictureBox สำหรับคูปองชื่อ pictureBox_coupon_banner
            //    คุณสามารถใช้ PictureBox ที่คุณกำหนดไว้ เช่น ถ้าใช้ pictureBox3
            PictureBox couponPictureBox = this.Controls.Find("pictureBox_coupon_banner", true).FirstOrDefault() as PictureBox;
            if (couponPictureBox != null)
            {
                SelectAndDisplayBanner(ref couponBannerPath, couponPictureBox);
            }
        }

        /// <summary>
        /// 🟢 NEW PRIMARY ACTION: Event Handler สำหรับปุ่มบันทึกคูปอง (button2)
        /// </summary>
        private void button2_Click(object sender, EventArgs e)
        {
            // เรียกเมธอดที่ใช้จริง (ตามชื่อในโค้ดเดิม)
            button2_Click_1(sender, e);
        }

        /// <summary>
        /// 🟢 UPDATED: เมธอดสำหรับบันทึกคูปองใหม่ (ใช้ชื่อ button2_Click_1)
        /// </summary>
        private void button2_Click_1(object sender, EventArgs e)
        {
            // 🚨 1. ดึงข้อมูลที่สำคัญจาก Controls (ต้องมีการเพิ่ม Controls เหล่านี้ใน Designer)
            string couponCode = textBox_code.Text.Trim().ToUpper();
            string description = textBox_Code_description.Text.Trim();

            // --- ค้นหา Controls ที่ใช้ในการคำนวณและเงื่อนไข ---
            // 💡 แก้ไข: ใช้ชื่อ 'textBox3' สำหรับมูลค่าส่วนลดตามการคาดการณ์จากเมธอด textBox3_TextChanged
            TextBox textBox_Discount_Value = this.Controls.Find("textBox3", true).FirstOrDefault() as TextBox;

            ComboBox comboBox_Discount_Type = this.Controls.Find("comboBox_Discount_Type", true).FirstOrDefault() as ComboBox;
            TextBox textBox_Usage_Limit = this.Controls.Find("textBox_Usage_Limit", true).FirstOrDefault() as TextBox;
            TextBox textBox_Max_Uses_Per_User = this.Controls.Find("textBox_Max_Uses_Per_User", true).FirstOrDefault() as TextBox;
            TextBox textBox_Min_Order_Amount = this.Controls.Find("textBox_Min_Order_Amount", true).FirstOrDefault() as TextBox;

            CheckBox checkBox1time = this.Controls.Find("checkBox1time", true).FirstOrDefault() as CheckBox;
            CheckBox checkBox2time = this.Controls.Find("checkBox2time", true).FirstOrDefault() as CheckBox;
            CheckBox checkBoxLifetime = this.Controls.Find("checkBoxLifetime", true).FirstOrDefault() as CheckBox;
            // -------------------------------------------------------------------------


            // 💡 การตรวจสอบค่าพื้นฐาน
            if (string.IsNullOrWhiteSpace(couponCode) || string.IsNullOrWhiteSpace(description))
            {
                MessageBox.Show("กรุณากรอกรหัสคูปองและคำอธิบายให้ครบถ้วน", "ข้อมูลไม่ครบถ้วน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 🚨 2. ตรวจสอบมูลค่าส่วนลด (บังคับต้องมีและ > 0)
            decimal discountValue;
            // 🟢 แก้ไข: ใช้ CultureInfo.InvariantCulture เพื่อรองรับเครื่องหมายจุดทศนิยม (.) เสมอ
            if (textBox_Discount_Value == null ||
                !decimal.TryParse(textBox_Discount_Value.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out discountValue) ||
                discountValue <= 0)
            {
                MessageBox.Show("กรุณาระบุมูลค่าส่วนลดที่ถูกต้อง (ตัวเลข > 0)", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 💡 ประเภทส่วนลด (สมมติว่า ComboBox มีอยู่)
            string discountType = (comboBox_Discount_Type != null && comboBox_Discount_Type.SelectedItem != null)
                                ? comboBox_Discount_Type.SelectedItem.ToString().ToUpper() : "FIXED";

            if (discountType != "PERCENT" && discountType != "FIXED")
            {
                MessageBox.Show("ประเภทส่วนลดไม่ถูกต้อง ต้องเป็น 'PERCENT' หรือ 'FIXED'", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ค่าตัวเลขอื่นๆ (ใช้ 0 ถ้าแปลงไม่ได้)
            int usageLimit = (textBox_Usage_Limit != null && int.TryParse(textBox_Usage_Limit.Text, out int tempLimit) && tempLimit >= 0) ? tempLimit : 0;
            // 🟢 แก้ไข: ใช้ CultureInfo.InvariantCulture สำหรับ minOrderAmount ด้วย
            decimal minOrderAmount = (textBox_Min_Order_Amount != null && decimal.TryParse(textBox_Min_Order_Amount.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal tempMin) && tempMin >= 0m) ? tempMin : 0m;


            // ==========================================================
            // 🟢 LOGIC: การกำหนดเงื่อนไขตาม CheckBox
            // ==========================================================

            // 1. Max Uses Per User (5. ใช้งาน 1 ครั้งต่อคน, 6. ใช้งาน 2 ครั้งต่อคน)
            int maxUsesPerUser = 0;
            if (checkBox1time != null && checkBox1time.Checked)
            {
                maxUsesPerUser = 1;
            }
            else if (checkBox2time != null && checkBox2time.Checked)
            {
                maxUsesPerUser = 2;
            }

            // 2. Expiry Date (7. คูปองหมดอายุตามเวลา)
            DateTime expiryDate;
            // 💡 หากติ๊ก "จนกว่าจะหมดอายุ" (checkBoxLifetime) 
            if (checkBoxLifetime != null && checkBoxLifetime.Checked)
            {
                expiryDate = DateTime.MaxValue;
            }
            else
            {
                expiryDate = dateTimePicker1.Value.Date;
            }

            // ==========================================================


            // 🚨 3. สร้าง Coupon Model
            Coupon newCoupon = new Coupon
            {
                CouponCode = couponCode,
                Description = description,
                DiscountValue = discountValue,
                DiscountType = discountType,
                ExpiryDate = expiryDate,
                UsageLimit = usageLimit,
                UsedCount = 0,
                MaxUsesPerUser = maxUsesPerUser,
                MinOrderAmount = minOrderAmount,
                BannerImage = couponBannerPath,
                IsActive = true
            };

            // 🚨 4. บันทึกเข้าฐานข้อมูล
            if (DatabaseHelper.AddCoupon(newCoupon))
            {
                MessageBox.Show($"บันทึกคูปอง '{couponCode}' สำเร็จแล้ว!", "บันทึกสำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 💡 5. เคลียร์ Form
                textBox_code.Clear();
                textBox_Code_description.Clear();
                if (textBox_Discount_Value != null) textBox_Discount_Value.Clear();
                if (textBox_Usage_Limit != null) textBox_Usage_Limit.Clear();
                // เคลียร์ PictureBox ของแบนเนอร์คูปอง
                PictureBox couponPictureBox = this.Controls.Find("pictureBox_coupon_banner", true).FirstOrDefault() as PictureBox;
                if (couponPictureBox != null)
                {
                    couponPictureBox.Image?.Dispose();
                    couponPictureBox.Image = null;
                }
                couponBannerPath = string.Empty;

            }
            // ถ้าบันทึกล้มเหลว เมธอด AddCoupon จะแสดง MessageBox เอง (เช่น รหัสคูปองซ้ำ)
        }

        // ==========================================================
        // 📦 ส่วนที่ 2: การจัดการแบนเนอร์หน้า Home (EXISTING LOGIC)
        // ==========================================================

        // 🟢 3. อัปเดต Event Click ของแต่ละ Banner เพื่อเรียกใช้ SelectAndDisplayBanner()
        private void pictureBox_banner1_Click(object sender, EventArgs e)
        {
            SelectAndDisplayBanner(ref banner1Path, pictureBox_banner1);
        }

        private void pictureBox_banner2_Click(object sender, EventArgs e)
        {
            SelectAndDisplayBanner(ref banner2Path, pictureBox_banner2);
        }

        private void pictureBox_banner3_Click(object sender, EventArgs e)
        {
            SelectAndDisplayBanner(ref banner3Path, pictureBox_banner3);
        }

        private void pictureBox_banner4_Click(object sender, EventArgs e)
        {
            SelectAndDisplayBanner(ref banner4Path, pictureBox_banner4);
        }

        /// <summary>
        /// 🟢 PRIMARY ACTION: Event Handler สำหรับปุ่มบันทึก Banner (button1)
        /// </summary>
        private void button1_Click(object sender, EventArgs e)
        {
            // ตรวจสอบว่ามี Path ของแบนเนอร์ครบทั้ง 4 ช่องหรือไม่
            if (string.IsNullOrWhiteSpace(banner1Path) || string.IsNullOrWhiteSpace(banner2Path) ||
                string.IsNullOrWhiteSpace(banner3Path) || string.IsNullOrWhiteSpace(banner4Path))
            {
                MessageBox.Show("กรุณาเลือกภาพแบนเนอร์ให้ครบทั้ง 4 ช่องก่อนทำการบันทึก", "ข้อมูลไม่ครบถ้วน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // สร้าง List ของ Path ตามลำดับ 1 ถึง 4
            List<string> finalBannerPaths = new List<string>
            {
                banner1Path,
                banner2Path,
                banner3Path,
                banner4Path
            };

            // 🟢 โค้ดที่ได้รับการแก้ไข: บันทึก Path ทั้ง 4 ลงฐานข้อมูลในครั้งเดียว
            if (DatabaseHelper.UpdateAllBannerPaths(finalBannerPaths))
            {
                // GlobalBannerManager.SetBanners(finalBannerPaths); // Commented out as GlobalBannerManager is undefined

                MessageBox.Show("ชุดแบนเนอร์ใหม่ถูกบันทึกในฐานข้อมูลและพร้อมใช้งานที่หน้า Home แล้ว!",
                                "บันทึกสำเร็จ",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("เกิดข้อผิดพลาดในการบันทึกข้อมูลแบนเนอร์ลงฐานข้อมูล!",
                               "บันทึกไม่สำเร็จ",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // ==========================================================
        // 🛑 ส่วนที่ 3: เมธอดเดิม (คงไว้)
        // ==========================================================

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            // (เมธอดเดิม)
        }

        private void textBox_code_TextChanged(object sender, EventArgs e)
        {
            // (เมธอดเดิม)
        }

        private void textBox_Code_description_TextChanged(object sender, EventArgs e)
        {
            // (เมธอดเดิม)
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            // (เมธอดเดิม)
        }

        private void checkBox1time_CheckedChanged(object sender, EventArgs e)
        {
            // (เมธอดเดิม)
        }

        private void checkBox2time_CheckedChanged(object sender, EventArgs e)
        {
            // (เมธอดเดิม)
        }

        private void checkBoxLifetime_CheckedChanged(object sender, EventArgs e)
        {
            // (เมธอดเดิม)
        }

        private void button_Edit_product5_Click(object sender, EventArgs e)
        {
            // แสดงข้อความเตือนแทนการเปิดหน้าใหม่
            MessageBox.Show(
                "กรุณาเลือกสินค้าที่ต้องการแก้ไขจากหน้าคลังสินค้าก่อน (AdminWarehouse)", // ข้อความหลัก
                "ไม่สามารถเข้าถึงได้โดยตรง", // ชื่อ Title
                MessageBoxButtons.OK, // ปุ่มที่แสดง
                MessageBoxIcon.Information // ไอคอน
            );
            // ไม่มีการเรียก .Show() หรือ .Hide() จึงทำให้ฟอร์ม AdminTotal อยู่หน้าเดิม
        }

        private void button_Sales5_Click(object sender, EventArgs e)
        {
            AdminTotal totalForm = new AdminTotal();
            totalForm.Show();
            this.Hide();
        }

        private void button_warehouse5_Click(object sender, EventArgs e)
        {
            AdminWarehouse warehouseForm = new AdminWarehouse();
            warehouseForm.Show();
            this.Hide();
        }

        private void button_Product_delivery5_Click(object sender, EventArgs e)
        {
            AdminProductdelivery deliveryForm = new AdminProductdelivery();
            deliveryForm.Show();
            this.Hide();
        }

        private void button_Add_products5_Click(object sender, EventArgs e)
        {
            AdminAdditem additemForm = new AdminAdditem();
            additemForm.Show();
            this.Hide();
        }

        private void button_coupon5_Click(object sender, EventArgs e)
        {
            // (เมธอดเดิม - อยู่ที่หน้า AdminCoupon อยู่แล้ว)
        }

        private void button_Logout5_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Close();
        }

        private void AdminCoupon_Load(object sender, EventArgs e)
        {
            // (เมธอดเดิม)
        }

        private void FroggyBoard1_Click(object sender, EventArgs e)
        {
            // (เมธอดเดิม)
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }
    }
}