using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static FroggyBoard.DatabaseHelper; // 🟢 ต้องเพิ่มเพื่อเข้าถึง Order, OrderItem, และ DatabaseHelper

namespace FroggyBoard
{
    public partial class Orderhistory : Form
    {
        private int _currentUserID;
        // 🚨 TEMP FIX: ประกาศ FlowLayoutPanel เพื่อให้โค้ดทำงานได้ (ต้องตรงกับชื่อใน Designer)
        // ถ้า Designer ของคุณมีชื่อ flowLayoutPanel_user_Paint (ซึ่งดูไม่ถูกต้อง)
        // ผมจะใช้ชื่อที่สมเหตุสมผลคือ flowLayoutPanel_order_history แทน
        public System.Windows.Forms.FlowLayoutPanel flowLayoutPanel_order_history;


        public Orderhistory(int currentUserID)
        {
            InitializeComponent();
            _currentUserID = currentUserID;
            // 💡 ค้นหา FlowLayoutPanel ที่ใช้แสดงผล
            this.flowLayoutPanel_order_history = this.Controls.Find("flowLayoutPanel_user", true).FirstOrDefault() as System.Windows.Forms.FlowLayoutPanel;
            if (this.flowLayoutPanel_order_history == null)
            {
                // ถ้าหา flowLayoutPanel_user ไม่เจอ อาจจะต้องตั้งชื่อใหม่ใน Designer
                // หรือเปลี่ยนชื่อในโค้ดบรรทัดด้านบน
                // สำหรับตอนนี้ ให้ตั้งชื่อตรงกับเมธอดเดิมที่ส่งมา: flowLayoutPanel_user
            }
        }

        // ==========================================================
        // 🟢 NEW LOGIC: โหลดและแสดงประวัติการสั่งซื้อ
        // ==========================================================
        private void Orderhistory_Load(object sender, EventArgs e)
        {
            // 🟢 เรียกเมธอดโหลดประวัติการสั่งซื้อเมื่อฟอร์มเปิด
            LoadOrderHistory();
        }

        private void LoadOrderHistory()
        {
            // 🚨 ใช้ flowLayoutPanel_user ตามที่คุณมีใน Designer (อ้างอิงจากเมธอด flowLayoutPanel_user_Paint)
            FlowLayoutPanel orderPanel = this.Controls.Find("flowLayoutPanel_user", true).FirstOrDefault() as FlowLayoutPanel;

            if (orderPanel == null) return;

            orderPanel.Controls.Clear();

            // 1. ดึงข้อมูล Order หลักของผู้ใช้
            List<Order> userOrders = DatabaseHelper.GetOrdersByUserID(_currentUserID);

            if (userOrders.Count == 0)
            {
                Label emptyLabel = new Label();
                emptyLabel.Text = "คุณยังไม่มีประวัติการสั่งซื้อ";
                emptyLabel.AutoSize = true;
                emptyLabel.Font = new Font("Tahoma", 16);
                emptyLabel.Margin = new Padding(20);
                orderPanel.Controls.Add(emptyLabel);
                return;
            }

            // 2. สร้าง Card แสดงผล
            foreach (var order in userOrders)
            {
                Panel orderCard = CreateOrderCard(order);
                orderPanel.Controls.Add(orderCard);
            }
        }

