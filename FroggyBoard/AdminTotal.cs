using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static FroggyBoard.DatabaseHelper; // 🚨 NEW: เพื่อเรียกใช้เมธอดฐานข้อมูล

namespace FroggyBoard
{
    public partial class AdminTotal : Form
    {
        // 💡 ตัวแปรสำหรับ ComboBox เดือน
        private readonly string[] Months = { "มกราคม", "กุมภาพันธ์", "มีนาคม", "เมษายน", "พฤษภาคม", "มิถุนายน", "กรกฎาคม", "สิงหาคม", "กันยายน", "ตุลาคม", "พฤศจิกายน", "ธันวาคม" };

        public AdminTotal()
        {
            InitializeComponent();
            this.Text = "Admin Dashboard - Sales Total";
        }

        // 🚨 MODIFIED: เรียกใช้ Logic เมื่อฟอร์มโหลด
        private void AdminTotal_Load(object sender, EventArgs e)
        {
            InitializeComboBoxes();
            LoadKPIs();
            LoadMonthlyReport();
        }

        // ==========================================================
        // 🟢 NEW: Initialization และ Logic
        // ==========================================================
        private void InitializeComboBoxes()
        {
            // 1. Month ComboBox
            comboBox1.Items.AddRange(Months);
            int currentMonthIndex = DateTime.Now.Month - 1;
            if (currentMonthIndex >= 0 && currentMonthIndex < Months.Length)
            {
                comboBox1.SelectedIndex = currentMonthIndex;
            }

            // 2. Year ComboBox
            int currentYear = DateTime.Now.Year + 543; // ปีพ.ศ.
            for (int y = currentYear; y >= currentYear - 5; y--)
            {
                comboBox2.Items.Add(y.ToString());
            }
            comboBox2.SelectedItem = currentYear.ToString();
        }

        private void LoadKPIs()
        {
            TodayKPIs kpis = DatabaseHelper.GetTodayKPIs();

            // 💡 แสดงผลใน TextBox (ชื่อตาม Designer)
            textBox_Sales.Text = kpis.TotalSalesToday.ToString("N2");
            textBox_Order.Text = kpis.TotalOrdersToday.ToString("N0");
            textBox_Delivery.Text = kpis.OrdersPendingDelivery.ToString("N0");
            textBox_Delivered.Text = kpis.OrdersDelivered.ToString("N0");
        }

        private void LoadMonthlyReport()
        {
            if (comboBox1.SelectedItem == null || comboBox2.SelectedItem == null) return;

            // 1. ดึง Month และ Year ที่เลือก
            int selectedMonth = comboBox1.SelectedIndex + 1;
            int selectedYear = int.Parse(comboBox2.SelectedItem.ToString()) - 543;

            List<SalesReportEntry> report = DatabaseHelper.GetMonthlySalesReport(selectedYear, selectedMonth);

            if (this.Controls.Find("flowLayoutPanel1", true).FirstOrDefault() is FlowLayoutPanel flowLayoutPanel1)
            {
                flowLayoutPanel1.Controls.Clear();

                if (report.Count == 0)
                {
                    Label emptyLabel = new Label();
                    emptyLabel.Text = $"ไม่มีข้อมูลยอดขายสำหรับ {comboBox1.SelectedItem} พ.ศ. {comboBox2.SelectedItem}";
                    emptyLabel.AutoSize = true;
                    emptyLabel.Font = new Font("Tahoma", 12);
                    emptyLabel.ForeColor = Color.White;
                    emptyLabel.Margin = new Padding(20);
                    flowLayoutPanel1.Controls.Add(emptyLabel);
                    return;
                }

                // 2. สร้าง Card รายงาน
                foreach (var entry in report)
                {
                    Panel card = CreateReportCard(entry);
                    flowLayoutPanel1.Controls.Add(card);
                }
            }
        }

