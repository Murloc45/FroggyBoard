using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FroggyBoard
{
    public partial class Address : Form
    {
        private int _currentUserID;
        // 1. 🟢 ฟิลด์สำหรับเก็บ AddressID ของที่อยู่ปัจจุบัน (สำคัญสำหรับการอัปเดต)
        private int _currentAddressID = 0;

        public Address(int userId)
        {
            InitializeComponent();
            _currentUserID = userId;
            // 💡 ตั้งค่าเริ่มต้นเมื่อสร้างฟอร์ม
            this.Load += new EventHandler(this.Address_Load);
            SetControlsReadOnly(true);
        }

        public Address()
        {
            InitializeComponent();
            // 💡 ตั้งค่าเริ่มต้นเมื่อสร้างฟอร์ม
            this.Load += new EventHandler(this.Address_Load);
            SetControlsReadOnly(true);
        }

        // =========================================================
        // 2. 🟢 เมธอดสำหรับดึงข้อมูลที่อยู่จากฐานข้อมูล (READ)
        // =========================================================
        private void LoadAddressData()
        {
            if (_currentUserID <= 0)
            {
                MessageBox.Show("ไม่พบ User ID! กรุณาล็อกอินใหม่", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ShippingAddress address = DatabaseHelper.GetShippingAddressByUserID(_currentUserID);

            if (address != null)
            {
                // กำหนดค่าลงใน Controls
                _currentAddressID = address.AddressID; // 💡 เก็บ AddressID ไว้ใช้ในปุ่ม Save
                textBox_nameaddress2.Text = address.AddressLine;
                textBox_Fconsignee2.Text = address.RecipientFirstName;
                textBox_Lconsignee2.Text = address.RecipientLastName;
                textBox_Phone2.Text = address.PhoneNumber;
                textBox_province2.Text = address.Province;
                textBox_city2.Text = address.City;
                textBox_district2.Text = address.District;
                textBox_zipcode2.Text = address.ZipCode;
            }
            else
            {
                // ถ้าไม่พบที่อยู่
                _currentAddressID = 0;
                // 💡 เคลียร์ข้อมูลเก่า
                textBox_nameaddress2.Text = "";
                textBox_Fconsignee2.Text = "";
                textBox_Lconsignee2.Text = "";
                textBox_Phone2.Text = "";
                textBox_province2.Text = "";
                textBox_city2.Text = "";
                textBox_district2.Text = "";
                textBox_zipcode2.Text = "";
                SetControlsReadOnly(false); // 🚨 ให้ผู้ใช้กรอกได้ทันที
                MessageBox.Show("ไม่พบข้อมูลที่อยู่จัดส่ง กรุณาใช้ปุ่มแก้ไขและบันทึก เพื่อกรอกที่อยู่ใหม่", "ข้อมูลไม่สมบูรณ์", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // =========================================================
        // 3. 🟢 เมธอดตัวช่วยสำหรับตั้งค่า ReadOnly/Enabled
        // =========================================================
        private void SetControlsReadOnly(bool isReadOnly)
        {
            // ตั้งค่า ReadOnly ของ TextBoxes
            textBox_nameaddress2.ReadOnly = isReadOnly;
            textBox_province2.ReadOnly = isReadOnly;
            textBox_city2.ReadOnly = isReadOnly;
            textBox_district2.ReadOnly = isReadOnly;
            textBox_zipcode2.ReadOnly = isReadOnly;
            textBox_Fconsignee2.ReadOnly = isReadOnly;
            textBox_Lconsignee2.ReadOnly = isReadOnly;
            textBox_Phone2.ReadOnly = isReadOnly;

            // ควบคุมปุ่ม: Edit จะแสดงเมื่อ ReadOnly=true, Save จะแสดงเมื่อ ReadOnly=false
            button_edit.Visible = isReadOnly;
            button_save.Visible = !isReadOnly;
        }

        // =========================================================
        // 4. 🟢 Event Handlers
        // =========================================================

        private void Address_Load(object sender, EventArgs e)
        {
            LoadAddressData(); // 🟢 ดึงข้อมูลที่อยู่มาแสดง
        }

        private void button_edit_Click(object sender, EventArgs e)
        {
            SetControlsReadOnly(false); // 🟢 เมื่อกด Edit: อนุญาตให้แก้ไข
        }

        private void button_save_Click(object sender, EventArgs e)
        {
            // 💡 ถ้า _currentAddressID เป็น 0 หมายความว่าต้องมีการ INSERT แทน UPDATE
            // แต่เนื่องจากคุณใช้การ Update ผมจะอนุญาตให้ Update เฉพาะกรณีที่มี AddressID อยู่แล้ว
            if (_currentAddressID <= 0)
            {
                MessageBox.Show("ไม่สามารถบันทึกได้: ไม่พบ Address ID. กรุณาลองกรอกที่อยู่ผ่านหน้าสมัครสมาชิก (SignupAddress) เพื่อให้มีข้อมูลเริ่มต้นก่อน", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 🟢 สร้างวัตถุ ShippingAddress จากค่าใน Textbox
            ShippingAddress updatedAddress = new ShippingAddress
            {
                AddressID = _currentAddressID,
                AddressLine = textBox_nameaddress2.Text.Trim(),
                RecipientFirstName = textBox_Fconsignee2.Text.Trim(),
                RecipientLastName = textBox_Lconsignee2.Text.Trim(),
                PhoneNumber = textBox_Phone2.Text.Trim(),
                Province = textBox_province2.Text.Trim(),
                City = textBox_city2.Text.Trim(),
                District = textBox_district2.Text.Trim(),
                ZipCode = textBox_zipcode2.Text.Trim(),
                UserID = _currentUserID
            };

            // 🟢 ตรวจสอบข้อมูลเบื้องต้น
            if (string.IsNullOrWhiteSpace(updatedAddress.AddressLine) || string.IsNullOrWhiteSpace(updatedAddress.ZipCode))
            {
                MessageBox.Show("กรุณากรอกที่อยู่และรหัสไปรษณีย์ให้ครบถ้วน", "ข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 🟢 เรียกใช้ฟังก์ชัน UpdateShippingAddress
            if (DatabaseHelper.UpdateShippingAddress(updatedAddress))
            {
                MessageBox.Show("บันทึกที่อยู่เรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SetControlsReadOnly(true); // กลับไปโหมดดูอย่างเดียว
                LoadAddressData(); // โหลดข้อมูลที่บันทึกแล้วกลับมาแสดงอีกครั้ง
            }
            else
            {
                MessageBox.Show("เกิดข้อผิดพลาดในการบันทึกข้อมูล กรุณาลองใหม่", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // -------------------------------------------------------------------
        // Navigation Methods (จากโค้ดเดิมที่แก้ไขการส่ง UserID แล้ว)
        // -------------------------------------------------------------------
        private void pictureBox_address_Click(object sender, EventArgs e)
        {
            Home homeForm = new Home(_currentUserID);
            homeForm.Show();
            this.Hide();
        }

        private void button_allitem_Click(object sender, EventArgs e)
        {
            Allitem allitemForm = new Allitem(_currentUserID);
            allitemForm.Show();
            this.Hide();
        }

        private void button_context_Click(object sender, EventArgs e)
        {
            Contact contactForm = new Contact(_currentUserID);
            contactForm.Show();
            this.Hide();
        }

        // -------------------------------------------------------------------
        // TextChanged Methods (คงเดิม)
        // -------------------------------------------------------------------
        private void textBox_nameaddress2_TextChanged(object sender, EventArgs e) { }
        private void textBox_province2_TextChanged(object sender, EventArgs e) { }
        private void textBox_city2_TextChanged(object sender, EventArgs e) { }
        private void textBox_district2_TextChanged(object sender, EventArgs e) { }
        private void textBox_zipcode2_TextChanged(object sender, EventArgs e) { }
        private void textBox_Fconsignee2_TextChanged(object sender, EventArgs e) { }
        private void textBox_Lconsignee2_TextChanged(object sender, EventArgs e) { }
        private void textBox_Phone2_TextChanged(object sender, EventArgs e) { }
        private void textBox_nameaddress1_TextChanged(object sender, EventArgs e) { }

        private void FroggyBoard1_Click(object sender, EventArgs e)
        {
            Home homeForm = new Home(_currentUserID);
            homeForm.Show();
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

        private void button_account_Click(object sender, EventArgs e)
        {
            Account accountForm = new Account(_currentUserID); // <--- ส่ง UserID!
            accountForm.Show();
            this.Hide();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            // 1. สร้าง Instance ของฟอร์ม CartWin พร้อมส่ง UserID
            CartWin cartForm = new CartWin(_currentUserID);

            // 2. แสดงฟอร์ม CartWin
            cartForm.Show();

            // 3. ซ่อนฟอร์ม Home
            this.Hide();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Close();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Orderhistory orderForm = new Orderhistory(_currentUserID);
            orderForm.Show();
            this.Hide();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            Contact contactForm = new Contact(_currentUserID);
            contactForm.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Account accountForm = new Account(_currentUserID); // <--- ส่ง UserID!
            accountForm.Show();
            this.Hide();
        }

        private void button_c_Click(object sender, EventArgs e)
        {
            CartWin cartForm = new CartWin(_currentUserID);
            cartForm.Show();
            this.Hide();
        }
    }
}