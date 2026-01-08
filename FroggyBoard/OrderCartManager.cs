using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms; // 💡 เพิ่มเพื่อใช้ MessageBox ในการแจ้งเตือน (optional)
using System; // 🟢 ต้องเพิ่ม: สำหรับการใช้ Math.Min และ DateTime

namespace FroggyBoard
{
    // ==========================================================
    // 1. คลาสโมเดลสำหรับเก็บสินค้าแต่ละรายการในตะกร้า
    // ==========================================================
    public class CartItem
    {
        public int ProductID { get; set; }
        public string Name { get; set; }
        public decimal UnitPrice { get; set; } // ราคาต่อชิ้น
        public int Quantity { get; set; }
        public string PictureFileName { get; set; } // ชื่อไฟล์รูปภาพ
        public int AvailableStock { get; set; } // 🟢 NEW: จำนวนสินค้าคงคลังที่มีอยู่

        // 💡 Property คำนวณราคารวมของรายการนี้
        public decimal Subtotal => UnitPrice * Quantity;
    }

    // ==========================================================
    // 2. คลาส Static สำหรับจัดการตะกร้าสินค้าทั่วทั้งแอปพลิเคชัน
    // ==========================================================
    public static class GlobalCartManager
    {
        // List สำหรับเก็บสินค้าในตะกร้า (เป็นหน่วยความจำชั่วคราว)
        private static List<CartItem> _cartItems = new List<CartItem>();

        // 🟢 NEW FIELD: เก็บข้อมูลคูปองที่ถูกใช้ (ใช้คลาส Coupon จาก DatabaseHelper)
        private static Coupon _appliedCoupon = null;

        public static List<CartItem> CartItems => _cartItems;

        // 🟢 NEW PROPERTY: เข้าถึงคูปองที่ใช้
        public static Coupon AppliedCoupon => _appliedCoupon;

