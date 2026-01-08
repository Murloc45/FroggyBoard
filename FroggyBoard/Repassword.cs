using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient; // 🟢 ต้องเพิ่ม: สำหรับการเชื่อมต่อฐานข้อมูล

namespace FroggyBoard
{
    public partial class Repassword : Form
    {
        // 1. 🟢 เพิ่ม: ตัวแปรสำหรับเก็บ Username/Email ที่ส่งมาจาก Login
        private string userIdentifier;

        // 🚨 Constructor เดิม (สำหรับกรณีที่เรียกใช้โดยไม่มีค่าส่งมา)
        public Repassword()
        {
            InitializeComponent();
        }

        // 🟢 Constructor ใหม่ที่รับค่า identifier (Username/Email)
        public Repassword(string identifier)
        {
            InitializeComponent();

            // 💡 เก็บค่า identifier ไว้ในตัวแปรระดับ Class
            this.userIdentifier = identifier;

            // 💡 นำค่า identifier ที่ส่งมาจาก Login.cs มาแสดงในช่อง Username ทันที
            // ***ต้องมั่นใจว่าชื่อ Control คือ textBox_repassuser***
            textBox_repassuser.Text = identifier;
        }

        private void textBox_repassemail_TextChanged(object sender, EventArgs e)
        {
            // โค้ดเดิม
        }

        // 🚨 เมธอดสำหรับปุ่มย้อนกลับไปหน้า Login
        private void button_back_Click(object sender, EventArgs e)
        {
            // 1. สร้าง Instance ของฟอร์ม Login
            Login loginForm = new Login();

            // 2. แสดงฟอร์ม Login
            loginForm.Show();

            // 3. ปิด/ซ่อนฟอร์ม Repassword ปัจจุบัน
            this.Close(); // ใช้ Close() เพื่อปิดฟอร์มนี้โดยสมบูรณ์
        }

        private void textBox_repassuser_TextChanged(object sender, EventArgs e)
        {
            // โค้ดเดิม
        }

        private void textBox_repassnew_TextChanged(object sender, EventArgs e)
        {
            // โค้ดเดิม (ว่างไว้)
        }

        // 2. 🚨 โค้ดสำหรับปุ่มยืนยันการเปลี่ยนรหัสผ่าน (button_done_Click)
        private void button_done_Click(object sender, EventArgs e)
        {
            // 1. ดึงรหัสผ่านใหม่
            string newPassword = textBox_repassnew.Text;

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                MessageBox.Show("กรุณากรอกรหัสผ่านใหม่", "ข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. เข้ารหัสรหัสผ่านใหม่ (ใช้ DatabaseHelper.HashPassword)
            string newPasswordHash = DatabaseHelper.HashPassword(newPassword);

            // 3. คำสั่ง SQL UPDATE: อัปเดต PasswordHash โดยใช้ Username หรือ Email ที่เก็บไว้
            string query = @"UPDATE users SET PasswordHash = @hash WHERE Username = @identifier OR Email = @identifier";

            using (MySqlConnection connection = DatabaseHelper.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, connection);

                // ใช้ Parameters เพื่อความปลอดภัย
                cmd.Parameters.AddWithValue("@hash", newPasswordHash);
                cmd.Parameters.AddWithValue("@identifier", this.userIdentifier);

                try
                {
                    connection.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("เปลี่ยนรหัสผ่านสำเร็จ! กรุณาเข้าสู่ระบบด้วยรหัสผ่านใหม่", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // 4. นำทางไปหน้า Login หลังเปลี่ยนรหัสผ่าน
                        Login loginForm = new Login();
                        loginForm.Show();
                        this.Close(); // ปิดฟอร์ม Repassword
                    }
                    else
                    {
                        // กรณีที่ไม่พบผู้ใช้ที่ต้องการเปลี่ยนรหัสผ่าน
                        MessageBox.Show("ไม่พบผู้ใช้ที่ต้องการเปลี่ยนรหัสผ่าน", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("เกิดข้อผิดพลาดในการอัปเดตฐานข้อมูล: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}