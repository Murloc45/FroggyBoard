using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static FroggyBoard.DatabaseHelper; // 🟢 ต้องเพิ่ม

namespace FroggyBoard
{
    public partial class AdminProductdelivery : Form
    {

        private readonly string[] StatusOptions = { "กำลังดำเนินการ", "จัดส่งแล้ว", "ยกเลิก" };

        public AdminProductdelivery()
        {
            InitializeComponent();
            this.Load += new EventHandler(this.AdminProductdelivery_Load);
        }

        private void AdminProductdelivery_Load(object sender, EventArgs e)
        {
            LoadAllOrders();
        }

        private void LoadAllOrders()
        {
            // 🚨 ค้นหา FlowLayoutPanel ที่ชื่อ flowLayoutPanel_order
            FlowLayoutPanel orderPanel = this.Controls.Find("flowLayoutPanel_order", true).FirstOrDefault() as FlowLayoutPanel;

            if (orderPanel == null) return;

            orderPanel.Controls.Clear();

            List<Order> allOrders = DatabaseHelper.GetAllOrders();

            if (allOrders.Count == 0)
            {
                Label emptyLabel = new Label();
                emptyLabel.Text = "ยังไม่มีคำสั่งซื้อที่ต้องจัดการ";
                emptyLabel.AutoSize = true;
                emptyLabel.Font = new Font("Tahoma", 16);
                emptyLabel.Margin = new Padding(20);
                orderPanel.Controls.Add(emptyLabel);
                return;
            }

            foreach (var order in allOrders)
            {
                Panel orderCard = CreateAdminOrderCard(order);
                orderPanel.Controls.Add(orderCard);
            }
        }

        private Panel CreateAdminOrderCard(Order order)
        {
            Panel panel = new Panel();
            // 💡 ปรับความกว้างให้เหมาะสมกับหน้าจอ Admin
            const int PANEL_WIDTH = 1050;
            const int STATUS_COMBO_X = 750;

            panel.Width = PANEL_WIDTH;
            panel.AutoSize = false;
            panel.Height = 10;
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Margin = new Padding(10);

            int yPos = 10;
            int xPos = 10;

            Font headerFont = new Font("Tahoma", 14, FontStyle.Bold);
            Font bodyFont = new Font("Tahoma", 12);

            // --- 1. Header (Order ID, User ID, Date) ---
            Label headerLabel = new Label();
            headerLabel.Text = $"Order ID: {order.OrderID} | User ID: {order.UserID} | วันที่: {order.OrderDate:dd/MM/yyyy HH:mm น.}";
            headerLabel.Location = new Point(xPos, yPos);
            headerLabel.Font = headerFont;
            headerLabel.AutoSize = true;
            panel.Controls.Add(headerLabel);

            yPos += headerFont.Height + 5;

            // --- 2. รายละเอียดผู้รับและที่อยู่ ---
            Label recipientDetail = new Label();
            recipientDetail.Text = $"ผู้รับ: {order.RecipientName} (Tel: {order.RecipientPhone})\nที่อยู่: {order.ShippingAddressDetail}";
            recipientDetail.Location = new Point(xPos, yPos);
            recipientDetail.Font = bodyFont;
            recipientDetail.MaximumSize = new Size(STATUS_COMBO_X - xPos - 20, 0); // จำกัดความกว้าง
            recipientDetail.AutoSize = true;
            panel.Controls.Add(recipientDetail);

            yPos += recipientDetail.Height + 10;

            // --- 3. รายการสินค้าที่สั่งซื้อ ---
            Label itemsHeader = new Label();
            itemsHeader.Text = "รายการสินค้า:";
            itemsHeader.Location = new Point(xPos, yPos);
            itemsHeader.Font = headerFont;
            itemsHeader.AutoSize = true;
            panel.Controls.Add(itemsHeader);

            yPos += headerFont.Height + 5;

            // ดึงรายละเอียดสินค้าที่สั่งซื้อ (ใช้เมธอดเดิมจาก DatabaseHelper)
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
            Label totalLabel = new Label();
            totalLabel.Text = $"ยอดชำระสุทธิ: ฿ {order.TotalAmount:N2}";
            totalLabel.Location = new Point(xPos, yPos);
            totalLabel.Font = headerFont;
            totalLabel.ForeColor = Color.DarkRed;
            totalLabel.AutoSize = true;
            panel.Controls.Add(totalLabel);

            // --- 5. Status Management (ComboBox) ---

            // Status Label

            Label statusPromptLabel = new Label();
            statusPromptLabel.Text = "ปรับสถานะ";
            // จัดตำแหน่งให้อยู่ด้านขวาของ Card
            statusPromptLabel.Location = new Point(STATUS_COMBO_X - 60, 10);
            statusPromptLabel.Font = headerFont;
            statusPromptLabel.AutoSize = true;
            panel.Controls.Add(statusPromptLabel);

            // ComboBox for Status
            ComboBox statusComboBox = new ComboBox();
            statusComboBox.Tag = order.OrderID; // 💡 เก็บ OrderID ไว้ใน Tag เพื่อใช้ใน Event Handler
            statusComboBox.Items.AddRange(StatusOptions);
            statusComboBox.SelectedItem = order.Status; // กำหนดสถานะปัจจุบัน
            statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList; // บังคับให้เลือ กจากลิสต์เท่านั้น
            statusComboBox.Location = new Point(STATUS_COMBO_X - 100, 45); // จัดตำแหน่งให้อยู่ใต้ Label
            statusComboBox.Width = 200;
            statusComboBox.Font = headerFont;
            // 🚨 เพิ่ม Event Handler
            statusComboBox.SelectedIndexChanged += new EventHandler(StatusComboBox_SelectedIndexChanged);
            panel.Controls.Add(statusComboBox);

            // ปรับความสูงของ Panel หลัก
            panel.Height = yPos + headerFont.Height + 15;

            return panel;
        }



