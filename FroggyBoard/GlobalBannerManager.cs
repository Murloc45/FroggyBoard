using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing; // ต้องใช้สำหรับ Image
using System.Windows.Forms; // ต้องใช้สำหรับ MessageBox

namespace FroggyBoard
{
    // คลาส Static สำหรับเก็บสถานะของแบนเนอร์ทั่วทั้งแอปพลิเคชัน
    public static class GlobalBannerManager
    {
        // 🟢 List สำหรับเก็บ Path ของรูปภาพแบนเนอร์
        // 💡 เราจะใช้ List<string> เพื่อเก็บ Path ไฟล์ หรือ URL ก่อน
        public static List<string> BannerImagePaths { get; private set; } = new List<string>();

        // 🟢 Index ของรูปภาพที่กำลังแสดงในปัจจุบัน
        public static int CurrentBannerIndex { get; set; } = 0;

        // 🟢 สถานะการตั้งค่า: จริงถ้า Admin ได้ตั้งค่าแบนเนอร์แล้ว
        public static bool IsBannerConfigured { get; private set; } = false;

        // 🟢 เมธอดสำหรับตั้งค่าชุดแบนเนอร์
        public static void SetBanners(List<string> imagePaths)
        {
            if (imagePaths != null && imagePaths.Count > 0)
            {
                BannerImagePaths = imagePaths;
                CurrentBannerIndex = 0; // เริ่มจากภาพแรกเสมอ
                IsBannerConfigured = true;
            }
        }
    }
}
