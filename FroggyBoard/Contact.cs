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
    public partial class Contact : Form
    {
        // 1. 🟢 เพิ่ม: ฟิลด์สำหรับเก็บ UserID
        private int _currentUserID = 0;

        // 2. 🟢 เพิ่ม: Constructor ใหม่ที่รับ UserID
        public Contact(int userId)
        {
            InitializeComponent();
            _currentUserID = userId;
        }

        // 3. คงไว้: Constructor เดิม (สำหรับกรณีเรียกใช้โดยไม่มี ID)
        public Contact()
        {
            InitializeComponent();
        }

        private void button_allitem_Click(object sender, EventArgs e)
        {
            // 4. 🟢 แก้ไข: สร้าง Instance ของฟอร์ม Allitem พร้อมส่ง UserID
            Allitem allitemForm = new Allitem(_currentUserID);
            allitemForm.Show();
            this.Hide();
        }

        private void button_context_Click(object sender, EventArgs e)
        {

        }

        private void button_account_Click(object sender, EventArgs e)
        {
            // 5. 🟢 แก้ไข: สร้าง Instance ของฟอร์ม Account พร้อมส่ง UserID
            Account accountForm = new Account(_currentUserID);
            accountForm.Show();
            this.Hide();
        }

        private void FroggyBoard1_Click(object sender, EventArgs e)
        {
            // 6. 🟢 แก้ไข: สร้าง Instance ของฟอร์ม Home พร้อมส่ง UserID
            Home homeForm = new Home(_currentUserID);
            homeForm.Show();
            this.Hide();
        }

        private void Contact_Load(object sender, EventArgs e)
        {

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
    }
}