        private Panel CreateOrderCard(Order order)
        {
            Panel panel = new Panel();

            // 🚨 1. กำหนดค่าคงที่ใหม่เพื่อควบคุมความกว้าง
            const int PANEL_WIDTH = 1080;         // ความกว้างคงที่ของ Panel
   

            panel.Width = PANEL_WIDTH;
            panel.AutoSize = false;              // 🚨 ปิด AutoSize เพื่อให้ Width คงที่ตามที่เรากำหนด
            panel.Height = 10;                   // กำหนด Height เริ่มต้น
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Margin = new Padding(10);

            int yPos = 10;
            int xPos = 10;

            Font headerFont = new Font("Tahoma", 14, FontStyle.Bold);
            Font bodyFont = new Font("Tahoma", 12);

            // --- 1. Header และสถานะ ---
            Label headerLabel = new Label();
            headerLabel.Text = $"Order ID: {order.OrderID} | วันที่: {order.OrderDate:dd/MM/yyyy HH:mm น.}";
            headerLabel.Location = new Point(xPos, yPos);
            headerLabel.Font = headerFont;
            headerLabel.AutoSize = true;
            panel.Controls.Add(headerLabel);

            // 🟢 สถานะการจัดส่ง
            Label statusLabel = new Label();
            statusLabel.Text = $"สถานะ: {order.Status}";
            // จัดตำแหน่งให้ชิดขวาของ Panel
            statusLabel.Location = new Point(panel.Width - 250, yPos);
            statusLabel.Font = headerFont;
            statusLabel.ForeColor = order.Status == "กำลังดำเนินการ" ? Color.OrangeRed : Color.Green;
            statusLabel.AutoSize = true; 
            panel.Controls.Add(statusLabel);

            yPos += headerFont.Height + 5;

            // --- 2. รายละเอียดผู้รับ ---
            Label recipientDetail = new Label();
            recipientDetail.Text = $"ชื่อผู้รับ: {order.RecipientName}\nเบอร์โทร: {order.RecipientPhone}\nที่อยู่: {order.ShippingAddressDetail}";
            recipientDetail.Location = new Point(xPos, yPos);
            recipientDetail.Font = bodyFont;
            recipientDetail.AutoSize = true;
            panel.Controls.Add(recipientDetail);

            // 💡 คำนวณความสูงของ Text (ประมาณ 3-4 บรรทัด)
            yPos += bodyFont.Height * 4 + 10;

            // --- 3. รายการสินค้าที่สั่งซื้อ ---
            Label itemsHeader = new Label();
            itemsHeader.Text = "รายการสินค้าทั้งหมดที่สั่งซื้อ:";
            itemsHeader.Location = new Point(xPos, yPos);
            itemsHeader.Font = bodyFont;
            itemsHeader.AutoSize = true;
            panel.Controls.Add(itemsHeader);

            yPos += bodyFont.Height + 5;

            // 💡 ดึงรายละเอียดสินค้าที่สั่งซื้อ
            List<OrderItem> items = DatabaseHelper.GetOrderItemsByOrderID(order.OrderID);

            foreach (var item in items)
            {
                Label itemDetail = new Label();
                itemDetail.Text = $"- {item.ProductName} ({item.Quantity} ชิ้น @ {item.UnitPrice:N2}) = ฿ {item.UnitPrice * item.Quantity:N2}";
                itemDetail.Location = new Point(xPos + 20, yPos);
                itemDetail.Font = bodyFont;
                itemDetail.AutoSize = true;
                panel.Controls.Add(itemDetail);
                yPos += bodyFont.Height + 2;
            }

            // --- 4. ยอดรวม ---
            yPos += 10;

            // แสดงยอดส่วนลดถ้ามี
            if (order.DiscountAmount > 0)
            {
                Label discountLabel = new Label();
                discountLabel.Text = $"ส่วนลดคูปอง: -฿ {order.DiscountAmount:N2}";
                discountLabel.Location = new Point(xPos, yPos);
                discountLabel.Font = bodyFont;
                discountLabel.ForeColor = Color.Red;
                discountLabel.AutoSize = true;
                panel.Controls.Add(discountLabel);
                yPos += bodyFont.Height + 5;
            }

            Label totalLabel = new Label();
            totalLabel.Text = $"ยอดชำระสุทธิ: ฿ {order.TotalAmount:N2}";
            totalLabel.Location = new Point(xPos, yPos);
            totalLabel.Font = headerFont;
            totalLabel.ForeColor = Color.DarkRed;
            totalLabel.AutoSize = true;
            panel.Controls.Add(totalLabel);

            // 5. ปรับความสูงของ Panel หลักให้ครอบคลุมเนื้อหาทั้งหมด
            yPos += headerFont.Height + 15;
            panel.Height = yPos;

            return panel;
        }

        // ==========================================================
        // 🛑 เมธอดเดิม (คงไว้)
        // ==========================================================

        private void textBox23_TextChanged(object sender, EventArgs e) { }

        private void button_allitem_Click(object sender, EventArgs e)
        {
            Allitem allitemForm = new Allitem(_currentUserID);
            allitemForm.Show();
            this.Hide();
        }

        private void button_contact_Click(object sender, EventArgs e)
        {
            Contact contactForm = new Contact(_currentUserID);
            contactForm.Show();
            this.Hide();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            CartWin cartForm = new CartWin(_currentUserID);
            cartForm.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Account accountForm = new Account(_currentUserID);
            accountForm.Show();
            this.Hide();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            Coupon couponForm = new Coupon(_currentUserID);
            couponForm.Show();
            this.Hide();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Close();
        }

        private void FroggyBoard1_Click(object sender, EventArgs e)
        {
            Home homeForm = new Home(_currentUserID);
            homeForm.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Address addressForm = new Address(_currentUserID);
            addressForm.Show();
            this.Hide();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            Contact contactForm = new Contact(_currentUserID);
            contactForm.Show();
            this.Hide();
        }

        private void button_c_Click(object sender, EventArgs e)
        {
            CartWin cartForm = new CartWin(_currentUserID);
            cartForm.Show();
            this.Hide();
        }

        private void flowLayoutPanel_user_Paint(object sender, PaintEventArgs e)
        {
            // เมธอดนี้ถูกแทนที่ด้วย LoadOrderHistory() ที่ถูกเรียกใน Orderhistory_Load
        }
    }
}