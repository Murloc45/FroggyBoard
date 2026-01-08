using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing; // ต้องมีสำหรับ Bitmap
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using System.IO; // สำหรับการจัดการไฟล์
using System.Drawing.Printing;
using static FroggyBoard.DatabaseHelper; // 🟢 เพิ่ม: สำหรับการพิมพ์
// 🚨 NEW: ต้องเพิ่มสำหรับ iTextSharp หรือ Library PDF อื่นๆ
// using iTextSharp.text; 
// using iTextSharp.text.pdf;

namespace FroggyBoard
{
    public partial class Pay : Form
    {
        // 🚨 NEW FIELDS
        private readonly int _currentUserID;
        // 🚨 _rawTotalAmount ตอนนี้คือ ยอดรวมสินค้าหลังหักส่วนลด (Discounted Total)
        private readonly decimal _rawTotalAmount;

        // 🟢 NEW FIELD: เก็บส่วนลดคูปอง
        private readonly decimal _couponDiscountAmount;

        // 🟢 NEW: ฟิลด์สำหรับเก็บหลักฐานการโอนเงินชั่วคราว
        private Image _paymentEvidenceImage = null;

        // 🟢 STATIC CONFIG: ใช้สำหรับแสดงรายละเอียดราคาเท่านั้น
        private const decimal VAT_RATE = 0.07m; // 7%

        // 🟢 NEW: ฟิลด์สำหรับเก็บข้อมูลใบเสร็จ
        private ShippingAddress _shippingAddress;
        private List<CartItem> _cartItems;


        // 🟢 NEW CONSTRUCTOR (รับยอดส่วนลดคูปอง)
        public Pay(int userId, decimal totalAmount, decimal couponDiscountAmount)
        {
            InitializeComponent();
            _currentUserID = userId;
            _rawTotalAmount = totalAmount;
            _couponDiscountAmount = couponDiscountAmount; // 🟢 เก็บยอดส่วนลด
            this.Load += new EventHandler(this.Pay_Load);
        }

        

