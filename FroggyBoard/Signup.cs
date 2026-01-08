using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient; // 🟢 เพิ่ม: สำหรับการเชื่อมต่อ MySQL

namespace FroggyBoard
{
    public partial class Signup : Form
    {
        public Signup()
        {
            InitializeComponent();
        }

        // 🚨 ส่วนที่แก้ไข: button_signup_Click 🚨
        private void button_signup_Click(object sender, EventArgs e)
        {
            // ** 1. ดึงข้อมูลจากฟอร์ม **
            string username = textBox_username.Text.Trim();
            string password = textBox_password.Text;
            string firstName = textBox_fname.Text;
            string lastName = textBox_lname.Text;
            string email = textBox_email.Text.Trim();
            string phone = textBoxPhone.Text; // 🟢 ดึงเบอร์โทรศัพท์
            DateTime dob = dateTimePicker1.Value;


            // การตรวจสอบพื้นฐาน
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("กรุณากรอก Username, Password, และ Email ให้ครบถ้วน", "ข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. เข้ารหัสรหัสผ่าน (ใช้ DatabaseHelper)
            string passwordHash = DatabaseHelper.HashPassword(password);

            // 3. คำสั่ง SQL INSERT
            string query = @"INSERT INTO users 
                             (Username, PasswordHash, FirstName, LastName, Email, PhoneNumber, DateOfBirth, Role) 
                             VALUES 
                             (@user, @hash, @fname, @lname, @email, @phone, @dob, 'user')";

            using (MySqlConnection connection = DatabaseHelper.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, connection);

                // ใช้ Parameters เพื่อความปลอดภัย
                cmd.Parameters.AddWithValue("@user", username);
                cmd.Parameters.AddWithValue("@hash", passwordHash);
                cmd.Parameters.AddWithValue("@fname", firstName);
                cmd.Parameters.AddWithValue("@lname", lastName);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@phone", phone);
                cmd.Parameters.AddWithValue("@dob", dob);

                try
                {
                    connection.Open();
                    cmd.ExecuteNonQuery();

                    // 4. 🟢 ส่วนที่แก้ไข: ดึง UserID ล่าสุด
                    long lastInsertedId = cmd.LastInsertedId;
                    int newUserId = (int)lastInsertedId;

                    MessageBox.Show("สมัครสมาชิกสำเร็จ! กรุณาเพิ่มที่อยู่จัดส่ง", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 5. 🟢 ส่วนที่สำคัญ: นำทางไปหน้า SignupAddress พร้อมส่ง ID, FirstName, LastName, Phone
                    SignupAddress addressForm = new SignupAddress(newUserId, firstName, lastName, phone);
                    addressForm.Show();
                    this.Close(); // ปิดฟอร์ม Signup
                }
                catch (MySqlException ex)
                {
                    // 1062 คือ Error: Duplicate entry for key 'UNIQUE'
                    if (ex.Number == 1062)
                    {
                        MessageBox.Show("ชื่อผู้ใช้หรืออีเมลนี้ถูกใช้แล้ว", "สมัครไม่สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show("เกิดข้อผิดพลาดฐานข้อมูล: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ข้อผิดพลาดทั่วไป: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        // สิ้นสุด button_signup_Click

        // เมท็อดนี้สำหรับปุ่ม "ย้อนกลับไปหน้า Login" (ถูกต้องแล้ว)
        private void button_login_Click(object sender, EventArgs e)
        {
            // 1. สร้าง Instance ของฟอร์ม Login
            Login loginForm = new Login();

            // 2. แสดงฟอร์ม Login
            loginForm.Show();

            // 3. ปิด/ซ่อนฟอร์ม Signup ปัจจุบัน
            this.Close();
        }

        private void textBox_email_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_username_TextChanged(object sender, EventArgs e)
        {

        }

        private void Signup_Load(object sender, EventArgs e)
        {

        }
    }
}