        /// <summary>
        /// จัดการเมื่อแอดมินเปลี่ยนสถานะใน ComboBox
        /// </summary>
        private void StatusComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cmb = sender as ComboBox;
            if (cmb == null || cmb.SelectedItem == null) return;

            int orderId = (int)cmb.Tag; // ดึง OrderID จาก Tag
            string newStatus = cmb.SelectedItem.ToString();

            // 1. ยืนยันการเปลี่ยนแปลง
            DialogResult result = MessageBox.Show(
                $"คุณต้องการเปลี่ยนสถานะ Order ID: {orderId} เป็น '{newStatus}' ใช่หรือไม่?\nการเปลี่ยนแปลงนี้จะมีผลทันทีกับลูกค้า",
                "ยืนยันการเปลี่ยนสถานะ",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                // 2. อัปเดตสถานะใน DB
                bool success = DatabaseHelper.UpdateOrderStatus(orderId, newStatus);

                if (success)
                {
                    MessageBox.Show($"อัปเดตสถานะ Order ID: {orderId} เป็น '{newStatus}' สำเร็จแล้ว!", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // 3. รีโหลดรายการทั้งหมดเพื่ออัปเดต UI
                    LoadAllOrders();
                }
                else
                {
                    MessageBox.Show("อัปเดตสถานะไม่สำเร็จ กรุณาลองใหม่อีกครั้ง", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    // ถ้าไม่สำเร็จ ให้รีโหลดเพื่อแสดงสถานะเดิมจาก DB
                    LoadAllOrders();
                }
            }
            else
            {
                // ถ้าแอดมินกดยกเลิก ให้รีโหลดรายการเพื่อกลับไปสถานะเดิมใน DB
                LoadAllOrders();
            }
        }

        private void button_Sales4_Click(object sender, EventArgs e)
        {
            AdminTotal totalForm = new AdminTotal();
            totalForm.Show();
            this.Hide();
        }

        private void button_Add_products4_Click(object sender, EventArgs e)
        {
            AdminAdditem additemForm = new AdminAdditem();
            additemForm.Show();
            this.Hide();
        }

        private void button_warehouse4_Click(object sender, EventArgs e)
        {
            AdminWarehouse warehouseForm = new AdminWarehouse();
            warehouseForm.Show();
            this.Hide();
        }

        private void button_Product_delivery4_Click(object sender, EventArgs e)
        {

        }

        private void button_coupon4_Click(object sender, EventArgs e)
        {
            AdminCoupon couponForm = new AdminCoupon();
            couponForm.Show();
            this.Hide();
        }

        private void button_Edit_product4_Click(object sender, EventArgs e)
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

        private void button_Logout4_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Close();
        }

        private void comboBox_M_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox_Y_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
