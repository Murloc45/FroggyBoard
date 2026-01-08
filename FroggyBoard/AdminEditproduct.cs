using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using static FroggyBoard.DatabaseHelper;
// 🚨 เนื่องจากคลาส Product, Category อยู่ใน Namespace FroggyBoard
//    เราจะลบ 'using static FroggyBoard.DatabaseHelper;' ออก
//    และใช้ชื่อคลาส Product/Category โดยตรง

namespace FroggyBoard
{
    public partial class AdminEditproduct : Form
    {
        // 🟢 ฟิลด์เดิม
        private int productIDToEdit;
        private AdminWarehouse adminWarehouse;
        private Product _currentProduct; // 🟢 ใช้ Product โดยตรง
        private string[] _currentImageFileNames = new string[4];
        private string[] _currentImagePaths = new string[4];

        // ---------------------------------------------
        // Constructor ที่ได้รับการแก้ไข/รวม
        // ---------------------------------------------
        public AdminEditproduct()
        {
            InitializeComponent();
            LoadComboBoxItems();
        }

        public AdminEditproduct(int productIDToEdit, AdminWarehouse adminWarehouse)
        {
            InitializeComponent();
            LoadComboBoxItems();

            this.productIDToEdit = productIDToEdit;
            this.adminWarehouse = adminWarehouse;

            if (this.productIDToEdit > 0)
            {
                LoadProductData();
            }
            else
            {
                MessageBox.Show("รหัสสินค้าไม่ถูกต้อง ไม่สามารถแก้ไขได้", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // adminWarehouse.Show();
                this.Close();
            }
        }

        // ==========================================================
        // 🟢 แก้ไข: LoadComboBoxItems ดึงข้อมูลจากฐานข้อมูล
        // ==========================================================
        private void LoadComboBoxItems()
        {
            // 1. โหลดหมวดหมู่สินค้า (ดึงจาก DB)
            comboBox_categories.Items.Clear();

            // 🟢 แก้ไข: ใช้คลาส Category โดยตรง
            List<Category> categories = DatabaseHelper.GetAllCategories();

            foreach (var cat in categories)
            {
                comboBox_categories.Items.Add(cat.CategoryName);
            }

            // ตั้งค่าให้เลือกรายการแรกสุด (ถ้ามี)
            if (comboBox_categories.Items.Count > 0 && comboBox_categories.SelectedIndex == -1)
            {
                comboBox_categories.SelectedIndex = 0;
            }

            // 2. โหลดจำนวนผู้เล่น (ตามโค้ดเดิมของคุณ)
            comboBox_number.Items.Clear();
            comboBox_number.Items.Add("1-2");
            comboBox_number.Items.Add("2-4");
            comboBox_number.Items.Add("2-6");
            comboBox_number.Items.Add("2-8");
            comboBox_number.Items.Add("3-4");
            comboBox_number.Items.Add("4-6");
            comboBox_number.Items.Add("4-8");
            comboBox_number.Items.Add("8+");
        }

        // ==========================================================
        // 🟢 Event Handler สำหรับปุ่ม "จัดการหมวดหมู่" (button1_Click_1)
        // ==========================================================
        private void button1_Click_1(object sender, EventArgs e)
        {
            AdminManageCategories manageCategoriesForm = new AdminManageCategories();
            manageCategoriesForm.ShowDialog();
            LoadComboBoxItems();
           
            if (_currentProduct != null)
            {
                SetComboBoxSelectedItem(comboBox_categories, _currentProduct.category_name);
            }
        }

        // ==========================================================
        // เมธอดอื่นๆ ที่เหลือ (คง Logic และชื่อเดิมของคุณไว้ทั้งหมด)
        // ==========================================================
        private void LoadProductData()
        {
            _currentProduct = DatabaseHelper.GetProductByID(this.productIDToEdit); // 🟢 DatabaseHelper.GetProductByID ต้องคืนค่า Product

            if (_currentProduct == null)
            {
                MessageBox.Show("ไม่พบข้อมูลสินค้าที่ต้องการแก้ไขในฐานข้อมูล", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // adminWarehouse.Show();
                this.Close();
                return;
            }

            // 1. เก็บชื่อไฟล์รูปภาพเดิมไว้ในฟิลด์
            _currentImageFileNames[0] = _currentProduct.picture1;
            _currentImageFileNames[1] = _currentProduct.picture2;
            _currentImageFileNames[2] = _currentProduct.picture3;
            _currentImageFileNames[3] = _currentProduct.picture4;

            // 2. แสดงข้อมูลใน Controls (2, 3, 5, 6, 7)
            textBox_Product_name.Text = _currentProduct.name;
            textBox_Product_price.Text = _currentProduct.price.ToString("N2");
            textBox_Product_details.Text = _currentProduct.description;
            textBox_Number.Text = _currentProduct.stock_quantity.ToString();

            SetComboBoxSelectedItem(comboBox_categories, _currentProduct.category_name);
            SetComboBoxSelectedItem(comboBox_number, _currentProduct.player_range);

            // 3. โหลดรูปภาพ (1)
            LoadImageIntoPictureBox(pictureBox01, _currentProduct.picture1, 0);
            LoadImageIntoPictureBox(pictureBox02, _currentProduct.picture2, 1);
            LoadImageIntoPictureBox(pictureBox03, _currentProduct.picture3, 2);
            LoadImageIntoPictureBox(pictureBox04, _currentProduct.picture4, 3);

            // 💡 6. เปิด Scrollbar สำหรับรายละเอียดสินค้า
            textBox_Product_details.ScrollBars = ScrollBars.Vertical;
        }

        private void UploadImage(PictureBox pictureBox, int index)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Image Files|*.jpg;*.jpeg;*.png";

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                // 1. เก็บ Path ไฟล์ชั่วคราวไว้ในฟิลด์ _currentImagePaths
                _currentImagePaths[index] = openFile.FileName;

                // 2. แสดงรูปภาพใน PictureBox
                pictureBox.Image = Image.FromFile(openFile.FileName);
                pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private void pictureBox01_Click(object sender, EventArgs e)
        {
            UploadImage(pictureBox01, 0);
        }

        private void pictureBox02_Click(object sender, EventArgs e)
        {
            UploadImage(pictureBox02, 1);
        }

        private void pictureBox03_Click(object sender, EventArgs e)
        {
            UploadImage(pictureBox03, 2);
        }

        private void pictureBox04_Click(object sender, EventArgs e)
        {
            UploadImage(pictureBox04, 3);
        }


        private void button_Reduce_number_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox_Number.Text, out int currentStock) && currentStock > 0)
            {
                textBox_Number.Text = (currentStock - 1).ToString();
            }
        }