        private Panel CreateReportCard(SalesReportEntry entry)
        {
            Panel card = new Panel();
            const int CARD_WIDTH = 970;
            const int LABEL_HEIGHT = 20;

            card.Width = CARD_WIDTH;
            card.Height = LABEL_HEIGHT + 10;
            card.Margin = new Padding(0, 2, 0, 2);
            card.BackColor = Color.FromArgb(50, 50, 50);

            Font dataFont = new Font("Tahoma", 10);

            // Layout X Positions 
            const int DATE_X = 35;
            const int BUTTON_X = 260; // 🚨 ตำแหน่งปุ่ม 'ดูรายการ'
            const int ORDERS_X = 550;
            const int AMOUNT_X = 780;

            // 1. วันที่
            Label dateLabel = new Label
            {
                Text = entry.DateOrPeriod,
                Location = new Point(DATE_X, 5),
                Font = dataFont,
                ForeColor = Color.White,
                Width = 200,
                TextAlign = ContentAlignment.MiddleLeft
            };
            card.Controls.Add(dateLabel);

            // 🚨 2. แทนที่ Label 'รายการ' ด้วย Button 'ดูรายการ'
            Button btnViewItems = new Button
            {
                Text = "ดูรายการ",
                Location = new Point(BUTTON_X, 3),
                Font = dataFont,
                Width = 180,
                Height = 25,
                // ตั้งค่าสีปุ่มให้เห็นชัดเจน
                BackColor = Color.LightGray,
                ForeColor = Color.Black
            };

            // แปลง string "dd/MM/yyyy" กลับเป็น DateTime เพื่อเก็บใน Tag
            DateTime reportDate;
            if (DateTime.TryParseExact(entry.DateOrPeriod, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out reportDate))
            {
                btnViewItems.Tag = reportDate; // เก็บวันที่จริงไว้ใน Tag
            }

            btnViewItems.Click += ButtonViewItems_Click;
            card.Controls.Add(btnViewItems);

            // 3. จำนวน (TotalOrders) - จำนวน Order ที่เกิดขึ้น
            Label ordersLabel = new Label
            {
                Text = entry.TotalOrders.ToString("N0"),
                Location = new Point(ORDERS_X, 5),
                Font = dataFont,
                ForeColor = Color.White,
                Width = 150,
                TextAlign = ContentAlignment.MiddleCenter
            };
            card.Controls.Add(ordersLabel);

            // 4. มูลค่า (TotalSalesAmount)
            Label amountLabel = new Label
            {
                Text = entry.TotalSalesAmount.ToString("N2"),
                Location = new Point(AMOUNT_X, 5),
                Font = dataFont,
                ForeColor = Color.White,
                Width = 150,
                TextAlign = ContentAlignment.MiddleRight
            };
            card.Controls.Add(amountLabel);

            return card;
        }

        /// <summary>
        /// 🚨 NEW: Event Handler เมื่อแอดมินกดปุ่ม 'ดูรายการ'
        /// </summary>
        private void ButtonViewItems_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null || btn.Tag == null) return;

            // 1. ดึงวันที่จาก Tag
            DateTime date = (DateTime)btn.Tag;

            // 2. เรียกเมธอดดึงรายละเอียดสินค้าที่ขายได้ในวันนั้น (เมธอด GetDailySalesDetails ต้องอยู่ใน DatabaseHelper.cs)
            List<DailySalesDetail> details = DatabaseHelper.GetDailySalesDetails(date);

            // 3. สร้างรายงานข้อความ
            string reportTitle = $"รายการสินค้าที่ขายได้ในวันที่ {date:dd/MM/yyyy}";
            string reportBody = "สินค้า: (จำนวน)\n\n";

            if (details.Count == 0)
            {
                reportBody += "ไม่มีรายการสินค้าที่ขายได้ในวันนี้";
            }
            else
            {
                foreach (var item in details)
                {
                    reportBody += $"- {item.ProductName}: ({item.TotalQuantitySold:N0})\n";
                }
            }

            MessageBox.Show(reportBody, reportTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ==========================================================
        // 💡 Event Handlers เดิม (คงไว้ตามเดิม)
        // ==========================================================

        private void button_Sales1_Click(object sender, EventArgs e) { }

        private void button_Add_products1_Click(object sender, EventArgs e)
        {
            AdminAdditem additemForm = new AdminAdditem();
            additemForm.Show();
            this.Hide();
        }

        private void button_warehouse1_Click(object sender, EventArgs e)
        {
            AdminWarehouse warehouseForm = new AdminWarehouse();
            warehouseForm.Show();
            this.Hide();
        }

        private void button_Product_delivery1_Click(object sender, EventArgs e)
        {
            AdminProductdelivery deliveryForm = new AdminProductdelivery();
            deliveryForm.Show();
            this.Hide();
        }

        private void button_coupon1_Click(object sender, EventArgs e)
        {
            AdminCoupon couponForm = new AdminCoupon();
            couponForm.Show();
            this.Hide();
        }

        private void button_Edit_product1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "กรุณาเลือกสินค้าที่ต้องการแก้ไขจากหน้าคลังสินค้าก่อน (AdminWarehouse)",
                "ไม่สามารถเข้าถึงได้โดยตรง",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void button_Logout1_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Close();
        }

        private void textBox_Sales_TextChanged(object sender, EventArgs e) { }
        private void textBox_Order_TextChanged(object sender, EventArgs e) { }
        private void textBox_Delivery_TextChanged(object sender, EventArgs e) { }
        private void textBox_Delivered_TextChanged(object sender, EventArgs e) { }

        // 🚨 MODIFIED: เรียกใช้ Logic เมื่อมีการเปลี่ยนเดือน
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadMonthlyReport();
        }

        // 🚨 MODIFIED: เรียกใช้ Logic เมื่อมีการเปลี่ยนปี
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadMonthlyReport();
        }

        private void pictureBox_QR_Click(object sender, EventArgs e) { }
        private void textBox14_TextChanged(object sender, EventArgs e) { }
        private void button_editpic_Click(object sender, EventArgs e) { }
        private void button_savepic_Click(object sender, EventArgs e) { }
        private void FroggyBoard1_Click(object sender, EventArgs e) { }
    }
}