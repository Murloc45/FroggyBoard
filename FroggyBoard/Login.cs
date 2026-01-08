using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient; // 🟢 ต้องเพิ่ม MySql Connector

namespace FroggyBoard
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void button_sign_up_Click(object sender, EventArgs e)
        {
            Signup signupForm = new Signup();
            signupForm.Show();
            this.Hide();
        }

        // 🚨 โค้ดสำหรับปุ่ม Log In ที่ได้รับการแก้ไข 🚨
        private void button_log_in_Click(object sender, EventArgs e)
        {
            // 1. ดึงข้อมูลจากฟอร์ม
            string inputIdentifier = textBox_login_username.Text.Trim();
            string inputPassword = textBox_login_password.Text; // รหัสผ่านดิบ

            if (string.IsNullOrWhiteSpace(inputIdentifier) || string.IsNullOrWhiteSpace(inputPassword))
            {
                MessageBox.Show("กรุณากรอก Username/Email และรหัสผ่าน", "ข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string storedHash = null;

            // Query: ค้นหาผู้ใช้จาก Username หรือ Email และดึง PasswordHash, UserID, Role
            string query = "SELECT PasswordHash, UserID, Role FROM users WHERE Username = @identifier OR Email = @identifier"; //

            using (MySqlConnection connection = DatabaseHelper.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, connection);
                // ใช้ Parameters เพื่อความปลอดภัย
                cmd.Parameters.AddWithValue("@identifier", inputIdentifier);

                try
                {
                    connection.Open();
                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        // 2. พบผู้ใช้แล้ว ดึงค่า Hash, UserID, และ Role ที่เก็บไว้
                        storedHash = reader.GetString("PasswordHash"); //
                        int currentUserID = reader.GetInt32("UserID"); //
                        string userRole = reader.GetString("Role"); //
                        reader.Close(); // ปิด Reader หลังจากดึงข้อมูลทั้งหมด

                        // 3. ตรวจสอบรหัสผ่าน (ใช้ DatabaseHelper.VerifyPassword)
                        if (DatabaseHelper.VerifyPassword(inputPassword, storedHash)) // 🟢 ใช้เมธอดที่ถูกต้อง
                        {
                            MessageBox.Show("เข้าสู่ระบบสำเร็จ!", "ยินดีต้อนรับ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // 🟢 4. โค้ดใหม่: ตรวจสอบ Role เพื่อนำทางไปยังฟอร์มที่ถูกต้อง
                            if (userRole.ToLower() == "admin")
                            {
                                // 💡 ถ้าเป็น Admin: เข้าหน้า AdminTotal
                                AdminTotal adminForm = new AdminTotal();
                                adminForm.Show();
                            }
                            else
                            {
                                // 💡 ถ้าเป็น User ('user' หรือ Role อื่นๆ): เข้าหน้า Home ปกติ
                                Home homeForm = new Home(currentUserID); //
                                homeForm.Show();
                            }

                            this.Hide(); // ซ่อนฟอร์ม Login
                            return; // ออกจากเมธอด (ล็อกอินสำเร็จ)
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("เกิดข้อผิดพลาดในการเชื่อมต่อฐานข้อมูล: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // 5. ถ้าถึงบรรทัดนี้ แสดงว่าล็อกอินไม่สำเร็จ
            MessageBox.Show("ชื่อผู้ใช้/อีเมล หรือรหัสผ่านไม่ถูกต้อง", "ล็อกอินไม่สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            // 🚨 แสดงปุ่ม 'ลืมรหัสผ่าน' เมื่อล็อกอินผิดพลาด
            // **สมมติว่าชื่อ Control จริงคือ RePass (ตามชื่อเมธอด RePass_Click)**
            RePass.Visible = true;
        }

        private void RePass_Click(object sender, EventArgs e)
        {
            // 🟢 เพิ่ม: ดึงค่า Username ที่ผู้ใช้กรอกล่าสุด
            string identifier = textBox_login_username.Text.Trim();

            // 💡 การตรวจสอบเบื้องต้น: ต้องมี Username/Email ก่อนจึงจะกู้รหัสผ่านได้
            if (string.IsNullOrWhiteSpace(identifier))
            {
                MessageBox.Show("กรุณากรอก Username หรือ Email ที่ต้องการกู้คืนรหัสผ่าน", "ข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // โค้ดสำหรับการนำทางไปฟอร์ม Repassword
            // 1. สร้าง Instance ของฟอร์ม Repassword โดยส่งค่า identifier เข้าไปด้วย
            Repassword repassForm = new Repassword(identifier); //

            // 2. แสดงฟอร์ม Repassword
            repassForm.Show();

            // 3. ซ่อนฟอร์ม Login
            this.Hide();
        }

        private void textBox_login_username_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void FroggyBoard1_Click(object sender, EventArgs e)
        {

        }
    }
}