        private void button_Add_number_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox_Number.Text, out int currentStock))
            {
                textBox_Number.Text = (currentStock + 1).ToString();
            }
        }

        private void button_Add_products_Click(object sender, EventArgs e)
        {
            UpdateProductChanges();

            AdminWarehouse warehouseForm = new AdminWarehouse();
            warehouseForm.Show();
            this.Hide();
        }

        private void UpdateProductChanges()
        {
            // 1. ตรวจสอบและดึงข้อมูลจาก Controls (2, 3, 4, 5, 6, 7, 9)
            if (!ValidateInput()) return;

            // 2. สร้าง Product Object สำหรับการอัปเดต
            Product updatedProduct = new Product
            {
                productID = this.productIDToEdit,
                name = textBox_Product_name.Text.Trim(),
                price = decimal.Parse(textBox_Product_price.Text),
                player_range = comboBox_number.SelectedItem.ToString(),
                category_name = comboBox_categories.SelectedItem.ToString(),
                description = textBox_Product_details.Text.Trim(),
                stock_quantity = int.Parse(textBox_Number.Text),
                is_active = true,
            };

            // 3. จัดการรูปภาพใหม่/เดิม และใส่ชื่อไฟล์ลงใน updatedProduct
            string[] newFilenames = SaveImagesAndGetFilenames();
            updatedProduct.picture1 = newFilenames[0];
            updatedProduct.picture2 = newFilenames[1];
            updatedProduct.picture3 = newFilenames[2];
            updatedProduct.picture4 = newFilenames[3];

            // 4. เรียก DatabaseHelper เพื่ออัปเดต
            // 🟢 DatabaseHelper.UpdateProduct ต้องรับ Product
            if (DatabaseHelper.UpdateProduct(updatedProduct))
            {
                MessageBox.Show("แก้ไขข้อมูลสินค้าสำเร็จ!", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // adminWarehouse.LoadProducts();
                this.Close();
            }
            else
            {
                MessageBox.Show("เกิดข้อผิดพลาดในการบันทึกข้อมูล", "ล้มเหลว", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(textBox_Product_name.Text) ||
                string.IsNullOrWhiteSpace(textBox_Product_price.Text) ||
                comboBox_categories.SelectedIndex == -1 ||
                comboBox_number.SelectedIndex == -1)
            {
                MessageBox.Show("กรุณากรอกข้อมูล ชื่อ, ราคา, หมวดหมู่, และจำนวนผู้เล่น ให้ครบถ้วน", "ข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!decimal.TryParse(textBox_Product_price.Text, out _) || !int.TryParse(textBox_Number.Text, out _))
            {
                MessageBox.Show("กรุณากรอกข้อมูล ราคา และ จำนวนสินค้า ให้เป็นตัวเลขที่ถูกต้อง", "รูปแบบข้อมูลไม่ถูกต้อง", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private string[] SaveImagesAndGetFilenames()
        {
            string[] finalFilenames = new string[4];
            string productIDString = this.productIDToEdit.ToString();
            string targetFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProductImages");

            // สร้างโฟลเดอร์ถ้าไม่มี
            if (!Directory.Exists(targetFolder))
            {
                Directory.CreateDirectory(targetFolder);
            }

            for (int i = 0; i < 4; i++)
            {
                if (!string.IsNullOrEmpty(_currentImagePaths[i]))
                {
                    // มีการอัพโหลดรูปภาพใหม่
                    string originalExtension = Path.GetExtension(_currentImagePaths[i]);
                    // สร้างชื่อไฟล์ใหม่: [productID]_[ลำดับ].jpg/png
                    string newFileName = $"{productIDString}_{i + 1}{originalExtension}";
                    string finalPath = Path.Combine(targetFolder, newFileName);

                    try
                    {
                        // 1. ลบไฟล์เก่าถ้ามี (ตามชื่อไฟล์ที่ดึงมาจาก DB)
                        if (!string.IsNullOrEmpty(_currentImageFileNames[i]))
                        {
                            string oldFilePath = Path.Combine(targetFolder, _currentImageFileNames[i]);
                            if (File.Exists(oldFilePath))
                            {
                                File.Delete(oldFilePath);
                            }
                        }

                        // 2. คัดลอกไฟล์ใหม่
                        File.Copy(_currentImagePaths[i], finalPath, true);
                        finalFilenames[i] = newFileName; // เก็บชื่อไฟล์ใหม่เพื่อบันทึกใน DB
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"ข้อผิดพลาดในการบันทึกรูปภาพ {newFileName}: {ex.Message}", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        finalFilenames[i] = _currentImageFileNames[i]; // ใช้ชื่อเดิมถ้าบันทึกใหม่ไม่สำเร็จ
                    }
                }
                else
                {
                    // ไม่มีรูปภาพใหม่ถูกอัพโหลด ใช้ชื่อไฟล์เดิมจากฐานข้อมูล
                    finalFilenames[i] = _currentImageFileNames[i];
                }
            }

            return finalFilenames;
        }

        private void LoadImageIntoPictureBox(PictureBox pictureBox, string fileName, int index)
        {
            if (pictureBox == null || string.IsNullOrEmpty(fileName)) return;

            // 🚨 เก็บชื่อไฟล์ที่ถูกต้องจาก DB
            _currentImageFileNames[index] = fileName;

            // (โค้ดโหลดรูปภาพเหมือนเดิม)
            string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProductImages", fileName);
            if (File.Exists(imagePath))
            {
                try
                {
                    using (var stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                    {
                        pictureBox.Image = Image.FromStream(stream);
                    }
                    pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                }
                catch (Exception) { /* Handle error or ignore lock */ }
            }
            else
            {
                pictureBox.Image = null; // ล้างรูปภาพถ้าไม่พบไฟล์
            }
        }

        private void SetComboBoxSelectedItem(ComboBox comboBox, string value)
        {
            if (comboBox.Items.Contains(value))
            {
                comboBox.SelectedItem = value;
            }
        }

        private void FroggyBoard1_Click(object sender, EventArgs e)
        {

        }

        private void button_Sales6_Click(object sender, EventArgs e)
        {
            AdminTotal totalForm = new AdminTotal();
            totalForm.Show();
            this.Hide();
        }

        private void button_Add_products6_Click(object sender, EventArgs e)
        {
            AdminAdditem additemForm = new AdminAdditem();
            additemForm.Show();
            this.Hide();
        }

        private void button_warehouse6_Click(object sender, EventArgs e)
        {
            AdminWarehouse warehouseForm = new AdminWarehouse();
            warehouseForm.Show();
            this.Hide();
        }

        private void button_Product_delivery6_Click(object sender, EventArgs e)
        {
            AdminProductdelivery deliveryForm = new AdminProductdelivery();
            deliveryForm.Show();
            this.Hide();
        }

        private void button_coupon6_Click(object sender, EventArgs e)
        {
            AdminCoupon couponForm = new AdminCoupon();
            couponForm.Show();
            this.Hide();
        }

        private void button_Edit_product6_Click(object sender, EventArgs e)
        {

        }

        private void button_Logout6_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Close();
        }


        private void textBox_Product_name_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_Product_price_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox_categories_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox_number_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox_Product_details_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }


        private void textBox_Number_TextChanged(object sender, EventArgs e)
        {

        }


        private void checkBox_sale_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void AdminEditproduct_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}