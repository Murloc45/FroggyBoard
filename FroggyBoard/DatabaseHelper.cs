using MySql.Data.MySqlClient;
using System.Security.Cryptography;
using System.Text;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace FroggyBoard
{
    // ==========================================================
    // 💡 1. คลาสโมเดลสำหรับเก็บข้อมูลผู้ใช้ที่ดึงจากฐานข้อมูล
    // ==========================================================
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string FirstName
        {
            get; // ⬅️ เพิ่ม get; 
            set; // ⬅️ เพิ่ม set; 
        }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Role { get; set; }
    }

    // ==========================================================
    // 💡 2. คลาสโมเดลสำหรับเก็บข้อมูลที่อยู่จัดส่ง
    // ==========================================================
    public class ShippingAddress
    {
        public int AddressID { get; set; }
        public int UserID { get; set; }
        public string AddressLine { get; set; }
        public string RecipientFirstName { get; set; }
        public string RecipientLastName { get; set; }
        public string PhoneNumber { get; set; }
        public string Province { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public string ZipCode { get; set; }
    }

    // ==========================================================
    // 💡 3. คลาสโมเดลสำหรับเก็บข้อมูลสินค้า
    // ==========================================================
    public class Product
    {
        public int productID { get; set; }
        public string name { get; set; }
        public decimal price { get; set; }
        public string player_range { get; set; }
        public string category_name { get; set; }
        public string description { get; set; }
        public int stock_quantity { get; set; }
        public string picture1 { get; set; }
        public string picture2 { get; set; }
        public string picture3 { get; set; }
        public string picture4 { get; set; }
        public DateTime DateAdded { get; set; }
        public bool is_active { get; set; }
    }

    // ==========================================================
    // 💡 5. คลาสโมเดลสำหรับเก็บข้อมูลหมวดหมู่ (แก้ไข: ย้ายมาไว้ที่นี่)
    // ==========================================================
    public class Category
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
    }

    // ==========================================================
    // 💡 4. คลาสโมเดลสำหรับเก็บข้อมูลคูปอง
    // ==========================================================
    public partial class Coupon
    {
        public int CouponID { get; set; }
        public string CouponCode { get; set; }
        public string Description { get; set; }
        public string DiscountType { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal MinOrderAmount { get; set; }
        public int UsageLimit { get; set; }
        public int UsedCount { get; set; }
        public int MaxUsesPerUser { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string BannerImage { get; set; }
        public bool IsActive { get; set; }
    }


    public static class DatabaseHelper
    {
        // ***************************************************************
        private static readonly string connectionString = "Server=localhost;Database=boardgame;Uid=froggy_user;Pwd=Dev12345;";
        private static readonly string ImageFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProductImages");

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        // =================================================================
        // ส่วนของ User Account (Logic คงเดิม)
        // =================================================================
        public static string HashPassword(string password)
        {
            // ... (Logic คงเดิม) ...
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            string hashOfInput = HashPassword(password);
            return hashOfInput.Equals(storedHash);
        }

        public static bool UpdateUser(User user)
        {
            // ... (Logic คงเดิม) ...
            string query = @"UPDATE users SET 
                             FirstName = @fname, 
                             LastName = @lname, 
                             PhoneNumber = @phone, 
                             DateOfBirth = @dob
                             WHERE UserID = @userId";

            using (MySqlConnection connection = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, connection);

                cmd.Parameters.AddWithValue("@fname", user.FirstName);
                cmd.Parameters.AddWithValue("@lname", user.LastName);
                cmd.Parameters.AddWithValue("@phone", user.PhoneNumber);
                cmd.Parameters.AddWithValue("@dob", user.DateOfBirth);
                cmd.Parameters.AddWithValue("@userId", user.UserID);

                try
                {
                    connection.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ข้อผิดพลาดในการบันทึกข้อมูลผู้ใช้: " + ex.Message, "ข้อผิดพลาดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        public static bool UpdatePassword(int userId, string newPasswordHash)
        {
            // ... (Logic คงเดิม) ...
            string query = "UPDATE users SET PasswordHash = @hash WHERE UserID = @userId";

            using (MySqlConnection connection = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, connection);

                cmd.Parameters.AddWithValue("@hash", newPasswordHash);
                cmd.Parameters.AddWithValue("@userId", userId);

                try
                {
                    connection.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ข้อผิดพลาดในการบันทึกรหัสผ่านใหม่: " + ex.Message, "ข้อผิดพลาดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        // =================================================================
        // ส่วนของ Shipping Address (Logic คงเดิม)
        // =================================================================
        public static ShippingAddress GetShippingAddressByUserID(int userId)
        {
            // ... (Logic คงเดิม) ...
            ShippingAddress address = null;
            string query = @"SELECT AddressID, AddressLine, RecipientFirstName, RecipientLastName, PhoneNumber, Province, City, District, ZipCode 
                             FROM shipping_addresses 
                             WHERE UserID = @userId 
                             LIMIT 1";

            using (MySqlConnection connection = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@userId", userId);

                try
                {
                    connection.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            address = new ShippingAddress
                            {
                                AddressID = reader.GetInt32("AddressID"),
                                UserID = userId,
                                AddressLine = reader.GetString("AddressLine"),
                                RecipientFirstName = reader.GetString("RecipientFirstName"),
                                RecipientLastName = reader.GetString("RecipientLastName"),
                                PhoneNumber = reader.GetString("PhoneNumber"),
                                Province = reader.GetString("Province"),
                                City = reader.GetString("City"),
                                District = reader.GetString("District"),
                                ZipCode = reader.GetString("ZipCode")
                            };
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ข้อผิดพลาดในการดึงข้อมูลที่อยู่: " + ex.Message, "ข้อผิดพลาดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return address;
        }

        public static bool UpdateShippingAddress(ShippingAddress address)
        {
            // ... (Logic คงเดิม) ...
            string query = @"UPDATE shipping_addresses 
                             SET AddressLine = @addressLine, 
                             RecipientFirstName = @fname, 
                             RecipientLastName = @lname, 
                             PhoneNumber = @phone, 
                             Province = @province, 
                             City = @city, 
                             District = @district, 
                             ZipCode = @zipcode 
                             WHERE AddressID = @addressId";

            using (MySqlConnection connection = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, connection);

                cmd.Parameters.AddWithValue("@addressLine", address.AddressLine);
                cmd.Parameters.AddWithValue("@fname", address.RecipientFirstName);
                cmd.Parameters.AddWithValue("@lname", address.RecipientLastName);
                cmd.Parameters.AddWithValue("@phone", address.PhoneNumber);
                cmd.Parameters.AddWithValue("@province", address.Province);
                cmd.Parameters.AddWithValue("@city", address.City);
                cmd.Parameters.AddWithValue("@district", address.District);
                cmd.Parameters.AddWithValue("@zipcode", address.ZipCode);
                cmd.Parameters.AddWithValue("@addressId", address.AddressID);

                try
                {
                    connection.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ข้อผิดพลาดในการบันทึกที่อยู่: " + ex.Message, "ข้อผิดพลาดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        // =================================================================
        // ส่วนของ Banner Setting (Logic คงเดิม)
        // =================================================================

        // 🟢 เมธอดสำหรับดึง Path ของแบนเนอร์ทั้งหมด
        public static List<string> GetAllBannerPaths()
        {
            // ... (Logic คงเดิม) ...
            List<string> paths = new List<string>();
            string query = "SELECT pic1_path, pic2_path, pic3_path, pic4_path FROM banner_paths WHERE banner_id = 1";

            using (MySqlConnection connection = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, connection);
                try
                {
                    connection.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            paths.Add(reader.GetString("pic1_path"));
                            paths.Add(reader.GetString("pic2_path"));
                            paths.Add(reader.GetString("pic3_path"));
                            paths.Add(reader.GetString("pic4_path"));
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ข้อผิดพลาดในการดึง Path แบนเนอร์จากฐานข้อมูล: " + ex.Message, "ข้อผิดพลาดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return paths;
        }

        // 🟢 เมธอดสำหรับอัปเดต Path ของแบนเนอร์ทั้งหมดในครั้งเดียว
        public static bool UpdateAllBannerPaths(List<string> newPaths)
        {
            // ... (Logic คงเดิม) ...
            if (newPaths == null || newPaths.Count != 4) return false;

            string query = @"UPDATE banner_paths SET 
                             pic1_path = @p1, 
                             pic2_path = @p2, 
                             pic3_path = @p3, 
                             pic4_path = @p4 
                             WHERE banner_id = 1";

            using (MySqlConnection connection = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@p1", newPaths[0]);
                cmd.Parameters.AddWithValue("@p2", newPaths[1]);
                cmd.Parameters.AddWithValue("@p3", newPaths[2]);
                cmd.Parameters.AddWithValue("@p4", newPaths[3]);

                try
                {
                    connection.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ข้อผิดพลาดในการบันทึก Path แบนเนอร์ลงฐานข้อมูล: " + ex.Message, "ข้อผิดพลาดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        // 🟢 NEW: เมธอดสำหรับดึงหมวดหมู่ทั้งหมด (ใช้ใน AdminEditProduct)
        public static List<Category> GetAllCategories()
        {
            // ... (Logic คงเดิม) ...
            List<Category> categories = new List<Category>();
            string query = "SELECT CategoryID, CategoryName FROM categories ORDER BY CategoryName ASC";

            using (MySqlConnection connection = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, connection);
                try
                {
                    connection.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            categories.Add(new Category
                            {
                                CategoryID = reader.GetInt32("CategoryID"),
                                CategoryName = reader.GetString("CategoryName")
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ข้อผิดพลาดในการดึงข้อมูลหมวดหมู่: " + ex.Message, "ข้อผิดพลาดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return categories;
        }

        // 🟢 NEW: เมธอดสำหรับเพิ่มหมวดหมู่
        public static bool AddCategory(string categoryName)
        {
            // ... (Logic คงเดิม) ...
            string query = "INSERT INTO categories (CategoryName) VALUES (@name)";
            using (MySqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", categoryName.Trim());
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (MySqlException ex) when (ex.Number == 1062)
                {
                    MessageBox.Show($"หมวดหมู่ '{categoryName}' มีอยู่แล้ว", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ข้อผิดพลาดในการเพิ่มหมวดหมู่: " + ex.Message, "ข้อผิดพลาดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        // 🟢 NEW: เมธอดสำหรับลบหมวดหมู่
        public static bool RemoveCategory(int categoryId)
        {
            // ... (Logic คงเดิม) ...
            string query = "DELETE FROM categories WHERE CategoryID = @id";
            using (MySqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", categoryId);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("ไม่พบหมวดหมู่ที่ต้องการลบ", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }
                catch (MySqlException ex) when (ex.Number == 1451)
                {
                    MessageBox.Show("ไม่สามารถลบหมวดหมู่ได้ เนื่องจากยังมีสินค้าที่ใช้หมวดหมู่นี้อยู่ กรุณาแก้ไขสินค้าเหล่านั้นก่อน", "ข้อจำกัดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ข้อผิดพลาดในการลบหมวดหมู่: " + ex.Message, "ข้อผิดพลาดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }


        // =================================================================
        // ส่วนของ Product (Logic คงเดิม)
        // =================================================================
        private static string CopyImageFile(string sourceFilePath, int productID, int imageIndex)
        {
            // ... (Logic คงเดิม) ...
            if (string.IsNullOrEmpty(sourceFilePath) || !File.Exists(sourceFilePath))
            {
                return string.Empty;
            }

            if (!Directory.Exists(ImageFolderPath))
            {
                Directory.CreateDirectory(ImageFolderPath);
            }

            string fileExtension = Path.GetExtension(sourceFilePath);
            string newFileName = $"product_{productID}_{imageIndex}{fileExtension}";
            string destinationPath = Path.Combine(ImageFolderPath, newFileName);

            File.Copy(sourceFilePath, destinationPath, true);
            return newFileName;
        }

        // 🟢 METHOD: อัปเดตข้อมูลสินค้าในตาราง 'stock'
        public static bool UpdateProduct(Product product) // 🟢 แก้ไข Signature: รับ Product
        {
            // ... (Logic คงเดิม) ...
            string query = @"
            UPDATE stock SET 
                name = @name, 
                price = @price, 
                player_range = @player_range,
                category_name = @category_name,
                description = @description,
                stock_quantity = @stock_quantity,
                picture1 = @picture1,
                picture2 = @picture2,
                picture3 = @picture3,
                picture4 = @picture4,
                is_active = @is_active  
            WHERE productID = @productID";

            using (MySqlConnection connection = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, connection);

                cmd.Parameters.AddWithValue("@productID", product.productID);
                cmd.Parameters.AddWithValue("@name", product.name);
                cmd.Parameters.AddWithValue("@price", product.price);
                cmd.Parameters.AddWithValue("@player_range", product.player_range);
                cmd.Parameters.AddWithValue("@category_name", product.category_name);
                cmd.Parameters.AddWithValue("@description", product.description);
                cmd.Parameters.AddWithValue("@stock_quantity", product.stock_quantity);
                cmd.Parameters.AddWithValue("@picture1", product.picture1);
                cmd.Parameters.AddWithValue("@picture2", product.picture2);
                cmd.Parameters.AddWithValue("@picture3", product.picture3);
                cmd.Parameters.AddWithValue("@picture4", product.picture4);
                cmd.Parameters.AddWithValue("@is_active", product.is_active);

                try
                {
                    connection.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ข้อผิดพลาดในการบันทึกข้อมูลสินค้า: " + ex.Message, "ข้อผิดพลาดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        public static Product GetProductByID(int productID) // 🟢 แก้ไข Signature: คืนค่า Product
        {
            // ... (Logic คงเดิม) ...
            Product product = null;
            // 🚨 แก้ไข: เปลี่ยนชื่อตารางจาก 'product' เป็น 'stock'
            string query = @"SELECT * FROM stock WHERE productID = @productID";

            using (MySqlConnection connection = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@productID", productID);

                try
                {
                    connection.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            product = new Product
                            {
                                productID = reader.GetInt32("productID"),
                                name = reader.GetString("name"),
                                price = reader.GetDecimal("price"),
                                player_range = reader.GetString("player_range"),
                                category_name = reader.GetString("category_name"),
                                description = reader.GetString("description"),
                                stock_quantity = reader.GetInt32("stock_quantity"),
                                picture1 = reader.GetString("picture1"),
                                picture2 = reader.GetString("picture2"),
                                picture3 = reader.GetString("picture3"),
                                picture4 = reader.GetString("picture4"),
                                DateAdded = reader.GetDateTime("DateAdded"),
                                is_active = reader.GetBoolean("is_active")
                            };
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ข้อผิดพลาดในการดึงข้อมูลสินค้า: " + ex.Message, "ข้อผิดพลาดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return product;
        }

        // 🟢 METHOD: เพิ่มสินค้าใหม่ (CREATE)
        public static bool AddProduct(Product product) // 🟢 แก้ไข Signature: รับ Product
        {
            // ... (Logic คงเดิม) ...
            string query = @"INSERT INTO stock (name, price, player_range, category_name, description, stock_quantity, picture1, picture2, picture3, picture4, DateAdded, is_active)
                             VALUES (@name, @price, @player_range, @category_name, @description, @stock_quantity, @pic1, @pic2, @pic3, @pic4, @dateAdded, @isActive);
                             SELECT LAST_INSERT_ID();";

            using (MySqlConnection connection = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, connection);

                cmd.Parameters.AddWithValue("@name", product.name);
                cmd.Parameters.AddWithValue("@price", product.price);
                cmd.Parameters.AddWithValue("@player_range", product.player_range);
                cmd.Parameters.AddWithValue("@category_name", product.category_name);
                cmd.Parameters.AddWithValue("@description", product.description);
                cmd.Parameters.AddWithValue("@stock_quantity", product.stock_quantity);
                cmd.Parameters.AddWithValue("@dateAdded", DateTime.Now);
                cmd.Parameters.AddWithValue("@isActive", true);

                cmd.Parameters.AddWithValue("@pic1", string.Empty);
                cmd.Parameters.AddWithValue("@pic2", string.Empty);
                cmd.Parameters.AddWithValue("@pic3", string.Empty);
                cmd.Parameters.AddWithValue("@pic4", string.Empty);


                try
                {
                    connection.Open();

                    object result = cmd.ExecuteScalar();
                    int newProductID = Convert.ToInt32(result);

                    string newPic1 = CopyImageFile(product.picture1, newProductID, 1);
                    string newPic2 = CopyImageFile(product.picture2, newProductID, 2);
                    string newPic3 = CopyImageFile(product.picture3, newProductID, 3);
                    string newPic4 = CopyImageFile(product.picture4, newProductID, 4);

                    string updateQuery = @"UPDATE stock SET picture1 = @pic1, picture2 = @pic2, picture3 = @pic3, picture4 = @pic4
                                             WHERE productID = @productID";
                    MySqlCommand updateCmd = new MySqlCommand(updateQuery, connection);

                    updateCmd.Parameters.AddWithValue("@pic1", newPic1);
                    updateCmd.Parameters.AddWithValue("@pic2", newPic2);
                    updateCmd.Parameters.AddWithValue("@pic3", newPic3);
                    updateCmd.Parameters.AddWithValue("@pic4", newPic4);
                    updateCmd.Parameters.AddWithValue("@productID", newProductID);

                    updateCmd.ExecuteNonQuery();

                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ข้อผิดพลาดในการเพิ่ม/บันทึกรูปภาพสินค้าลงตาราง 'stock': " + ex.Message, "ข้อผิดพลาดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        // 🚨 แก้ไข: เปลี่ยนให้รับ 3 พารามิเตอร์ใหม่ (Keyword, Categories, SortOrder)
        public static List<Product> GetAllActiveProducts(string searchKeyword = "", List<string> selectedCategories = null, string sortOrder = "DATE") // 🟢 แก้ไข Signature: คืนค่า List<Product>
        {
            // ... (Logic คงเดิม) ...
            List<Product> products = new List<Product>();

            string query = @"SELECT * FROM stock WHERE is_active = 1";

            using (MySqlConnection connection = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = connection;

                if (!string.IsNullOrEmpty(searchKeyword))
                {
                    query += " AND (name LIKE @keyword OR description LIKE @keyword)";
                    cmd.Parameters.AddWithValue("@keyword", $"%{searchKeyword}%");
                }

                if (selectedCategories != null && selectedCategories.Count > 0)
                {
                    var categoryParams = selectedCategories.Select((cat, index) => $"@cat{index}").ToList();
                    query += $" AND category_name IN ({string.Join(",", categoryParams)})";

                    for (int i = 0; i < selectedCategories.Count; i++)
                    {
                        cmd.Parameters.AddWithValue($"@cat{i}", selectedCategories[i]);
                    }
                }

                string orderByClause = " ORDER BY DateAdded DESC";

                if (sortOrder == "PRICE_ASC")
                {
                    orderByClause = " ORDER BY price ASC";
                }
                else if (sortOrder == "PRICE_DESC")
                {
                    orderByClause = " ORDER BY price DESC";
                }

                query += orderByClause;
                cmd.CommandText = query;

                try
                {
                    connection.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products.Add(new Product
                            {
                                productID = reader.GetInt32("productID"),
                                name = reader.GetString("name"),
                                price = reader.GetDecimal("price"),
                                player_range = reader.GetString("player_range"),
                                category_name = reader.GetString("category_name"),
                                description = reader.GetString("description"),
                                stock_quantity = reader.GetInt32("stock_quantity"),
                                picture1 = reader.GetString("picture1"),
                                picture2 = reader.GetString("picture2"),
                                picture3 = reader.GetString("picture3"),
                                picture4 = reader.GetString("picture4"),
                                DateAdded = reader.GetDateTime("DateAdded"),
                                is_active = reader.GetBoolean("is_active")
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ข้อผิดพลาดในการดึงข้อมูลสินค้าจากตาราง 'stock': " + ex.Message, "ข้อผิดพลาดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return products;
                }
            }
            return products;
        }


        public class Order
        {
            public int OrderID { get; set; }
            public int UserID { get; set; }
            public DateTime OrderDate { get; set; }
            public decimal TotalAmount { get; set; } // ยอดรวมที่จ่ายจริง (รวม VAT)
            public decimal DiscountAmount { get; set; } // ยอดส่วนลด
            public string ShippingAddressDetail { get; set; } // เก็บรายละเอียดที่อยู่เป็น string
            public string RecipientName { get; set; }
            public string RecipientPhone { get; set; }
            public string Status { get; set; } // เช่น "กำลังดำเนินการ", "จัดส่งแล้ว", "ยกเลิก"
            public string PaymentEvidenceFileName { get; set; }
        }

        // 💡 โมเดลสำหรับรายละเอียดสินค้าในแต่ละ Order
        public class OrderItem
        {
            public int OrderItemID { get; set; }
            public int OrderID { get; set; }
            public int ProductID { get; set; }
            public string ProductName { get; set; }
            public decimal UnitPrice { get; set; }
            public int Quantity { get; set; }
        }

        public static bool SaveOrderToDatabase(Order order, List<CartItem> cartItems)
        {
            // 🚨 แก้ไข 1: ใช้ Backtick (`order`) เพื่อป้องกัน SQL Keyword Error
            // 🚨 แก้ไข 2: เปลี่ยนชื่อคอลัมน์เป็น PaymentEvidenceFileName
            string orderQuery = @"
        INSERT INTO `order` (UserID, OrderDate, TotalAmount, DiscountAmount, ShippingAddressDetail, RecipientName, RecipientPhone, Status, PaymentEvidenceFileName)
        VALUES (@UserID, NOW(), @Total, @Discount, @AddressDetail, @RName, @RPhone, @Status, @EvidenceFile);
        SELECT LAST_INSERT_ID();";

            // 💡 itemQuery ไม่จำเป็นต้องแก้ เพราะชื่อตาราง 'order_items' ไม่ใช่ Keyword
            string itemQuery = @"
        INSERT INTO order_items (OrderID, ProductID, ProductName, UnitPrice, Quantity)
        VALUES (@OrderID, @ProductID, @PName, @UPrice, @Quantity);";

            using (MySqlConnection conn = GetConnection())
            {
                conn.Open();
                MySqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // 1. บันทึก Order หลัก
                    MySqlCommand orderCmd = new MySqlCommand(orderQuery, conn, transaction);
                    orderCmd.Parameters.AddWithValue("@UserID", order.UserID);
                    orderCmd.Parameters.AddWithValue("@Total", order.TotalAmount);
                    orderCmd.Parameters.AddWithValue("@Discount", order.DiscountAmount);
                    orderCmd.Parameters.AddWithValue("@AddressDetail", order.ShippingAddressDetail);
                    orderCmd.Parameters.AddWithValue("@RName", order.RecipientName);
                    orderCmd.Parameters.AddWithValue("@RPhone", order.RecipientPhone);
                    orderCmd.Parameters.AddWithValue("@Status", order.Status);

                    // 🚨 แก้ไข 3: ใช้ค่าจาก order.PaymentEvidenceFileName
                    orderCmd.Parameters.AddWithValue("@EvidenceFile", order.PaymentEvidenceFileName);

                    int orderId = Convert.ToInt32(orderCmd.ExecuteScalar());

                    // 2. บันทึก Order Items
                    foreach (var item in cartItems)
                    {
                        MySqlCommand itemCmd = new MySqlCommand(itemQuery, conn, transaction);
                        itemCmd.Parameters.AddWithValue("@OrderID", orderId);
                        itemCmd.Parameters.AddWithValue("@ProductID", item.ProductID);
                        itemCmd.Parameters.AddWithValue("@PName", item.Name);
                        itemCmd.Parameters.AddWithValue("@UPrice", item.UnitPrice);
                        itemCmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                        itemCmd.ExecuteNonQuery();
                    }

                    // 3. Commit Transaction
                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    // 4. Rollback หากเกิดข้อผิดพลาด
                    transaction.Rollback();
                    MessageBox.Show("ข้อผิดพลาดในการบันทึกคำสั่งซื้อ: " + ex.Message, "ข้อผิดพลาดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        public static List<Order> GetOrdersByUserID(int userId)
        {
            List<Order> orders = new List<Order>();
            string query = "SELECT * FROM `order` WHERE UserID = @UserID ORDER BY OrderDate DESC";

            using (MySqlConnection conn = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userId);

                try
                {
                    conn.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            orders.Add(new Order
                            {
                                OrderID = reader.GetInt32("OrderID"),
                                UserID = reader.GetInt32("UserID"),
                                OrderDate = reader.GetDateTime("OrderDate"),
                                TotalAmount = reader.GetDecimal("TotalAmount"),
                                DiscountAmount = reader.GetDecimal("DiscountAmount"),
                                ShippingAddressDetail = reader.GetString("ShippingAddressDetail"),
                                RecipientName = reader.GetString("RecipientName"),
                                RecipientPhone = reader.GetString("RecipientPhone"),
                                Status = reader.GetString("Status")
                                // ไม่ดึง PaymentEvidenceFile มาก็ได้ถ้าไม่จำเป็นต้องแสดง
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ข้อผิดพลาดในการดึงประวัติคำสั่งซื้อ: " + ex.Message, "ข้อผิดพลาดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return orders;
        }


        public static List<OrderItem> GetOrderItemsByOrderID(int orderId)
        {
            List<OrderItem> items = new List<OrderItem>();
            string query = "SELECT * FROM order_items WHERE OrderID = @OrderID";

            using (MySqlConnection conn = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@OrderID", orderId);

                try
                {
                    conn.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            items.Add(new OrderItem
                            {
                                OrderItemID = reader.GetInt32("OrderItemID"),
                                OrderID = reader.GetInt32("OrderID"),
                                ProductID = reader.GetInt32("ProductID"),
                                ProductName = reader.GetString("ProductName"),
                                UnitPrice = reader.GetDecimal("UnitPrice"),
                                Quantity = reader.GetInt32("Quantity")
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ข้อผิดพลาดในการดึงรายละเอียดสินค้าในคำสั่งซื้อ: " + ex.Message, "ข้อผิดพลาดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return items;
        }

        /// <summary>
        /// ดึงคูปองที่ใช้งานได้ทั้งหมดสำหรับแสดงบนหน้า Coupon.cs
        /// </summary>
        public static List<Coupon> GetActiveCoupons() // 🟢 แก้ไข Signature: คืนค่า List<Coupon>
        {
            // ... (Logic คงเดิม) ...
            List<Coupon> coupons = new List<Coupon>();
            string query = @"SELECT * FROM coupons 
                             WHERE (`ExpiryDate` IS NULL OR `ExpiryDate` > NOW()) 
                             AND (UsageLimit = 0 OR UsedCount < UsageLimit);";

            using (MySqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            coupons.Add(new Coupon
                            {
                                CouponID = reader.GetInt32("CouponID"),
                                CouponCode = reader.GetString("Code"),
                                Description = reader.GetString("Description"),
                                DiscountType = reader.GetString("DiscountType"),
                                DiscountValue = reader.GetDecimal("DiscountValue"),
                                MinOrderAmount = reader.IsDBNull(reader.GetOrdinal("MinOrderAmount")) ? 0m : reader.GetDecimal("MinOrderAmount"),
                                UsageLimit = reader.GetInt32("UsageLimit"),
                                UsedCount = reader.GetInt32("UsedCount"),
                                MaxUsesPerUser = reader.IsDBNull(reader.GetOrdinal("MaxUsesPerUser")) ? 0 : reader.GetInt32("MaxUsesPerUser"),
                                ExpiryDate = reader.IsDBNull(reader.GetOrdinal("ExpiryDate")) ? DateTime.MaxValue : reader.GetDateTime("ExpiryDate"),
                                IsActive = reader.GetBoolean("IsActive"),
                                BannerImage = reader.IsDBNull(reader.GetOrdinal("BannerImage")) ? string.Empty : reader.GetString("BannerImage")
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ข้อผิดพลาดในการดึงข้อมูลคูปอง: " + ex.Message, "ข้อผิดพลาดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return coupons;
        }

        /// <summary>
        /// ดึงคูปองตามรหัสสำหรับหน้า CartWin เพื่อตรวจสอบ
        /// </summary>

        public static bool ReduceStockQuantity(int productID, int quantityToReduce)
        {
            string query = "UPDATE stock SET stock_quantity = stock_quantity - @quantity WHERE productID = @productID AND stock_quantity >= @quantity";

            using (MySqlConnection connection = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@quantity", quantityToReduce);
                cmd.Parameters.AddWithValue("@productID", productID);

                try
                {
                    connection.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        // ถ้าเป็น 0 อาจหมายถึง ID ไม่ถูกต้อง หรือสต็อกไม่พอ (แต่ควรตรวจสอบก่อนหน้านี้แล้ว)
                        Console.WriteLine($"Warning: Product ID {productID} stock update failed or stock quantity was insufficient.");
                    }

                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ข้อผิดพลาดในการลดสต็อกสินค้า: " + ex.Message, "ข้อผิดพลาดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        public static Coupon GetCouponByCode(string couponCode, int userId) // 🟢 แก้ไข Signature: คืนค่า Coupon
        {
            // ... (Logic คงเดิม) ...
            Coupon coupon = null;
            string query = @"SELECT * FROM coupons 
                             WHERE Code = @Code 
                             AND (`ExpiryDate` IS NULL OR `ExpiryDate` > NOW()) 
                             AND (UsageLimit = 0 OR UsedCount < UsageLimit);";

            using (MySqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Code", couponCode.ToUpper());

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            coupon = new Coupon
                            {
                                CouponID = reader.GetInt32("CouponID"),
                                CouponCode = reader.GetString("Code"),
                                Description = reader.GetString("Description"),
                                DiscountType = reader.GetString("DiscountType"),
                                DiscountValue = reader.GetDecimal("DiscountValue"),
                                MinOrderAmount = reader.IsDBNull(reader.GetOrdinal("MinOrderAmount")) ? 0m : reader.GetDecimal("MinOrderAmount"),
                                UsageLimit = reader.GetInt32("UsageLimit"),
                                UsedCount = reader.GetInt32("UsedCount"),
                                MaxUsesPerUser = reader.IsDBNull(reader.GetOrdinal("MaxUsesPerUser")) ? 0 : reader.GetInt32("MaxUsesPerUser"),
                                ExpiryDate = reader.IsDBNull(reader.GetOrdinal("ExpiryDate")) ? DateTime.MaxValue : reader.GetDateTime("ExpiryDate"),
                                IsActive = reader.GetBoolean("IsActive"),
                                BannerImage = reader.IsDBNull(reader.GetOrdinal("BannerImage")) ? string.Empty : reader.GetString("BannerImage")
                            };
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ข้อผิดพลาดในการดึงข้อมูลคูปอง: " + ex.Message, "ข้อผิดพลาดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }
            }

            // 2. ตรวจสอบลิมิตการใช้ต่อผู้ใช้ (ถ้าคูปองผ่านการตรวจสอบเบื้องต้นและมีการจำกัด)
            if (coupon != null && coupon.MaxUsesPerUser > 0)
            {
                if (!CheckUserCouponUsage(coupon.CouponID, userId, coupon.MaxUsesPerUser))
                {
                    return null; // ผู้ใช้ใช้ครบตามลิมิตแล้ว
                }
            }

            return coupon;
        }

        // ... (เมธอด CheckUserCouponUsage และ RecordCouponUsage คงเดิม) ...
        private static bool CheckUserCouponUsage(int couponId, int userId, int maxUsesPerUser)
        {
            // ... (Logic คงเดิม) ...
            string query = @"SELECT COUNT(*) FROM user_coupon_usage 
                             WHERE CouponID = @CouponID AND UserID = @UserID;";

            using (MySqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CouponID", couponId);
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    int usageCount = Convert.ToInt32(cmd.ExecuteScalar());

                    if (usageCount >= maxUsesPerUser)
                    {
                        MessageBox.Show("คุณได้ใช้คูปองนี้ครบตามจำนวนที่กำหนดแล้ว", "ข้อจำกัดการใช้คูปอง", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ข้อผิดพลาดในการตรวจสอบการใช้คูปอง: " + ex.Message, "ข้อผิดพลาดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        public static void RecordCouponUsage(int couponId, int userId)
        {
            // ... (Logic คงเดิม) ...
            string usageQuery = @"INSERT INTO user_coupon_usage (UserID, CouponID, DateUsed) 
                                 VALUES (@UserID, @CouponID, NOW());";

            string updateQuery = @"UPDATE coupons SET UsedCount = UsedCount + 1 
                                   WHERE CouponID = @CouponID;";

            using (MySqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();

                    MySqlCommand cmdUsage = new MySqlCommand(usageQuery, conn);
                    cmdUsage.Parameters.AddWithValue("@UserID", userId);
                    cmdUsage.Parameters.AddWithValue("@CouponID", couponId);
                    cmdUsage.ExecuteNonQuery();

                    MySqlCommand cmdUpdate = new MySqlCommand(updateQuery, conn);
                    cmdUpdate.Parameters.AddWithValue("@CouponID", couponId);
                    cmdUpdate.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error recording coupon usage: " + ex.Message);
                }
            }
        }

        /// <summary>
        /// ดึงรายการคำสั่งซื้อหลักทั้งหมด (สำหรับแอดมิน)
        /// </summary>
        public static List<Order> GetAllOrders()
        {
            List<Order> orders = new List<Order>();
            // ดึง Order ทั้งหมด เรียงตามวันที่สั่งซื้อล่าสุดขึ้นก่อน
            string query = "SELECT * FROM `order` ORDER BY OrderDate DESC";

            using (MySqlConnection conn = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                try
                {
                    conn.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            orders.Add(new Order
                            {
                                OrderID = reader.GetInt32("OrderID"),
                                UserID = reader.GetInt32("UserID"),
                                OrderDate = reader.GetDateTime("OrderDate"),
                                TotalAmount = reader.GetDecimal("TotalAmount"),
                                DiscountAmount = reader.GetDecimal("DiscountAmount"),
                                ShippingAddressDetail = reader.GetString("ShippingAddressDetail"),
                                RecipientName = reader.GetString("RecipientName"),
                                RecipientPhone = reader.GetString("RecipientPhone"),
                                Status = reader.GetString("Status")
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ข้อผิดพลาดในการดึงรายการคำสั่งซื้อทั้งหมด: " + ex.Message, "ข้อผิดพลาดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return orders;
        }

        // ==========================================================
        // 🟢 NEW: เมธอดสำหรับ Admin (อัปเดตสถานะ)
        // ==========================================================
        /// <summary>
        /// อัปเดตสถานะคำสั่งซื้อในฐานข้อมูล
        /// </summary>
        public static bool UpdateOrderStatus(int orderId, string newStatus)
        {
            string query = "UPDATE `order` SET Status = @NewStatus WHERE OrderID = @OrderID";

            using (MySqlConnection conn = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@NewStatus", newStatus);
                cmd.Parameters.AddWithValue("@OrderID", orderId);

                try
                {
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ข้อผิดพลาดในการอัปเดตสถานะคำสั่งซื้อ: " + ex.Message, "ข้อผิดพลาดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        // ==========================================================
        // 🟢 NEW: โครงสร้างสำหรับเก็บ KPI วันนี้ (4 กล่องบน)
        // ==========================================================
        public class TodayKPIs
        {
            public decimal TotalSalesToday { get; set; }
            public int TotalOrdersToday { get; set; }
            public int OrdersPendingDelivery { get; set; } // สถานะ 'กำลังดำเนินการ'
            public int OrdersDelivered { get; set; }         // สถานะ 'จัดส่งแล้ว'
        }

        // ==========================================================
        // 🟢 NEW: โครงสร้างสำหรับเก็บรายงานรายเดือน (รายงานตาราง)
        // ==========================================================
        public class SalesReportEntry
        {
            public string DateOrPeriod { get; set; }
            public int TotalOrders { get; set; } // จำนวนคำสั่งซื้อในวันนั้น
            public int TotalItems { get; set; } // จำนวนสินค้ารวมที่ขายได้ในวันนั้น
            public decimal TotalSalesAmount { get; set; }
        }

        // ==========================================================
        // 🟢 NEW: เมธอดดึง KPI วันนี้
        // ==========================================================
        public static TodayKPIs GetTodayKPIs()
        {
            TodayKPIs kpis = new TodayKPIs();
            string todayDateCondition = "DATE(OrderDate) = DATE(NOW())";

            string query = $@"
        SELECT 
            SUM(CASE WHEN {todayDateCondition} THEN TotalAmount ELSE 0 END) AS TotalSalesToday,
            SUM(CASE WHEN {todayDateCondition} THEN 1 ELSE 0 END) AS TotalOrdersToday,
            SUM(CASE WHEN Status = 'กำลังดำเนินการ' AND {todayDateCondition} THEN 1 ELSE 0 END) AS OrdersPendingDelivery,
            SUM(CASE WHEN Status = 'จัดส่งแล้ว' AND {todayDateCondition} THEN 1 ELSE 0 END) AS OrdersDelivered
        FROM `order`;";

            using (MySqlConnection conn = GetConnection())
            {
                // 🚨 ตำแหน่งที่ถูกต้องในการประกาศ cmd: ภายในบล็อก using (conn)
                using (MySqlCommand cmd = new MySqlCommand(query, conn)) // <--- ต้องประกาศ 'cmd' ที่นี่!
                {
                    try
                    {
                        conn.Open();
                        // 🚨 แก้ไขบรรทัดเรียก Reader ให้ใช้ 'cmd' ที่ถูกประกาศใหม่
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // ... (การอ่านค่า kpis เดิม) ...
                                kpis.TotalSalesToday = reader.IsDBNull(reader.GetOrdinal("TotalSalesToday")) ? 0 : reader.GetDecimal("TotalSalesToday");
                                kpis.TotalOrdersToday = reader.IsDBNull(reader.GetOrdinal("TotalOrdersToday")) ? 0 : reader.GetInt32("TotalOrdersToday");
                                kpis.OrdersPendingDelivery = reader.IsDBNull(reader.GetOrdinal("OrdersPendingDelivery")) ? 0 : reader.GetInt32("OrdersPendingDelivery");
                                kpis.OrdersDelivered = reader.IsDBNull(reader.GetOrdinal("OrdersDelivered")) ? 0 : reader.GetInt32("OrdersDelivered");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("ข้อผิดพลาดในการดึง KPI: " + ex.Message, "ข้อผิดพลาดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                } // ปิด using(cmd)
            } // ปิด using(conn)
            return kpis;
        }

        // ==========================================================
        // 🟢 NEW: เมธอดดึงรายงานยอดขายรายวัน/รายเดือน
        // ==========================================================
        public static List<SalesReportEntry> GetMonthlySalesReport(int year, int month)
        {
            List<SalesReportEntry> report = new List<SalesReportEntry>();

            // 🚨 แก้ไข Query: ใช้ SUM(DISTINCT o.TotalAmount)
            // การใช้ DISTINCT จะรวม TotalAmount ของแต่ละ Order เพียงครั้งเดียว แม้ว่าจะมี Order_Items หลายแถวจากการ JOIN
            string query = @"
        SELECT 
            DATE(o.OrderDate) AS DateOrPeriod,
            COUNT(DISTINCT o.OrderID) AS TotalOrders,
            SUM(oi.Quantity) AS TotalItems,
            SUM(DISTINCT o.TotalAmount) AS TotalSalesAmount  -- 🚨 แก้ไขตรงนี้
        FROM `order` o
        JOIN order_items oi ON o.OrderID = oi.OrderID
        WHERE 
            YEAR(o.OrderDate) = @Year AND 
            MONTH(o.OrderDate) = @Month AND
            o.Status != 'ยกเลิก' 
        GROUP BY 
            DATE(o.OrderDate) 
        ORDER BY 
            DateOrPeriod ASC;";

            // ... (ส่วนการเชื่อมต่อและการดึงค่าเดิม) ...
            using (MySqlConnection conn = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Year", year);
                cmd.Parameters.AddWithValue("@Month", month);

                try
                {
                    conn.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            report.Add(new SalesReportEntry
                            {
                                DateOrPeriod = reader.GetDateTime("DateOrPeriod").ToString("dd/MM/yyyy"),
                                TotalOrders = reader.IsDBNull(reader.GetOrdinal("TotalOrders")) ? 0 : reader.GetInt32("TotalOrders"),
                                TotalItems = reader.IsDBNull(reader.GetOrdinal("TotalItems")) ? 0 : reader.GetInt32("TotalItems"),
                                // ใช้ TotalSalesAmount ที่ถูกรวมด้วย DISTINCT แล้ว
                                TotalSalesAmount = reader.IsDBNull(reader.GetOrdinal("TotalSalesAmount")) ? 0 : reader.GetDecimal("TotalSalesAmount")
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ข้อผิดพลาดในการดึงรายงานยอดขายรายเดือน: " + ex.Message, "ข้อผิดพลาดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return report;
        }

        public class DailySalesDetail
        {
            public string ProductName { get; set; }
            public int TotalQuantitySold { get; set; }
        }

        /// <summary>
        /// ดึงรายการสินค้าและจำนวนรวมที่ขายได้ในวันที่กำหนด
        /// </summary>
        public static List<DailySalesDetail> GetDailySalesDetails(DateTime date)
        {
            List<DailySalesDetail> details = new List<DailySalesDetail>();

            string query = @"
        SELECT 
            oi.ProductName, 
            SUM(oi.Quantity) AS TotalQuantitySold
        FROM `order` o
        JOIN order_items oi ON o.OrderID = oi.OrderID
        WHERE 
            DATE(o.OrderDate) = @Date AND
            o.Status != 'ยกเลิก' 
        GROUP BY 
            oi.ProductName
        ORDER BY 
            TotalQuantitySold DESC;";

            using (MySqlConnection conn = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Date", date.Date); // ใช้ .Date เพื่อตัดเวลา

                try
                {
                    conn.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            details.Add(new DailySalesDetail
                            {
                                ProductName = reader.GetString("ProductName"),
                                TotalQuantitySold = reader.GetInt32("TotalQuantitySold")
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ข้อผิดพลาดในการดึงรายละเอียดการขาย: " + ex.Message, "ข้อผิดพลาดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return details;
        }



        // 🟢 NEW: โครงสร้างสำหรับเก็บข้อมูลสินค้าขายดี
        public class BestsellingProduct
        {
            public int productID { get; set; }
            public string name { get; set; }
            public decimal price { get; set; }
            public string picture1 { get; set; }
            public int stock_quantity { get; set; }
            public int TotalQuantitySold { get; set; } // ยอดขายรวม
        }

        /// <summary>
        /// ดึงรายการสินค้าที่มีจำนวนสั่งซื้อรวมสูงสุด
        /// </summary>
        public static List<BestsellingProduct> GetBestsellingProducts(int limit = 8)
        {
            List<BestsellingProduct> bestsellers = new List<BestsellingProduct>();

            string query = @"
SELECT 
    p.productID, 
    p.name, 
    p.price, 
    p.picture1,
    p.stock_quantity,
    SUM(oi.Quantity) AS TotalQuantitySold
FROM stock p
JOIN order_items oi ON p.productID = oi.ProductID
WHERE p.is_active = 1  -- 🚨🚨 แก้ไขตรงนี้: จาก p.deleted = FALSE เป็น p.is_active = 1
GROUP BY p.productID, p.name, p.price, p.picture1, p.stock_quantity
ORDER BY TotalQuantitySold DESC
LIMIT @Limit;";

            using (MySqlConnection conn = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Limit", limit);

                try
                {
                    conn.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            bestsellers.Add(new BestsellingProduct
                            {
                                productID = reader.GetInt32("productID"),
                                name = reader.GetString("name"),
                                price = reader.GetDecimal("price"),
                                picture1 = reader.GetString("picture1"),
                                stock_quantity = reader.GetInt32("stock_quantity"),
                                TotalQuantitySold = reader.GetInt32("TotalQuantitySold")
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ข้อผิดพลาดในการดึงสินค้าขายดี: " + ex.Message, "ข้อผิดพลาดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return bestsellers;
        }

        internal static bool AddCoupon(Coupon newCoupon)
        {
            // 🚨 แก้ไข: INSERT ข้อมูลคูปองลงในตาราง 'coupons'
            string query = @"INSERT INTO coupons (Code, Description, DiscountType, DiscountValue, MinOrderAmount, UsageLimit, MaxUsesPerUser, ExpiryDate, IsActive, BannerImage)
                     VALUES (@Code, @Desc, @DType, @DValue, @MinOrder, @ULimit, @MaxUser, @Expiry, @IsActive, @BannerImage)";

            using (MySqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@Code", newCoupon.CouponCode);
                    cmd.Parameters.AddWithValue("@Desc", newCoupon.Description);
                    cmd.Parameters.AddWithValue("@DType", newCoupon.DiscountType);
                    cmd.Parameters.AddWithValue("@DValue", newCoupon.DiscountValue);
                    cmd.Parameters.AddWithValue("@MinOrder", newCoupon.MinOrderAmount);
                    cmd.Parameters.AddWithValue("@ULimit", newCoupon.UsageLimit);
                    cmd.Parameters.AddWithValue("@MaxUser", newCoupon.MaxUsesPerUser);
                    // 💡 ถ้า ExpiryDate เป็น DateTime.MaxValue (ไม่หมดอายุ) ให้บันทึกเป็น NULL
                    if (newCoupon.ExpiryDate == DateTime.MaxValue)
                    {
                        cmd.Parameters.AddWithValue("@Expiry", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Expiry", newCoupon.ExpiryDate.Date);
                    }
                    cmd.Parameters.AddWithValue("@IsActive", newCoupon.IsActive);
                    // 💡 บันทึก Path ของแบนเนอร์คูปอง
                    cmd.Parameters.AddWithValue("@BannerImage", newCoupon.BannerImage ?? (object)DBNull.Value);

                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (MySqlException ex) when (ex.Number == 1062) // 1062: Duplicate entry for key 'Code'
                {
                    MessageBox.Show($"รหัสคูปอง '{newCoupon.CouponCode}' ซ้ำ กรุณาใช้รหัสอื่น", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ข้อผิดพลาดในการบันทึกคูปอง: " + ex.Message, "ข้อผิดพลาดฐานข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }
    }
}