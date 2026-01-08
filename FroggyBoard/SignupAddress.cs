using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient; // 🟢 ต้องเพิ่ม: สำหรับการเชื่อมต่อ MySQL

namespace FroggyBoard
{
    public partial class SignupAddress : Form
    {
        // 1. 🟢 เพิ่ม: ฟิลด์สำหรับเก็บค่าที่ส่งมาจากหน้า Signup
        private int _newUserID;
        private string _recipientFirstName;
        private string _recipientLastName;
        private string _recipientPhoneNumber;

        // 2. 🟢 แก้ไข: Constructor ใหม่ที่รับค่า UserID, ชื่อ, นามสกุล, และเบอร์โทรศัพท์
        public SignupAddress(int userId, string firstName, string lastName, string phoneNumber)
        {
            InitializeComponent();
            _newUserID = userId;
            _recipientFirstName = firstName;
            _recipientLastName = lastName;
            _recipientPhoneNumber = phoneNumber;

            // OPTIONAL: ถ้ามี TextBox สำหรับ ชื่อ/นามสกุล/เบอร์โทร ในหน้านี้ 
            // คุณสามารถตั้งค่าให้แสดงและเป็น ReadOnly ได้
            /*
            textBox_Fconsignee2.Text = firstName;
            textBox_Lconsignee2.Text = lastName;
            textBox_Phone2.Text = phoneNumber;
            textBox_Fconsignee2.ReadOnly = true;
            textBox_Lconsignee2.ReadOnly = true;
            textBox_Phone2.ReadOnly = true;
            */
        }

        // 3. คงไว้: Constructor เดิม (อาจไม่จำเป็นถ้าเรียกใช้ผ่าน Signup เสมอ)
        public SignupAddress()
        {
            InitializeComponent();
        }

        private void SignupAddress_Load(object sender, EventArgs e)
        {
            // สามารถโหลดข้อมูลเริ่มต้นที่นี่ได้
        }

        // 4. 🚨 โค้ดสำหรับปุ่มบันทึกที่อยู่ 🚨
        private void button_signup_Click(object sender, EventArgs e)
        {
            // ดึงข้อมูลที่ต้องกรอกในหน้านี้เท่านั้น
            string addressLine = textBox_addressline.Text.Trim();
            string province = textBox_province.Text.Trim();
            string city = textBox_city.Text.Trim();
            string district = textBox_district.Text.Trim();
            string zipCode = textBox_zipcode1.Text.Trim();

            // 🟢 ใช้ค่าที่ส่งมาจากหน้า Signup
            string firstName = _recipientFirstName;
            string lastName = _recipientLastName;
            string phone = _recipientPhoneNumber;

            if (_newUserID <= 0)
            {
                MessageBox.Show("ไม่พบ User ID! กรุณากลับไปหน้า Login", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 🟢 ตรวจสอบ AddressLine, ZipCode และต้องมี FirstName/LastName ที่ถูกส่งมา
            if (string.IsNullOrWhiteSpace(addressLine) || string.IsNullOrWhiteSpace(zipCode) || string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                MessageBox.Show("กรุณากรอกที่อยู่และรหัสไปรษณีย์ให้ครบถ้วน หรือข้อมูลชื่อผู้รับไม่สมบูรณ์", "ข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // คำสั่ง SQL INSERT
            string query = @"INSERT INTO shipping_addresses 
                             (UserID, AddressLine, RecipientFirstName, RecipientLastName, PhoneNumber, Province, City, District, ZipCode) 
                             VALUES 
                             (@userId, @address, @fname, @lname, @phone, @province, @city, @district, @zipcode)";

            using (MySqlConnection connection = DatabaseHelper.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, connection);

                // ใช้ Parameters
                cmd.Parameters.AddWithValue("@userId", _newUserID);
                cmd.Parameters.AddWithValue("@address", addressLine);
                cmd.Parameters.AddWithValue("@fname", firstName); // 🟢 ใช้ค่าจากฟิลด์
                cmd.Parameters.AddWithValue("@lname", lastName); // 🟢 ใช้ค่าจากฟิลด์
                cmd.Parameters.AddWithValue("@phone", phone);   // 🟢 ใช้ค่าจากฟิลด์
                cmd.Parameters.AddWithValue("@province", province);
                cmd.Parameters.AddWithValue("@city", city);
                cmd.Parameters.AddWithValue("@district", district);
                cmd.Parameters.AddWithValue("@zipcode", zipCode);

                try
                {
                    connection.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("บันทึกที่อยู่สำเร็จ! เข้าสู่ระบบเพื่อใช้งาน", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 5. นำทางไปหน้า Login หลังบันทึกสำเร็จ
                    Login loginForm = new Login();
                    loginForm.Show();
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("เกิดข้อผิดพลาดฐานข้อมูล: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // เมธอดอื่นๆ ที่เหลือคงเดิม
        private void textBox_addressline_TextChanged(object sender, EventArgs e) { }
        private void textBox_province_TextChanged(object sender, EventArgs e) { }
        private void textBox_city_TextChanged(object sender, EventArgs e) { }
        private void textBox_district_TextChanged(object sender, EventArgs e) { }
        private void textBox_zipcode1_TextChanged(object sender, EventArgs e) { }
    }
}