        // ------------------------------------
        // A. เมธอดสำหรับเพิ่มสินค้า
        // ------------------------------------
        public static bool AddProductToCart(int productID, string name, decimal price, string pictureFileName, int availableStock, int quantity = 1)
        {
            if (availableStock <= 0)
            {
                MessageBox.Show("สินค้านี้หมดสต็อกแล้ว ไม่สามารถเพิ่มได้", "สินค้าหมด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // ตรวจสอบว่ามีสินค้านี้อยู่แล้วหรือไม่
            var existingItem = _cartItems.FirstOrDefault(item => item.ProductID == productID);

            if (existingItem != null)
            {
                // ถ้ามีอยู่แล้ว ให้อัปเดตจำนวน
                if (existingItem.Quantity + quantity > availableStock)
                {
                    MessageBox.Show($"เพิ่มสินค้าไม่สำเร็จ: มีสินค้าในสต็อกเพียง {availableStock} ชิ้นเท่านั้น", "จำนวนเกิน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                existingItem.Quantity += quantity;
            }
            else
            {
                // ถ้าเป็นสินค้าใหม่ ให้เพิ่มเข้าไป
                _cartItems.Add(new CartItem
                {
                    ProductID = productID,
                    Name = name,
                    UnitPrice = price,
                    Quantity = quantity,
                    PictureFileName = pictureFileName,
                    AvailableStock = availableStock
                });
            }
            return true;
        }

        // ------------------------------------
        // B. เมธอดลบสินค้า
        // ------------------------------------
        public static void RemoveProductFromCart(int productID)
        {
            _cartItems.RemoveAll(item => item.ProductID == productID);
            // 💡 ถ้ามีการลบสินค้า อาจจำเป็นต้องตรวจสอบคูปองใหม่ แต่จะทำใน ApplyCoupon/CartWin ดีกว่า
        }

        // ------------------------------------
        // C. เมธอดอัปเดตจำนวน (ใช้ใน CartWin)
        // ------------------------------------
        public static bool UpdateQuantity(int productID, int newQuantity)
        {
            var item = _cartItems.FirstOrDefault(i => i.ProductID == productID);

            if (item != null)
            {
                if (newQuantity < 0) return false; // ป้องกันจำนวนติดลบ

                // ตรวจสอบสต็อก
                if (newQuantity > item.AvailableStock)
                {
                    MessageBox.Show($"จำนวนที่สั่งซื้อเกินสต็อกที่มีอยู่ ({item.AvailableStock} ชิ้น)", "จำนวนเกิน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                item.Quantity = newQuantity;

                // ถ้าจำนวนเป็น 0 ให้ลบออกจากตะกร้าอัตโนมัติ
                if (item.Quantity == 0)
                {
                    RemoveProductFromCart(productID);
                }
                return true;
            }
            return false;
        }

        // ------------------------------------
        // D. เมธอดสำหรับคำนวณราคารวมทั้งหมด (Total)
        // ------------------------------------
        public static decimal GetCartTotal()
        {
            return _cartItems.Sum(item => item.Subtotal);
        }

        // 🟢 NEW METHOD: คำนวณส่วนลดจากคูปอง
        public static decimal CalculateDiscountAmount()
        {
            if (_appliedCoupon == null)
            {
                return 0m;
            }

            decimal total = GetCartTotal();
            decimal discount = 0m;

            // ตรวจสอบยอดสั่งซื้อขั้นต่ำอีกครั้ง (เผื่อผู้ใช้ลบสินค้าในตะกร้า)
            if (total < _appliedCoupon.MinOrderAmount)
            {
                // ยกเลิกคูปองโดยอัตโนมัติ
                _appliedCoupon = null;
                return 0m;
            }

            if (_appliedCoupon.DiscountType == "PERCENT")
            {
                // ส่วนลดเป็นเปอร์เซ็นต์ (e.g., 0.10 สำหรับ 10%)
                discount = total * _appliedCoupon.DiscountValue;
            }
            else if (_appliedCoupon.DiscountType == "FIXED")
            {
                // ส่วนลดเป็นมูลค่าคงที่ (e.g., 100.00 บาท)
                discount = Math.Min(total, _appliedCoupon.DiscountValue); // ส่วนลดสูงสุดไม่เกินราคาสินค้า
            }

            // ปัดเศษให้เหลือ 2 ตำแหน่ง
            return Math.Round(discount, 2);
        }

        // 🟢 NEW METHOD: คำนวณยอดรวมสุทธิหลังหักส่วนลด
        public static decimal GetDiscountedTotal()
        {
            return GetCartTotal() - CalculateDiscountAmount();
        }

        // 🟢 NEW METHOD: ใช้คูปอง
        /// <summary>
        /// พยายามใช้คูปองที่กำหนด
        /// </summary>
        /// <param name="couponCode">รหัสคูปองที่ผู้ใช้กรอก</param>
        /// <param name="userId">ID ผู้ใช้สำหรับตรวจสอบการใช้งานซ้ำ</param>
        /// <returns>True หากใช้คูปองสำเร็จหรือหากรหัสว่างเปล่า (ยกเลิกการใช้)</returns>
        public static bool ApplyCoupon(string couponCode, int userId)
        {
            // 1. เคลียร์คูปองเดิมก่อน
            _appliedCoupon = null;

            if (string.IsNullOrWhiteSpace(couponCode))
            {
                // ถ้าช่องว่างให้ยกเลิกการใช้คูปอง (ถือว่าสำเร็จ)
                return true;
            }

            // 2. ดึงข้อมูลคูปองจาก DatabaseHelper (มีการตรวจสอบความถูกต้องเบื้องต้น)
            // 🚨 ต้องแน่ใจว่า DatabaseHelper.GetCouponByCode มีอยู่และคืนค่า Coupon object
            Coupon coupon = DatabaseHelper.GetCouponByCode(couponCode, userId);

            if (coupon == null)
            {
                // ข้อความเตือนถูกแสดงใน DatabaseHelper.GetCouponByCode แล้ว (กรณีไม่ถูกต้อง/ใช้ครบแล้ว)
                return false;
            }

            // 3. ตรวจสอบยอดสั่งซื้อขั้นต่ำ
            decimal currentTotal = GetCartTotal();
            if (currentTotal < coupon.MinOrderAmount)
            {
                MessageBox.Show($"ยอดสั่งซื้อขั้นต่ำสำหรับคูปองนี้คือ {coupon.MinOrderAmount:N2} บาท (ยอดปัจจุบันคือ {currentTotal:N2} บาท)", "ข้อจำกัดคูปอง", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // 4. บันทึกคูปองที่ใช้ได้
            _appliedCoupon = coupon;

            string discountTypeText = coupon.DiscountType == "PERCENT" ? $"{coupon.DiscountValue * 100:N0}%" : $"{coupon.DiscountValue:N2} บาท";

            MessageBox.Show($"ใช้คูปอง {_appliedCoupon.CouponCode} ({_appliedCoupon.Description}) สำเร็จ! ส่วนลด {discountTypeText}", "ใช้คูปองสำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }


        // ------------------------------------
        // E. ล้างตะกร้า (เมื่อชำระเงินเสร็จสิ้น)
        // ------------------------------------
        public static void ClearCart()
        {
            _cartItems.Clear();
            _appliedCoupon = null; // 🟢 ล้างคูปองเมื่อเคลียร์ตะกร้า
        }
    }
}