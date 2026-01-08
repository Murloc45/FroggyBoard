using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.IO;

namespace FroggyBoard
{
    public partial class Account : Form
    {
        private int _currentUserID;
        private string _newPassword = null;
        public Account(int userId)
        {
            InitializeComponent();
            _currentUserID = userId;
            SetControlsReadOnly(true);
            this.Load += new EventHandler(this.Account_Load);
        }

        // Constructor สำรอง 
        public Account()
        {
            InitializeComponent();
            SetControlsReadOnly(true);
            this.Load += new EventHandler(this.Account_Load);
        }

        // 🟢 เมธอดสำหรับดึงข้อมูลผู้ใช้จากฐานข้อมูล
        private void LoadUserData()
        {
            if (_currentUserID <= 0)
            {
                MessageBox.Show("ไม่พบ User ID กรุณาล็อกอินใหม่", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string query = @"SELECT Username, FirstName, LastName, Email, PhoneNumber, DateOfBirth
                             FROM users 
                             WHERE UserID = @userId";

            using (MySqlConnection connection = DatabaseHelper.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@userId", _currentUserID);

                try
                {
                    connection.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // 🟢 อ่านค่าจากฐานข้อมูลและกำหนดให้กับ Controls
                            textBox_username.Text = reader["Username"].ToString();
                            textBox_fname.Text = reader["FirstName"].ToString();
                            textBox_lname.Text = reader["LastName"].ToString();
                            textBox_email.Text = reader["Email"].ToString();
                            textBox_Phone.Text = reader["PhoneNumber"].ToString();
                            // 💡 แสดงเป็นรหัสผ่าน Masked
                            textBox_pass.Text = "********";

                            // DateOfBirth (ต้องตรวจสอบว่าเป็น DBNull หรือไม่)
                            if (reader["DateOfBirth"] != DBNull.Value)
                            {
                                dateTimePicker1.Value = Convert.ToDateTime(reader["DateOfBirth"]);
                            }

                            
                        }
                        else
                        {
                            MessageBox.Show("ไม่พบข้อมูลผู้ใช้ในระบบ", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("เกิดข้อผิดพลาดในการดึงข้อมูล: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 🟢 เมธอดตัวช่วยสำหรับตั้งค่า ReadOnly/Enabled
        private void SetControlsReadOnly(bool isReadOnly)
        {
            // Textbox ที่อนุญาตให้แก้ไขเมื่อกด Edit
            textBox_fname.ReadOnly = isReadOnly;
            textBox_lname.ReadOnly = isReadOnly;
            textBox_Phone.ReadOnly = isReadOnly;
            dateTimePicker1.Enabled = !isReadOnly;

            // 🟢 แก้ไข: อนุญาตให้แก้ไขช่องรหัสผ่านและเคลียร์ข้อความเมื่อเข้าสู่โหมดแก้ไข
            textBox_pass.ReadOnly = isReadOnly;
            if (!isReadOnly)
            {
                textBox_pass.Text = ""; // 💡 เคลียร์รหัสผ่านเก่าเมื่อเข้าสู่โหมดแก้ไข
                _newPassword = null;    // รีเซ็ตค่ารหัสผ่านใหม่ที่เก็บไว้
            }
            else
            {
                textBox_pass.Text = "********"; // 💡 แสดงรหัสผ่าน Masked เมื่ออยู่ในโหมดดู
            }

            // Textbox ที่ไม่อนุญาตให้แก้ไขเลย (Username, Email)
            textBox_username.ReadOnly = true;
            textBox_email.ReadOnly = true;

            // ควบคุมปุ่ม
            button_edit.Visible = isReadOnly;
            button_save.Visible = !isReadOnly;

        }

        // 🚨 เมธอด Load: เรียก LoadUserData() ที่นี่!
        private void Account_Load(object sender, EventArgs e)
        {
            LoadUserData(); // 🟢 เรียกใช้เมธอดดึงข้อมูล
        }

        // -------------------------------------------------------------------
        // เมธอด Event Handlers 
        // -------------------------------------------------------------------

        private void button_edit_Click(object sender, EventArgs e)
        {
            SetControlsReadOnly(false); // เมื่อกด Edit: อนุญาตให้แก้ไข
        }

        private void button_save_Click(object sender, EventArgs e)
        {
            // 💡 บันทึกข้อมูลส่วนตัว (Update User Details)
            User userToUpdate = new User
            {
                UserID = _currentUserID,
                FirstName = textBox_fname.Text.Trim(),
                LastName = textBox_lname.Text.Trim(),
                PhoneNumber = textBox_Phone.Text.Trim(),
                DateOfBirth = dateTimePicker1.Value,

            };

            // 1. บันทึกข้อมูลส่วนตัว
            // 🚨 ต้องมี DatabaseHelper.UpdateUser(User user)
            bool userUpdateSuccess = DatabaseHelper.UpdateUser(userToUpdate);

            // 🟢 2. เพิ่ม: ส่วนการบันทึกรหัสผ่านใหม่
            bool passwordUpdateSuccess = true; // ตั้งค่าเป็น true ไว้ก่อน

            if (!string.IsNullOrWhiteSpace(_newPassword))
            {
                string newHash = DatabaseHelper.HashPassword(_newPassword);
                passwordUpdateSuccess = DatabaseHelper.UpdatePassword(_currentUserID, newHash);
            }

            if (userUpdateSuccess && passwordUpdateSuccess)
            {
                SetControlsReadOnly(true); // กลับไปโหมดดูอย่างเดียว
                MessageBox.Show("บันทึกข้อมูลและการเปลี่ยนแปลงรหัสผ่านเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _newPassword = null; // รีเซ็ตค่ารหัสผ่านใหม่
                LoadUserData(); // โหลดข้อมูลส่วนตัวกลับมา
            }
            else if (userUpdateSuccess && !passwordUpdateSuccess)
            {
                // ถ้าข้อมูลส่วนตัวสำเร็จ แต่รหัสผ่านล้มเหลว
                MessageBox.Show("บันทึกข้อมูลส่วนตัวสำเร็จ แต่บันทึกรหัสผ่านใหม่ไม่สำเร็จ", "เตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                // ถ้าข้อมูลส่วนตัวล้มเหลว
                MessageBox.Show("บันทึกข้อมูลผู้ใช้ไม่สำเร็จ", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FroggyBoard1_Click(object sender, EventArgs e)
        {
            Home homeForm = new Home(_currentUserID);
            homeForm.Show();
            this.Hide();
        }

        private void button_contact_Click(object sender, EventArgs e)
        {
            Contact contactForm = new Contact(_currentUserID);
            contactForm.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            // นำทางไป Address
            Address addressForm = new Address(_currentUserID); // 💡 ส่ง _currentUserID
            addressForm.Show();
            this.Hide();
        }

        private void textBox_pass_TextChanged(object sender, EventArgs e)
        {
            
            if (!string.IsNullOrWhiteSpace(textBox_pass.Text))
            {
                _newPassword = textBox_pass.Text;
            }
            else
            {
                _newPassword = null; 
            }
        }

        private void textBox_username_TextChanged(object sender, EventArgs e) { }
        private void textBox_fname_TextChanged(object sender, EventArgs e) { }
        private void textBox_lname_TextChanged(object sender, EventArgs e) { }
        private void textBox_email_TextChanged(object sender, EventArgs e) { }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) { }
        private void pictureBox_profile_Click(object sender, EventArgs e) { }
        private void textBox_Phone_TextChanged(object sender, EventArgs e) { }

        private void button_uppic_Click(object sender, EventArgs e)
        {
            
        }

        private void button16_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Close();
        }

        private void button_allitem_Click(object sender, EventArgs e)
        {
            Allitem allitemForm = new Allitem(_currentUserID); // <--- ส่ง UserID!
            allitemForm.Show();
            this.Hide();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            Contact contactForm = new Contact(_currentUserID);
            contactForm.Show();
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

        private void button11_Click(object sender, EventArgs e)
        {
            // 1. สร้าง Instance ของฟอร์ม Coupon พร้อมส่ง UserID
            Coupon couponForm = new Coupon(_currentUserID);
            // 2. แสดงฟอร์ม Coupon และซ่อนฟอร์มปัจจุบัน (Account)
            couponForm.Show();
            this.Hide();
        }

        private void button_c_Click(object sender, EventArgs e)
        {
            // 1. สร้าง Instance ของฟอร์ม CartWin พร้อมส่ง UserID
            CartWin cartForm = new CartWin(_currentUserID);

            // 2. แสดงฟอร์ม CartWin
            cartForm.Show();

            // 3. ซ่อนฟอร์ม Home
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