        // 🟢 NEW: Event Load หลัก (มีการปรับปรุง)
        private void Pay_Load(object sender, EventArgs e)
        {
            // 1. คำนวณราคาทั้งหมด (รวม VAT)
            // 💡 _rawTotalAmount คือ ยอดรวมสินค้าหลังหักคูปอง
            decimal vatAmount = _rawTotalAmount * VAT_RATE;
            decimal totalPlusVat = _rawTotalAmount + vatAmount;

            // 💡 คำนวณยอดรวมสินค้าก่อนหักคูปอง (สำหรับแสดงรายละเอียด)
            decimal rawTotalBeforeCoupon = _rawTotalAmount + _couponDiscountAmount;

            // 2. แสดงผลราคาทั้งหมด
            // 💡 textBox_money_novat คือ ยอดรวมสินค้าหลังหักส่วนลด (ก่อน VAT)
            // 🚨 เราจะเปลี่ยนให้ช่องนี้แสดงยอดรวมสินค้า 'ก่อน' หักส่วนลด (rawTotalBeforeCoupon) แทน
            textBox_money_novat.Text = rawTotalBeforeCoupon.ToString("N2", CultureInfo.GetCultureInfo("th-TH"));

            // 🟢 NEW: แสดงยอดส่วนลดคูปอง
            // 🚨 สมมติว่าคุณมี TextBox ชื่อ textBox_coupon_discount_pay
            if (this.Controls.Find("textBox_coupon_discount_pay", true).FirstOrDefault() is TextBox discountBox)
            {
                // ใช้ค่า _couponDiscountAmount ที่ถูกส่งมาจาก CartWin
                discountBox.Text = _couponDiscountAmount.ToString("N2", CultureInfo.GetCultureInfo("th-TH"));
            }
            // ถ้าคุณไม่มี TextBox แยก แต่ต้องการแสดง "ราคารวมหลังส่วนลด" ในช่องอื่น:
            // ตัวอย่าง: ถ้าคุณต้องการแสดงยอดหลังส่วนลด (ก่อน VAT) ในช่องเดิม
            // textBox_money_novat.Text = _rawTotalAmount.ToString("N2", CultureInfo.GetCultureInfo("th-TH")); 

            textBox_vat.Text = vatAmount.ToString("N2", CultureInfo.GetCultureInfo("th-TH"));
            textBox_money_plus_vat.Text = totalPlusVat.ToString("N2", CultureInfo.GetCultureInfo("th-TH"));

            // 💡 ถ้าคุณอยากให้ภาพ Static ของคุณมี Mode ที่ถูกต้อง:
            pictureBox_QR.SizeMode = PictureBoxSizeMode.Zoom;

            // 🟢 เพิ่ม: โหลดข้อมูลที่อยู่จัดส่งและสินค้าในตะกร้า
            _shippingAddress = DatabaseHelper.GetShippingAddressByUserID(_currentUserID);
            _cartItems = GlobalCartManager.CartItems;

            if (_shippingAddress == null)
            {
                // คำเตือนถ้าไม่พบที่อยู่
                MessageBox.Show("ไม่พบข้อมูลที่อยู่จัดส่ง กรุณาเพิ่มข้อมูลที่อยู่ก่อน", "ข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ==========================================================
        // 1. อัปโหลดหลักฐาน (pictureBox_evidence_Click)
        // ==========================================================
        private void pictureBox_evidence_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            // จำกัดเฉพาะไฟล์รูปภาพทั่วไปที่ใช้เป็นสลิปได้
            open.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (open.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // 💡 โหลดภาพลงในฟิลด์และแสดงผล
                    _paymentEvidenceImage = Image.FromFile(open.FileName);
                    pictureBox_evidence.Image = _paymentEvidenceImage;
                    pictureBox_evidence.SizeMode = PictureBoxSizeMode.Zoom;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ไม่สามารถโหลดรูปภาพได้: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ==========================================================
        // 2. บันทึกหลักฐาน (button_save_evidence_Click)
        // ==========================================================
        private void button_save_evidence_Click(object sender, EventArgs e)
        {
            if (_paymentEvidenceImage == null)
            {
                MessageBox.Show("กรุณาอัปโหลดหลักฐานการโอนเงินก่อน", "เตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 💡 จำลองการบันทึก: ในความเป็นจริงโค้ดนี้จะอัปโหลดไปยัง Server/Database
            MessageBox.Show("บันทึกหลักฐานการชำระเงินเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ==========================================================
        // 3. เสร็จสิ้นและสร้าง PDF (button_next_check_Click)
        // ==========================================================
        private void button_next_check_Click(object sender, EventArgs e)
        {
            // ... (โค้ดตรวจสอบหลักฐานการโอนเงินเดิม) ...

            // 💡 คำนวณยอดรวมสุดท้าย (รวม VAT)
            decimal discountedTotal = _rawTotalAmount;
            decimal vatAmount = discountedTotal * VAT_RATE;
            decimal finalTotal = discountedTotal + vatAmount;

            // ***************************************************************
            // 🚨 NEW LOGIC: บันทึก Order หลักลงฐานข้อมูล
            // ***************************************************************
            string addressDetail = _shippingAddress != null
                ? $"{_shippingAddress.AddressLine}, {_shippingAddress.District}, {_shippingAddress.City}, {_shippingAddress.Province} {_shippingAddress.ZipCode}"
                : "ไม่พบที่อยู่จัดส่ง";

            Order newOrder = new Order
            {
                UserID = _currentUserID,
                TotalAmount = finalTotal,
                DiscountAmount = _couponDiscountAmount,
                RecipientName = _shippingAddress?.RecipientFirstName + " " + _shippingAddress?.RecipientLastName,
                RecipientPhone = _shippingAddress?.PhoneNumber,
                ShippingAddressDetail = addressDetail,
                Status = "กำลังดำเนินการ", // กำหนดสถานะเริ่มต้น
                PaymentEvidenceFileName = "payment_slip_placeholder.jpg" // แทนที่ด้วยชื่อไฟล์หลักฐานจริง
            };

            if (!DatabaseHelper.SaveOrderToDatabase(newOrder, _cartItems))
            {
                MessageBox.Show("ไม่สามารถบันทึกคำสั่งซื้อได้ โปรดติดต่อผู้ดูแลระบบ", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // หยุดการทำงานถ้าบันทึก Order ล้มเหลว
            }
            // ***************************************************************

            // 1. บันทึกการใช้คูปอง และลดสต็อก (ทำหลังจากบันทึก Order หลักสำเร็จ)
            if (GlobalCartManager.AppliedCoupon != null && _couponDiscountAmount > 0)
            {
                DatabaseHelper.RecordCouponUsage(GlobalCartManager.AppliedCoupon.CouponID, _currentUserID);
            }

            foreach (var item in _cartItems)
            {
                if (!DatabaseHelper.ReduceStockQuantity(item.ProductID, item.Quantity))
                {
                    MessageBox.Show($"Warning: ไม่สามารถลดสต็อกสินค้า {item.Name} ได้", "ข้อผิดพลาดสต็อก", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            // 2. สร้าง PDF ใบเสร็จ และแสดง Print Preview
            bool pdfSuccess = GenerateReceiptPDF();

            if (pdfSuccess)
            {
                PrintReceipt();

                MessageBox.Show("ทำรายการสั่งซื้อเสร็จสมบูรณ์! สร้างใบเสร็จและบันทึกไฟล์ PDF เรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 3. ล้างตะกร้าสินค้า
                GlobalCartManager.ClearCart();

                Home homeForm = new Home(_currentUserID);
                homeForm.Show();
                this.Hide();
            }
            // ... (โค้ดจัดการเมื่อ PDF ล้มเหลว) ...
        }

        // ==========================================================
        // 4. เมธอดจำลองการสร้าง PDF (ต้องใช้ Library iTextSharp)
        // ==========================================================
        private bool GenerateReceiptPDF()
        {
            // 💡 เมธอดนี้ถูกปรับเพื่อให้ใช้ข้อมูลคูปองได้ถูกต้อง แต่ยังคงเป็นการจำลองการเขียนไฟล์ .txt
            try
            {
                // ... (การดึงข้อมูล address และ cartItems เดิม) ...
                ShippingAddress address = DatabaseHelper.GetShippingAddressByUserID(_currentUserID);
                List<CartItem> cartItems = GlobalCartManager.CartItems;

                // ... (การกำหนดชื่อไฟล์และ Path เดิม) ...
                string fileName = $"Receipt_{_currentUserID}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
                string savePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "FroggyBoard_Receipts");
                Directory.CreateDirectory(savePath);
                string fullPath = Path.Combine(savePath, fileName);

                // 💡 ข้อมูลราคาสุทธิ
                decimal rawTotalBeforeCoupon = _rawTotalAmount + _couponDiscountAmount; // ราคารวมสินค้าก่อนหักคูปอง
                decimal vatAmount = _rawTotalAmount * VAT_RATE;
                decimal finalTotal = _rawTotalAmount + vatAmount; // ยอดรวมสุทธิที่จ่ายจริง

                // ********************************************
                // 🚨 แทนที่โค้ดนี้ด้วยโค้ด iTextSharp จริงๆ
                string receiptContent = $"--- ใบเสร็จชำระเงิน ---\n" +
                                        $"ผู้รับ: {address?.RecipientFirstName} {address?.RecipientLastName}\n" +
                                        $"ที่อยู่: {address?.AddressLine}, {address?.ZipCode}\n" +
                                        $"-------------------------\n" +
                                        $"รายการสินค้า ({cartItems.Count} ชิ้น):\n";

                foreach (var item in cartItems)
                {
                    receiptContent += $"- {item.Name} ({item.Quantity} ชิ้น) @ {item.UnitPrice:N2} = {item.Subtotal:N2}\n";
                }

                receiptContent += $"\nราคารวมสินค้า: {rawTotalBeforeCoupon:N2}\n";

                if (_couponDiscountAmount > 0)
                {
                    receiptContent += $"ส่วนลดคูปอง ({GlobalCartManager.AppliedCoupon?.CouponCode ?? "N/A"}): -{_couponDiscountAmount:N2}\n";
                    receiptContent += $"ราคารวมหลังส่วนลด (ก่อน VAT): {_rawTotalAmount:N2}\n";
                }

                receiptContent += $"VAT 7%: {vatAmount:N2}\n" +
                                  $"ยอดชำระสุทธิ: {finalTotal:N2}\n" +
                                  $"วันที่/เวลา: {DateTime.Now}\n" +
                                  $"-------------------------\n" +
                                  $"บันทึกไฟล์ใบเสร็จที่: {fullPath}";
                // ********************************************

                // 💡 เนื่องจากเราไม่สามารถรัน iTextSharp ได้ตรงนี้ จึงจำลองด้วยการสร้างไฟล์ .txt แทน
                File.WriteAllText(fullPath.Replace(".pdf", ".txt"), receiptContent);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("เกิดข้อผิดพลาดในการสร้างใบเสร็จ PDF: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // ==========================================================
        // 6. เมธอดสำหรับพิมพ์ใบเสร็จ (PrintDocument)
        // ==========================================================

        // ฟังก์ชันพิมพ์ใบเสร็จ (Print Preview Setup)
        private void PrintReceipt()
        {
            // ตรวจสอบว่ามีข้อมูลสำหรับพิมพ์หรือไม่
            if (_shippingAddress == null || _cartItems == null || _cartItems.Count == 0)
            {
                MessageBox.Show("ไม่พบข้อมูลการสั่งซื้อหรือที่อยู่จัดส่ง กรุณาตรวจสอบอีกครั้ง", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            PrintDocument pd = new PrintDocument();

            // 🟢 แก้ไข: กำหนดขนาดกระดาษเป็น 500x1000 (กว้าง 5 นิ้ว, สูง 10 นิ้ว)
            PaperSize pkCustomSize = new PaperSize("Receipt", 500, 1000);

            PageSettings pgSettings = new PageSettings();
            pgSettings.PaperSize = pkCustomSize;
            pgSettings.Margins = new Margins(0, 0, 0, 0);

            PrinterSettings ps = new PrinterSettings();

            pd.DefaultPageSettings = pgSettings;
            pd.PrinterSettings = ps;

            pd.PrintPage += new PrintPageEventHandler(pd_PrintPage);

            PrintPreviewDialog printPreview = new PrintPreviewDialog();
            printPreview.Document = pd;

            printPreview.UseAntiAlias = true;
            ((Form)printPreview).WindowState = FormWindowState.Maximized;

            printPreview.ShowDialog(this);
        }

        // ฟังก์ชันสำหรับวาดใบเสร็จ (Drawing Content)
        private void pd_PrintPage(object sender, PrintPageEventArgs e)
        {
            // 💡 ตั้งค่า Font ที่มักจะรองรับภาษาไทยใน Windows (Tahoma)
            Font titleFont = new Font("Tahoma", 24, FontStyle.Bold);
            Font headerFont = new Font("Tahoma", 16, FontStyle.Bold);
            Font bodyFont = new Font("Tahoma", 14);
            Font smallBodyFont = new Font("Tahoma", 12);

            float yPos = 20;
            float leftMargin = 20;
            // 🟢 ความกว้างเนื้อหาสูงสุด (500 - 20 - 20 = 460)
            float maxContentWidth = 460;
            float totalX = leftMargin + maxContentWidth;

            // ดึงข้อมูลที่จำเป็น
            decimal discountedTotal = _rawTotalAmount; // ยอดรวมสินค้าหลังหักคูปอง
            decimal vatAmount = discountedTotal * VAT_RATE;
            decimal finalTotal = discountedTotal + vatAmount;
            decimal rawTotalBeforeCoupon = discountedTotal + _couponDiscountAmount; // ยอดรวมสินค้าก่อนหักคูปอง

            // --- วาด Header ---
            StringFormat centerFormat = new StringFormat { Alignment = StringAlignment.Center };

            // ชื่อร้าน
            e.Graphics.DrawString("Froggy Board Game", titleFont, Brushes.Black, new RectangleF(leftMargin, yPos, maxContentWidth, titleFont.GetHeight(e.Graphics)), centerFormat);
            yPos += titleFont.GetHeight(e.Graphics);

            // ประเภทเอกสาร
            e.Graphics.DrawString("ใบกำกับภาษีอย่างย่อ\n(ใบรับเงิน)", headerFont, Brushes.Black, new RectangleF(leftMargin, yPos, maxContentWidth, headerFont.GetHeight(e.Graphics) * 2), centerFormat);
            yPos += headerFont.GetHeight(e.Graphics) * 2;
            e.Graphics.DrawString($"วันที่ {DateTime.Now:dd/MM/yyyy HH:mm:ss}", smallBodyFont, Brushes.Black, new RectangleF(leftMargin, yPos, maxContentWidth, smallBodyFont.GetHeight(e.Graphics)), centerFormat);
            yPos += smallBodyFont.GetHeight(e.Graphics) + 10;

            // --- รายละเอียดลูกค้า (จัดชิดซ้าย) ---
            if (_shippingAddress != null)
            {
                e.Graphics.DrawLine(Pens.Black, leftMargin, yPos, leftMargin + maxContentWidth, yPos);
                yPos += 5;
                e.Graphics.DrawString("จัดส่งถึง:", bodyFont, Brushes.Black, leftMargin, yPos);
                yPos += bodyFont.GetHeight(e.Graphics);
                e.Graphics.DrawString($"คุณ {_shippingAddress.RecipientFirstName} {_shippingAddress.RecipientLastName}", bodyFont, Brushes.Black, leftMargin, yPos);
                yPos += bodyFont.GetHeight(e.Graphics);
                e.Graphics.DrawString($"{_shippingAddress.AddressLine}, {_shippingAddress.City}, {_shippingAddress.Province} {_shippingAddress.ZipCode}", smallBodyFont, Brushes.Black, leftMargin, yPos);
                yPos += smallBodyFont.GetHeight(e.Graphics) + 5;
            }

            // --- รายการสินค้า ---
            e.Graphics.DrawLine(Pens.Black, leftMargin, yPos, leftMargin + maxContentWidth, yPos);
            yPos += 5;

            // หัวตาราง
            float qtyX = leftMargin + 300; // คอลัมน์ "จำนวน" เริ่มที่ X=300

            e.Graphics.DrawString("รายการสินค้า", headerFont, Brushes.Black, leftMargin, yPos);
            e.Graphics.DrawString("จำนวน", headerFont, Brushes.Black, qtyX, yPos, new StringFormat { Alignment = StringAlignment.Far });
            e.Graphics.DrawString("รวม(บาท)", headerFont, Brushes.Black, totalX, yPos, new StringFormat { Alignment = StringAlignment.Far });
            yPos += headerFont.GetHeight(e.Graphics) + 5;

            e.Graphics.DrawLine(Pens.Black, leftMargin, yPos, leftMargin + maxContentWidth, yPos);
            yPos += 5;

            // รายละเอียดสินค้า
            foreach (var item in _cartItems)
            {
                // 1. ชื่อสินค้า (ชิดซ้าย)
                e.Graphics.DrawString($"{item.Name}", bodyFont, Brushes.Black, leftMargin, yPos);
                yPos += bodyFont.GetHeight(e.Graphics);

                // 2. ราคาต่อหน่วย (ย่อหน้าเล็กน้อย)
                e.Graphics.DrawString($" @ {item.UnitPrice:N2}", smallBodyFont, Brushes.Black, leftMargin + 10, yPos);

                // 3. จำนวนสินค้า (ชิดขวาของคอลัมน์จำนวน)
                e.Graphics.DrawString($"{item.Quantity}", bodyFont, Brushes.Black, qtyX, yPos, new StringFormat { Alignment = StringAlignment.Far });

                // 4. ราคารวมย่อย (ชิดขวาของพื้นที่พิมพ์)
                e.Graphics.DrawString($"{item.Subtotal:N2}", bodyFont, Brushes.Black, totalX, yPos, new StringFormat { Alignment = StringAlignment.Far });

                yPos += bodyFont.GetHeight(e.Graphics) + 5;
            }

            // --- สรุปยอดรวม (ใช้พื้นที่กว้างขึ้น) ---
            e.Graphics.DrawLine(Pens.Black, leftMargin, yPos, leftMargin + maxContentWidth, yPos);
            yPos += 5;

            // 🟢 NEW: แสดงราคารวมสินค้าก่อนหักส่วนลด
            e.Graphics.DrawString("ราคารวมสินค้า", bodyFont, Brushes.Black, leftMargin, yPos);
            e.Graphics.DrawString($"{rawTotalBeforeCoupon:N2}", bodyFont, Brushes.Black, totalX, yPos, new StringFormat { Alignment = StringAlignment.Far });
            yPos += bodyFont.GetHeight(e.Graphics) + 5;

            // 🟢 NEW: แสดงส่วนลดคูปอง
            if (_couponDiscountAmount > 0)
            {
                e.Graphics.DrawString($"ส่วนลดคูปอง ({GlobalCartManager.AppliedCoupon?.CouponCode ?? "N/A"})", bodyFont, Brushes.Red, leftMargin, yPos);
                e.Graphics.DrawString($"-{_couponDiscountAmount:N2}", bodyFont, Brushes.Red, totalX, yPos, new StringFormat { Alignment = StringAlignment.Far });
                yPos += bodyFont.GetHeight(e.Graphics) + 5;

                e.Graphics.DrawLine(Pens.Black, leftMargin, yPos, leftMargin + maxContentWidth, yPos);
                yPos += 5;

                // ราคารวมหลังส่วนลด (ก่อน VAT)
                e.Graphics.DrawString("ราคารวมหลังส่วนลด (ก่อน VAT)", bodyFont, Brushes.Black, leftMargin, yPos);
                e.Graphics.DrawString($"{discountedTotal:N2}", bodyFont, Brushes.Black, totalX, yPos, new StringFormat { Alignment = StringAlignment.Far });
                yPos += bodyFont.GetHeight(e.Graphics);

            }
            else
            {
                // ถ้าไม่มีส่วนลด ราคารวมหลังส่วนลดก็คือราคารวมสินค้า
                e.Graphics.DrawString("ราคารวม (ก่อน VAT)", bodyFont, Brushes.Black, leftMargin, yPos);
                e.Graphics.DrawString($"{discountedTotal:N2}", bodyFont, Brushes.Black, totalX, yPos, new StringFormat { Alignment = StringAlignment.Far });
                yPos += bodyFont.GetHeight(e.Graphics);
            }


            // VAT 7%
            e.Graphics.DrawString($"VAT {VAT_RATE * 100:N0}%", bodyFont, Brushes.Black, leftMargin, yPos);
            e.Graphics.DrawString($"{vatAmount:N2}", bodyFont, Brushes.Black, totalX, yPos, new StringFormat { Alignment = StringAlignment.Far });
            yPos += bodyFont.GetHeight(e.Graphics);

            // ยอดชำระสุทธิ
            e.Graphics.DrawLine(Pens.Black, leftMargin, yPos, leftMargin + maxContentWidth, yPos);
            yPos += 5;

            e.Graphics.DrawString("ยอดชำระสุทธิ", headerFont, Brushes.Black, leftMargin, yPos);
            e.Graphics.DrawString($"{finalTotal:N2}", headerFont, Brushes.Black, totalX, yPos, new StringFormat { Alignment = StringAlignment.Far });
            yPos += headerFont.GetHeight(e.Graphics) + 10;

            e.Graphics.DrawLine(Pens.Black, leftMargin, yPos, leftMargin + maxContentWidth, yPos);
            yPos += 10;

            // --- Footer ---
            // 🛑 แก้ไขบรรทัดนี้: เพิ่มความสูงเป็น * 6 หรือ * 7 เพื่อรองรับหลายบรรทัด
            e.Graphics.DrawString("ติดต่อได้ที่\n123 หมู่ 16 ถนนมิตรภาพ \nตำบลในเมือง อำเภอเมือง จังหวัดขอนแก่น\nเบอร์ : 097-1818207\nขอบคุณที่ใช้บริการค่ะ\nโปรดเก็บใบเสร็จนี้ไว้เป็นหลักฐาน", smallBodyFont, Brushes.Black, new RectangleF(leftMargin, yPos, maxContentWidth, smallBodyFont.GetHeight(e.Graphics) * 6), centerFormat);

            e.HasMorePages = false;
        }


        // ==========================================================
        // 5. เมธอด Navigation และ TextChanged
        // ==========================================================

        private void FroggyBoard1_Click(object sender, EventArgs e)
        {
            // 🚨 ต้องแน่ใจว่า Form Home มี Constructor Home(int userId)
            Home homeForm = new Home(_currentUserID);
            homeForm.Show();
            this.Hide();
        }

        // 🚨 เมธอด TextChanged ที่เหลืออยู่ตาม Designer
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox_money_novat_TextChanged(object sender, EventArgs e) { }
        private void textBox_vat_TextChanged(object sender, EventArgs e) { }
        private void textBox_money_plus_vat_TextChanged(object sender, EventArgs e) { }
        private void pictureBox3_Click(object sender, EventArgs e) { }

        private void Pay_Load_1(object sender, EventArgs e)
        {

        }

        private void pictureBox_next_check_Click(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }
    }
}