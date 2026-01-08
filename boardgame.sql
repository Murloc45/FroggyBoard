-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Jan 08, 2026 at 03:31 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.0.30

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `boardgame`
--

-- --------------------------------------------------------

--
-- Table structure for table `banner_paths`
--

CREATE TABLE `banner_paths` (
  `banner_id` int(11) NOT NULL,
  `pic1_path` varchar(255) NOT NULL,
  `pic2_path` varchar(255) NOT NULL,
  `pic3_path` varchar(255) NOT NULL,
  `pic4_path` varchar(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `banner_paths`
--

INSERT INTO `banner_paths` (`banner_id`, `pic1_path`, `pic2_path`, `pic3_path`, `pic4_path`) VALUES
(1, 'D:\\CsharpSS3\\picture\\Bntest_.jpg', 'D:\\CsharpSS3\\picture\\BNtest.jpg', 'D:\\CsharpSS3\\picture\\Bntest___.jpg', 'D:\\CsharpSS3\\picture\\Bntest__.jpg');

-- --------------------------------------------------------

--
-- Table structure for table `categories`
--

CREATE TABLE `categories` (
  `CategoryID` int(11) NOT NULL,
  `CategoryName` varchar(100) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `categories`
--

INSERT INTO `categories` (`CategoryID`, `CategoryName`) VALUES
(2, 'ครอบครัว'),
(1, 'ดูโอ้'),
(13, 'บีตเพลง'),
(3, 'วางแผน'),
(4, 'สงคราม'),
(5, 'สยองขวัญ'),
(6, 'อุปกรณ์'),
(12, 'เหนือจินตนาการ');

-- --------------------------------------------------------

--
-- Table structure for table `coupons`
--

CREATE TABLE `coupons` (
  `CouponID` int(11) NOT NULL,
  `Code` varchar(50) NOT NULL,
  `Description` varchar(255) NOT NULL,
  `DiscountValue` decimal(10,2) NOT NULL,
  `DiscountType` varchar(10) NOT NULL,
  `ExpiryDate` datetime DEFAULT NULL,
  `UsageLimit` int(11) NOT NULL,
  `UsedCount` int(11) NOT NULL,
  `MinOrderAmount` decimal(10,2) NOT NULL DEFAULT 0.00,
  `MaxUsesPerUser` int(11) NOT NULL DEFAULT 0,
  `BannerImage` varchar(255) DEFAULT NULL,
  `IsActive` tinyint(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `coupons`
--

INSERT INTO `coupons` (`CouponID`, `Code`, `Description`, `DiscountValue`, `DiscountType`, `ExpiryDate`, `UsageLimit`, `UsedCount`, `MinOrderAmount`, `MaxUsesPerUser`, `BannerImage`, `IsActive`) VALUES
(3, 'AHHA100', '-', 100.00, 'FIXED', NULL, 0, 10, 0.00, 1, '', 1),
(4, 'CODE500L', '-', 500.00, 'FIXED', '2568-11-27 00:00:00', 0, 1, 0.00, 1, '', 1),
(5, 'CODEFREE40', 'FFF', 40.00, 'FIXED', NULL, 0, 1, 0.00, 2, '', 1);

-- --------------------------------------------------------

--
-- Table structure for table `order`
--

CREATE TABLE `order` (
  `OrderID` int(11) NOT NULL,
  `UserID` int(11) NOT NULL,
  `OrderDate` datetime NOT NULL,
  `TotalAmount` decimal(10,2) NOT NULL,
  `DiscountAmount` decimal(10,2) NOT NULL,
  `ShippingAddressDetail` varchar(500) NOT NULL,
  `RecipientName` varchar(255) NOT NULL,
  `RecipientPhone` varchar(20) DEFAULT NULL,
  `Status` varchar(50) NOT NULL DEFAULT 'กำลังดำเนินการ',
  `PaymentEvidenceFileName` varchar(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `order`
--

INSERT INTO `order` (`OrderID`, `UserID`, `OrderDate`, `TotalAmount`, `DiscountAmount`, `ShippingAddressDetail`, `RecipientName`, `RecipientPhone`, `Status`, `PaymentEvidenceFileName`) VALUES
(8, 13, '2025-12-17 01:04:08', 1583.60, 0.00, '20 หมู่ 11 บ้านแสงเจริญ, แก้งคร้อ, ช่องสามหมอ, ชัยภูมิ 36150', 'เกรียงศักดิ์ งามทรัพย์', '0616489108', 'จัดส่งแล้ว', 'payment_slip_placeholder.jpg'),
(9, 13, '2025-12-18 11:50:16', 5190.57, 100.00, '20 หมู่ 11 บ้านแสงเจริญ, แก้งคร้อ, ช่องสามหมอ, ชัยภูมิ 36150', 'เกรียงศักดิ์ งามทรัพย์', '0616489108', 'จัดส่งแล้ว', 'payment_slip_placeholder.jpg'),
(10, 13, '2025-12-18 11:50:41', 4237.20, 0.00, '20 หมู่ 11 บ้านแสงเจริญ, แก้งคร้อ, ช่องสามหมอ, ชัยภูมิ 36150', 'เกรียงศักดิ์ งามทรัพย์', '0616489108', 'กำลังดำเนินการ', 'payment_slip_placeholder.jpg'),
(11, 13, '2025-12-18 11:51:01', 14605.50, 0.00, '20 หมู่ 11 บ้านแสงเจริญ, แก้งคร้อ, ช่องสามหมอ, ชัยภูมิ 36150', 'เกรียงศักดิ์ งามทรัพย์', '0616489108', 'กำลังดำเนินการ', 'payment_slip_placeholder.jpg'),
(12, 17, '2025-12-18 11:56:19', 7383.00, 100.00, '123/4 หมู่ 5 ถ.พหลโยธิน, จตุจักร, ลาดยาว, กรุงเทพมหานคร 10900', 'สมชาย ใจดี', '0812345678', 'กำลังดำเนินการ', 'payment_slip_placeholder.jpg'),
(13, 18, '2025-12-18 11:58:58', 9817.25, 100.00, '45/1 ซอยอารีย์ 2, พญาไท, สามเสนใน, กรุงเทพมหานคร 10400', 'กัญญา พรหมมา', '0898765432', 'กำลังดำเนินการ', 'payment_slip_placeholder.jpg'),
(14, 19, '2025-12-18 12:01:37', 3338.40, 100.00, '99 ถ.นิมมานเหมินท์, เมืองเชียงใหม่, สุเทพ, เชียงใหม่ 50200', 'อานนท์ สุขสวัสดิ์', '0821112233', 'กำลังดำเนินการ', 'payment_slip_placeholder.jpg'),
(15, 20, '2025-12-18 12:06:12', 26589.50, 100.00, '888 หมู่ 1 ถ.มิตรภาพ, เมืองขอนแก่น, ในเมือง, ขอนแก่น 40000', 'วิชัย ตั้งใจเรียน', '0854445566', 'จัดส่งแล้ว', 'payment_slip_placeholder.jpg'),
(16, 21, '2025-12-18 12:08:10', 8185.50, 0.00, '12 ถ.ถลาง, เมืองภูเก็ต, ตลาดใหญ่, ภูเก็ต 83000', 'มานี รัตนวารี', '0867778899', 'จัดส่งแล้ว', 'payment_slip_placeholder.jpg'),
(17, 21, '2025-12-18 12:08:35', 5911.75, 100.00, '12 ถ.ถลาง, เมืองภูเก็ต, ตลาดใหญ่, ภูเก็ต 83000', 'มานี รัตนวารี', '0867778899', 'จัดส่งแล้ว', 'payment_slip_placeholder.jpg'),
(18, 22, '2025-12-18 12:12:45', 3060.20, 100.00, '56/7 ถ.สุขุมวิท, เมืองชลบุรี, แสนสุข, ชลบุรี 20130', 'ประเสริฐ เกิดผล', '0830001122', 'จัดส่งแล้ว', 'payment_slip_placeholder.jpg'),
(19, 22, '2025-12-18 12:12:59', 460.10, 0.00, '56/7 ถ.สุขุมวิท, เมืองชลบุรี, แสนสุข, ชลบุรี 20130', 'ประเสริฐ เกิดผล', '0830001122', 'กำลังดำเนินการ', 'payment_slip_placeholder.jpg'),
(20, 23, '2025-12-18 12:16:45', 42511.10, 100.00, '234 ถ.ราชดำเนิน, เมืองนครราชสีมา, ในเมือง, นครราชสีมา 30000', 'สุนิสา มั่นคง', '0903334455', 'กำลังดำเนินการ', 'payment_slip_placeholder.jpg'),
(21, 24, '2025-12-27 17:38:54', 1209.10, 100.00, '11/2 หมู่ 3 ถ.เพชรเกษม, ภาษีเจริญ, บางหว้า, กรุงเทพมหานคร 10160', 'ธนา รุ่งเรื่อง', '0819998877', 'จัดส่งแล้ว', 'payment_slip_placeholder.jpg'),
(22, 26, '2026-01-07 18:05:04', 25808.40, 40.00, 'Nongwang, erawan, nongprea, loei 22233', 'Ebata kosuki', '0989987677', 'กำลังดำเนินการ', 'payment_slip_placeholder.jpg'),
(23, 26, '2026-01-07 18:07:41', 41336.24, 0.00, 'Nongwang, erawan, nongprea, loei 22233', 'Ebata kosuki', '0989987677', 'จัดส่งแล้ว', 'payment_slip_placeholder.jpg');

-- --------------------------------------------------------

--
-- Table structure for table `order_items`
--

CREATE TABLE `order_items` (
  `OrderItemID` int(11) NOT NULL,
  `OrderID` int(11) NOT NULL,
  `ProductID` int(11) NOT NULL,
  `ProductName` varchar(255) NOT NULL,
  `Quantity` int(11) NOT NULL,
  `UnitPrice` decimal(10,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `order_items`
--

INSERT INTO `order_items` (`OrderItemID`, `OrderID`, `ProductID`, `ProductName`, `Quantity`, `UnitPrice`) VALUES
(24, 9, 26, 'KELP - Standard Edition Kickstarter บอร์ดเกม', 1, 1980.00),
(25, 9, 16, 'Exploding Kittens 2 Players บอร์ดเกม', 1, 500.00),
(26, 9, 15, 'UNO เกมการ์ดหลากสี', 1, 296.00),
(27, 9, 13, 'ยิงเป็ด (Sitting Ducks)', 1, 880.00),
(28, 9, 14, 'Monopoly Classic หลากสี', 1, 1295.00),
(29, 10, 26, 'KELP - Standard Edition Kickstarter บอร์ดเกม', 2, 1980.00),
(30, 11, 17, 'SPACE MARINES COMBAT PATROL', 1, 7650.00),
(31, 11, 18, 'TYRANID ASSAULT BROOD COMBAT PATROL', 1, 6000.00),
(32, 12, 9, 'CuBirds', 5, 650.00),
(33, 12, 8, 'Nemesis Lockdown: Stretch Goals บอร์ดเกม', 1, 3750.00),
(34, 13, 26, 'KELP - Standard Edition Kickstarter บอร์ดเกม', 1, 1980.00),
(35, 13, 14, 'Monopoly Classic หลากสี', 1, 1295.00),
(36, 13, 18, 'TYRANID ASSAULT BROOD COMBAT PATROL', 1, 6000.00),
(37, 14, 12, 'แมลงสาบหน้าตาย (Kakerlaken Poker)', 1, 580.00),
(38, 14, 13, 'ยิงเป็ด (Sitting Ducks)', 3, 880.00),
(39, 15, 18, 'TYRANID ASSAULT BROOD COMBAT PATROL', 3, 6000.00),
(40, 15, 20, 'Titanicus Bag', 1, 6950.00),
(41, 16, 24, 'DICE SET - RED CITADEL 12mm', 1, 450.00),
(42, 16, 23, 'DICE SET - Bone CITADEL 12mm', 1, 450.00),
(43, 16, 21, 'CRUSADE CASE', 1, 6750.00),
(44, 17, 14, 'Monopoly Classic หลากสี', 1, 1295.00),
(45, 17, 12, 'แมลงสาบหน้าตาย (Kakerlaken Poker)', 1, 580.00),
(46, 17, 8, 'Nemesis Lockdown: Stretch Goals บอร์ดเกม', 1, 3750.00),
(47, 18, 15, 'UNO เกมการ์ดหลากสี', 10, 296.00),
(48, 19, 10, 'Tucano TH', 1, 430.00),
(49, 20, 12, 'แมลงสาบหน้าตาย (Kakerlaken Poker)', 20, 580.00),
(50, 20, 24, 'DICE SET - RED CITADEL 12mm', 3, 450.00),
(51, 20, 23, 'DICE SET - Bone CITADEL 12mm', 3, 450.00),
(52, 20, 21, 'CRUSADE CASE', 1, 6750.00),
(53, 20, 20, 'Titanicus Bag', 1, 6950.00),
(54, 20, 19, 'ULTIMATE STARTER SET WARHAMMER 40000', 1, 7650.00),
(55, 20, 10, 'Tucano TH', 1, 430.00),
(56, 20, 8, 'Nemesis Lockdown: Stretch Goals บอร์ดเกม', 1, 3750.00),
(57, 21, 12, 'แมลงสาบหน้าตาย (Kakerlaken Poker)', 1, 580.00),
(58, 21, 9, 'CuBirds', 1, 650.00),
(59, 22, 16, 'Exploding Kittens 2 Players บอร์ดเกม', 1, 500.00),
(60, 22, 18, 'TYRANID ASSAULT BROOD COMBAT PATROL', 2, 6000.00),
(61, 22, 25, 'Bloodborne: Chalice Dungeon บอร์ดเกม', 1, 3000.00),
(62, 22, 19, 'ULTIMATE STARTER SET WARHAMMER 40000', 1, 7650.00),
(63, 22, 10, 'Tucano TH', 1, 430.00),
(64, 22, 12, 'แมลงสาบหน้าตาย (Kakerlaken Poker)', 1, 580.00),
(65, 23, 15, 'UNO เกมการ์ดหลากสี', 2, 296.00),
(66, 23, 18, 'TYRANID ASSAULT BROOD COMBAT PATROL', 1, 6000.00),
(67, 23, 9, 'CuBirds', 44, 650.00),
(68, 23, 13, 'ยิงเป็ด (Sitting Ducks)', 1, 880.00),
(69, 23, 26, 'KELP - Standard Edition Kickstarter บอร์ดเกม', 1, 1980.00),
(70, 23, 12, 'แมลงสาบหน้าตาย (Kakerlaken Poker)', 1, 580.00);

-- --------------------------------------------------------

--
-- Table structure for table `shipping_addresses`
--

CREATE TABLE `shipping_addresses` (
  `AddressID` int(11) NOT NULL,
  `UserID` int(11) NOT NULL,
  `AddressLine` varchar(255) NOT NULL,
  `RecipientFirstName` varchar(100) NOT NULL,
  `RecipientLastName` varchar(100) NOT NULL,
  `PhoneNumber` varchar(10) NOT NULL,
  `Province` varchar(100) NOT NULL,
  `City` varchar(100) NOT NULL,
  `District` varchar(100) NOT NULL,
  `ZipCode` varchar(5) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `shipping_addresses`
--

INSERT INTO `shipping_addresses` (`AddressID`, `UserID`, `AddressLine`, `RecipientFirstName`, `RecipientLastName`, `PhoneNumber`, `Province`, `City`, `District`, `ZipCode`) VALUES
(1, 3, '38 อดุลยาราม ซอย ๗', 'นายเกรียงศักดิ์', 'งามทรัพย์', '0971818207', 'ขอนแก่น', 'ในเมือง', 'เมืองขอนแก่น', '40000'),
(9, 13, '20 หมู่ 11 บ้านแสงเจริญ', 'เกรียงศักดิ์', 'งามทรัพย์', '0616489108', 'ชัยภูมิ', 'ช่องสามหมอ', 'แก้งคร้อ', '36150'),
(11, 17, '123/4 หมู่ 5 ถ.พหลโยธิน', 'สมชาย', 'ใจดี', '0812345678', 'กรุงเทพมหานคร', 'ลาดยาว', 'จตุจักร', '10900'),
(12, 18, '45/1 ซอยอารีย์ 2', 'กัญญา', 'พรหมมา', '0898765432', 'กรุงเทพมหานคร', 'สามเสนใน', 'พญาไท', '10400'),
(13, 19, '99 ถ.นิมมานเหมินท์', 'อานนท์', 'สุขสวัสดิ์', '0821112233', 'เชียงใหม่', 'สุเทพ', 'เมืองเชียงใหม่', '50200'),
(14, 20, '888 หมู่ 1 ถ.มิตรภาพ', 'วิชัย', 'ตั้งใจเรียน', '0854445566', 'ขอนแก่น', 'ในเมือง', 'เมืองขอนแก่น', '40000'),
(15, 21, '12 ถ.ถลาง', 'มานี', 'รัตนวารี', '0867778899', 'ภูเก็ต', 'ตลาดใหญ่', 'เมืองภูเก็ต', '83000'),
(16, 22, '56/7 ถ.สุขุมวิท', 'ประเสริฐ', 'เกิดผล', '0830001122', 'ชลบุรี', 'แสนสุข', 'เมืองชลบุรี', '20130'),
(17, 23, '234 ถ.ราชดำเนิน', 'สุนิสา', 'มั่นคง', '0903334455', 'นครราชสีมา', 'ในเมือง', 'เมืองนครราชสีมา', '30000'),
(18, 24, '11/2 หมู่ 3 ถ.เพชรเกษม', 'ธนา', 'รุ่งเรื่อง', '0819998877', 'กรุงเทพมหานคร', 'บางหว้า', 'ภาษีเจริญ', '10160'),
(19, 25, 'Thananon', 'thanabob', 'swnrona', '0989928374', 'Sisaket', 'Tadob', 'muangSisaket', '33000'),
(20, 26, 'Nongwang', 'Ebata', 'kosuki', '0989987677', 'loei', 'nongprea', 'erawan', '22233');

-- --------------------------------------------------------

--
-- Table structure for table `stock`
--

CREATE TABLE `stock` (
  `productID` int(11) NOT NULL,
  `name` varchar(255) NOT NULL,
  `price` decimal(10,2) NOT NULL,
  `player_range` varchar(10) NOT NULL,
  `category_name` varchar(100) NOT NULL,
  `description` text NOT NULL,
  `stock_quantity` int(11) NOT NULL,
  `DateAdded` datetime NOT NULL,
  `is_active` tinyint(1) NOT NULL,
  `picture1` varchar(255) NOT NULL,
  `picture2` varchar(255) NOT NULL,
  `picture3` varchar(255) NOT NULL,
  `picture4` varchar(225) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `stock`
--

INSERT INTO `stock` (`productID`, `name`, `price`, `player_range`, `category_name`, `description`, `stock_quantity`, `DateAdded`, `is_active`, `picture1`, `picture2`, `picture3`, `picture4`) VALUES
(8, 'Nemesis Lockdown: Stretch Goals บอร์ดเกม', 3750.00, '2-4 คน', 'ดูโอ้', 'Nemesis: Lockdown - Stretch Goals ประกอบด้วย Stretch Goals จาก the Nemesis: Lockdown Kickstarter ทั้งหมด\r\n\r\nได้แก่\r\n- New Alien Race - Chytrids: 20 figures (6 Saprobes, 5 Living Fungus, 8 Chytrids Archeri, 1 Chytrids Queen), 15 spore tokens, tray, tokens, and cards\r\n- IT Specialist & Xenobiologist Character Packs\r\n- 12 Plastic Door Tokens\r\n- 13 Cardboard Injury Counters\r\n- Mars Rover Plastic Token\r\n- Space Raccoon 1st Player Marker\r\n- Community Variety Pack\r\n- 3 Extra Special Cards\r\n- Untold Stories #3 Comic Book', 11, '2025-11-02 19:34:20', 1, 'product_8_1.jpg', 'product_8_2.jpg', '', ''),
(9, 'CuBirds', 650.00, '2-6', 'ครอบครัว', 'ทุกๆวันจะมีนกหลายสิบตัวมาเกาะที่รั้วบ้านเรา แต่เมื่อถึงเวลาที่ต้องบินจากไป นกเหล่านี้กลับบินปะปนกันไม่สามารถรวมตัวเป็นฝูงเพื่อบินกลับรังได้ เราต้องช่วยให้พวกเขา\r\n\r\nโดยเริ่มต้นจะมีนกเกาะบนรั้วทั้งสี่ด้านของบ้าน (4 แถว) แต่ละรอบเราจะนำการ์ดนกในมือวางต่อที่ปลายสุดของรั้วด้านใดด้านหนึ่ง หากมีนกแบบเดียวกับที่เราวางลงไปอยู่บนรั้วนั้น เราจะได้นกที่อยู่ตรงกลางระหว่างนกที่เราลงกับนกที่เหมือนกันบนรั้วขึ้นมือ แต่หากไม่มีนกที่เหมือนกันเลย จะได้จั่วจากกองกลาง 2 ใบ\r\n\r\nเมื่อมีนกแบบเดียวกันครบตามจำนวนที่แต่ละชนิดต้องการ เราสามารถรวมฝูงนกวางไว้ด้านหน้าเราได้\r\nเราจะต้องรวมฝูงนก 7 ชนิด ชนิดละฝูง หรือ 2 ชนิด ชนิดละสามฝูง ให้ได้เป็นคนแรกเพื่อส่งนกที่รวบรวมได้กลับรังและชนะเกม\r\n\r\nจำนวนผู้เล่น 2-5 คน\r\nระยะเวลาที่ใช้ 20 นาที\r\nอายุ 8 ปีขึ้นไป', 0, '2025-11-03 02:45:41', 1, 'product_9_1.jpg', '', '', ''),
(10, 'Tucano TH', 430.00, '2-4', 'ครอบครัว', 'กล้วย มะละกอ สับปะรด... ป่าดงดิบเต็มไปด้วยผลไม้รสอร่อยรอคุณอยู่ แต่ระวัง: ในตอนท้ายของเกม ผลไม้บางชนิดอาจกลายเป็นของเสีย... เก็บเกี่ยวผลไม้ที่ดีที่สุดอย่างชาญฉลาดเพื่อหลีกเลี่ยงผลไม้ที่ไม่ดี และใช้การ์ด Toucan ของคุณเพื่อปกป้องที่ซ่อนของคุณ ... หรือขโมยผลไม้จากของคุณ ฝ่ายตรงข้าม!\r\n\r\nการเล่นเกมนี้นั้นง่ายมาก เลือกการ์ดหนึ่งในสามกอง แล้ววางการ์ดใหม่บนกองการ์ดแต่ละกอง มันขึ้นอยู่กับคุณแล้วที่จะตัดสินใจใช้กลยุทธ์ที่ดีที่สุดเพื่อคว้าชัยชนะและทิ้งผลไม้ที่เน่าเสียให้คู่ต่อสู้ของคุณ เกมกลยุทธ์ที่มีสีสันและชาญฉลาดพร้อมกฎที่เข้าใจง่ายสำหรับเด็กและผู้ใหญ่!\r\n\r\nจำนวนผู้เล่น 2-4 คน\r\nระยะเวลา 15 นาที\r\nอายุ 6 ปีขึ้นไป\r\nขนาดซอง 47x92 จำนวน 70 ใบ', 42, '2025-11-03 02:47:18', 1, 'product_10_1.jpg', 'product_10_2.jpg', '', ''),
(11, 'โค่นอำนาจ (Coup)', 850.00, '2-6', 'วางแผน', '\"Coup เป็นเกมแนวบลัฟ แต่ละคนจะรับได้การ์ดตัวละครคนละสองตัว และเก็บไว้เป็นความลับไม่ต้องให้คนอื่นเห็น ในระหว่างการเล่นผู้เล่นสามารถที่แอบเนียนเป็นตัวละครตัวไหนเลยก็ได้ ถ้าหากเพื่อนไม่เชื่อ เพื่อนก็จะสามารถท้าขอดูตัวละครได้ ถ้าหากเขามีจริงๆ คนที่ท้าจะต้องเสียตัวละครไป 1 ตัว ถ้าหากเสียตัวละคร ครบ 2 ตัวเท่ากับแพ้ เกมนี้เราจะหาคนที่เหลือรอดเป็นคนสุดท้ายจะเป็นผู้ชนะไป !!\r\n\r\nจำนวนผู้เล่น 2-6 คน\r\nระยะเวลา 15 นาที\r\nอายุ 13 ปีขึ้นไป\r\nขนาดซอง 65x100 จำนวน 15 ใบ', 0, '2025-11-03 03:15:45', 1, 'product_11_1.jpg', 'product_11_2.jpg', 'product_11_3.jpg', ''),
(12, 'แมลงสาบหน้าตาย (Kakerlaken Poker)', 580.00, '2-6', 'ครอบครัว', 'แมลงสาบหน้าตาย (Kaker Laken Poker)\r\n\r\nเกมการ์ดที่เราจะต้องส่งเจ้าสัตว์หน้าเป็นไปให้เพื่อน โดยเป้าหมายของเกมคือตีหน้าให้เนียน อย่าให้เพื่อนจับได้ว่าเราพูดจริงหรือโกหก\r\n\r\nวิธีเล่นแสนง่าย !\r\nเพียงเลือกการ์ด 1 ใบในมือ ส่งการ์ดให้เพื่อนพร้อมบอกว่าสัตว์ตัวนี้คือตัวอะไร ผู้เล่นคนนั้นจะต้องเลือกระหว่าง\r\n1. ทายว่าเพื่อนพูดจริง หรือ โกหก !!\r\n2. หรือหยิบการ์ดไปดูแล้วส่งต่อให้เพื่อนคนถัดไปทายต่อ\r\n\r\nตีหน้าให้เนียนแล้วอย่าให้เพื่อนจับได้เชียวว่าเราพูดจริงหรือโกหก\r\nมาพิสูจน์กันว่าใครชอบโกหก!\r\n\r\n- ปาร์ตี้เกมสุดคลาสสิค ที่มียอดขายมากกว่า 2 ล้านกล่องทั่วโลก\r\n- การันตีความสนุกด้วยรางวัล Spiel des Jahres Recommended ปี 2004\r\n- ผลงานนักออกแบบชื่อดัง Jacques Zeimet ที่ฝากผลงานมากมายอย่าง Die Fiesen 7 and Geistes Blitz\r\n\r\n***ทางร้านไม่มีตัว Promo: ปีเตอร์ผู้น่าเกรงขาม จำหน่ายแล้วนะครับ***\r\n\r\nจำนวนผู้เล่น 2-6 คน\r\nเวลาที่ใช้ 20 นาที\r\nอายุ 8 ปีขึ้นไป\r\nขนาดซอง 59x92 mm จำนวน 64 ใบ', 9, '2025-11-03 03:22:10', 1, 'product_12_1.jpg', 'product_12_2.jpg', '', ''),
(13, 'ยิงเป็ด (Sitting Ducks)', 880.00, '3-4', 'ครอบครัว', 'เราเป็นนักล่าที่จะต้องจับตายเหล่าเป็ดของคนอื่นและรักษาเป็ดของเราให้มีชีวิตรอดเหลือเป็นคนสุดท้าย\r\nนี่เป็น card game ที่เหล่าผู้เล่นจะต้องใช้การ์ด action บนมือเพื่อ \"\"เล็ง\"\" การ์ดเป็ดสีต่างๆที่ถูกวางเรียงออกมาแบบสุ่ม เมื่อเล็งการ์ดเป็ดที่ไม่ใช่สีของเราแล้ว ผู้เล่นจะต้องใช้การ์ด action \"\"ยิง\"\" เป็ดเพื่อกำจัดเป็นเพื่อนออกจากเกมไป นอกจากนี้ยังมีการ์ดอื่นๆที่มีผลกับการ์ดสลับลำดับของเป็ดรวมถึงเปลี่ยนเป้าหมายในการยิงเพื่อสร้างความอลม่านในการล่าครั้งนี้ด้วย ใครเหลือเป็ดของตัวเองเป็นคนสุดท้ายคือผู้ชนะ\r\n\r\nจำนวนผู้เล่น 3-6 คน\r\nเวลา 20 นาที\r\nอายุ 10 ปีขึ้นไป\r\nขนาดซอง 63.5x88 mm จำนวนการ์ด 95 ใบ', 59, '2025-11-03 03:34:57', 1, 'product_13_1.jpg', 'product_13_2.jpg', 'product_13_3.jpg', ''),
(14, 'Monopoly Classic หลากสี', 1295.00, '2-4', 'ครอบครัว', 'บอร์ดเกม Monopoly Classic\r\n\r\nเปลี่ยนบรรยากาศจากหน้าจอทีวี กลับสู่ความสนุกสนานที่พร้อมหน้าพร้อมตาทั้งครอบครัว บอร์ดเกมจาก HASBRO GAMING จะช่วยเพิ่มสีสันให้กับปาร์ตี้ของคุณ พร้อมสร้างความประทับใจให้กับแขกในงานด้วยเกมส์ที่ชวนหัวเราะไม่หยุด\r\n\r\nมาร่วมสัมผัสความสนุกสุดคลาสสิคที่จะทำให้คุณหวนย้อนถึงวันวาน พร้อมด้วยรูปแบบการเล่นสมัยใหม่ เหมาะสำหรับทุกเพศทุกวัย และทุกโอกาส\r\n\r\nชุดเซ็ตประกอบไปด้วย\r\n\r\n1 เกมบอร์ด\r\n1 ถาดของแบงค์เกอร์\r\nเงินเกม\r\nการ์ด Chance และ Community Chest\r\nเอกสารสิทธิ์\r\nโทเค็นสีเงิน\r\nบ้านและโรงแรม\r\n2 ลูกเต๋า\r\nรายละเอียดผลิตภัณฑ์\r\n\r\nมาตรฐานเลขที่ มอก.685 เล่ม 1 - 2562\r\nประเทศเจ้าของแบรนด์ : USA\r\nเพศ : ยูนิเซ็กส์\r\nสี : หลากสี\r\nอายุ : เด็กโต\r\nความกว้าง : 4 ซม.\r\nความลึก : 40 ซม.\r\nความสูง : 27 ซม.', 27, '2025-11-03 20:50:12', 1, 'product_14_1.jpg', 'product_14_2.jpg', 'product_14_3.jpg', 'product_14_4.jpg'),
(15, 'UNO เกมการ์ดหลากสี', 296.00, '8+', 'ครอบครัว', 'เกมการ์ด UNO\r\nเกมการ์ดลิขสิทธิ์แท้จาก MATTEL ที่ออกแบบมาเพื่อให้ทุกคนในครอบครัวหรือกลุ่มเพื่อนสนุกไปด้วยกัน ไม่ว่าจะเป็นช่วงเย็นวันหยุด การเดินทาง หรือเวลาว่างที่อยากหาอะไรเล่นง่าย ๆ ด้วยกติกาเข้าใจง่าย ใช้เวลาไม่นานต่อรอบ UNO ช่วยเปิดบทสนทนา เพิ่มเสียงหัวเราะ และสร้างบรรยากาศที่เป็นกันเองระหว่างผู้เล่นทุกวัน\r\n\r\nการ์ดมี 4 สี แต่ละสีจะประกอบด้วย เลข 0-9, +2, +4, wild card, reverse และการ์ดพิเศษตามแต่คอลเลกชันของแต่ละแบบ\r\nต้องทิ้งการ์ดจากในมือลงกองให้หมด ผู้เล่นที่เหลือการ์ด 1 ใบสุดท้ายต้องตะโกนอูโน่ ใครหมดก่อนเป็นผู้ชนะ\r\nเหมาะสำหรับผู้เล่น 2-10 คน\r\nเหมาะกับเด็กอายุ 7 ปีขึ้นไป และผู้ใหญ่ทุกช่วงวัย\r\nรายละเอียดผลิตภัณฑ์\r\n\r\nมาตรฐานเลขที่ : มอก.685 เล่ม 1-2562\r\nเพศ : ยูนิเซ็กส์\r\nสี : หลากสี\r\nอายุ : เด็กโต\r\nความกว้าง : 9.8 ซม.\r\nความลึก : 24 ซม.\r\nความสูง : 15 ซม.', 87, '2025-11-03 22:25:59', 1, 'product_15_1.jpg', 'product_15_2.jpg', 'product_15_3.jpg', 'product_15_4.jpg'),
(16, 'Exploding Kittens 2 Players บอร์ดเกม', 500.00, '2-8', 'ครอบครัว', 'Exploding Kittens 2 Players Edition\r\nฉบับพกพาแบบ 2 ผู้เล่น ที่จะพาเพื่อนไปหัวร้อนที่ไหนก็ได้บนโลกใบนี้ เล่นเหมือนเดิม! หัวร้อนเหมือนเดิม! ระเบิดเหมือนเดิม!\r\n\r\nจำนวนผู้เล่น 2 คนเท่านั้น\r\nระยะเวลา 20 นาที\r\nอายุ 7 ปีขึ้นไป', 25, '2025-11-04 00:36:32', 1, 'product_16_1.jpg', 'product_16_2.jpg', 'product_16_3.jpg', ''),
(17, 'SPACE MARINES COMBAT PATROL', 7650.00, '1-2', 'สงคราม', 'he Space Marines of the Adeptus Astartes are the Imperium\'s greatest defenders – genetically enhanced shock troops, created to know no fear. The elite warriors of Strike Force Octavius are renowned for purging the Emperor’s enemies from the most forsaken battlefields and tangled terrain. Whether in death world jungles, war-torn cities, or the twisted decks of void-sailing space hulks, their armoured resilience and close-range firepower is enough to eradicate foes many times their number.\r\n\r\nDefend Humanity with Combat Patrol: Space Marines! This boxed set contains all the units you need to start a new army or expand your existing collection. These miniatures provide an elite core for any Space Marines strike force, and you can also use them as a complete army for Combat Patrol games of Warhammer 40,000 – the Combat Patrol rules are available as a free download on the Warhammer Community website.\r\n\r\nThis set includes the following multipart plastic models:\r\n- 1x Captain in Terminator Armour, with a power weapon and storm bolter\r\n- 1x Librarian in Terminator Armour\r\n- 5x Terminators with power fists, including 1x Terminator with an assault cannon\r\n- 5x Infernus Marines\r\n\r\nAll models come with their appropriate bases. These push-fit miniatures can be assembled without glue, and are supplied unpainted – we recommend using Citadel Colour paints', 1, '2025-11-20 13:11:02', 1, 'product_17_1.jpg', 'product_17_2.jpg', 'product_17_3.jpg', 'product_17_4.jpg'),
(18, 'TYRANID ASSAULT BROOD COMBAT PATROL', 6000.00, '1-2', 'สงคราม', 'Tyranids มีรูปร่างหลากหลายที่น่าตกใจ แต่ละรูปแบบน่ากลัวยิ่งกว่ารูปแบบก่อนหน้านั้น กองกำลังรบขนาดเล็กถูกสังเกตเห็น นำโดยสิ่งที่เรียกว่า Parasite of Mortrex กองกำลังได้รับการปกป้องโดย Tyrant Guard ที่สวมเกราะแผ่นหนา และได้รับการสนับสนุนโดยปืนใหญ่เคลื่อนที่ที่รู้จักกันในชื่อ Biovores ซึ่งขว้างระเบิดสปอร์มีนส์ที่มีชีวิตข้ามสนามรบไปอย่างสูง องค์ประกอบที่อันตรายที่สุดอาจเป็น Genestealers ที่ดุดันและลอบเร้น พุ่งไปข้างหน้าเพื่อฉีกกระชากด้วยกรงเล็บยาวคมกริบ\r\n\r\nถ้าคุณต้องการกลืนกินมวลชีวภาพทั้งหมดในกาแล็กซี กล่องนี้เป็นวิธีที่สมบูรณ์แบบในการเริ่มสะสม Tyranids ใหม่ หรือขยายกองทัพที่มีอยู่ และช่วยประหยัดเงินเมื่อเทียบกับการซื้อชุดแยกนำกองกำลังคือ Parasite of Mortrex ที่น่ากลัว ซึ่งติดเชื้อเหยื่อด้วยอวัยวะวางไข่ที่มีหนามแหลม Tyrant Guard สามตัวสามารถทำลายศัตรูที่แข็งแกร่งที่สุดได้ ในขณะที่ Genestealers วิ่งเข้ามาทำความสะอาดซากศพผู้รอดชีวิต สุดท้าย Biovore ให้การสนับสนุนจากระยะไกล มินิพลาสติก 18 ตัวนี้เป็นตัวแทนของกองกำลัง Tyranid Assault Brood ที่สมบูรณ์แบบสำหรับใช้ในเกม Combat Patrol ที่เน้นแทคติกของ Warhammer 40,000 — กฎสำหรับ Combat Patrol นี้สามารถดาวน์โหลดได้ฟรีจากเว็บไซต์ Warhammer Community\r\n\r\nThis set builds 18 plastic Tyranid miniatures:\r\n– 1x Parasite of Mortrex\r\n– 3x Tyrant Guard (ซึ่งสามารถสร้างเป็น Hive Guard ได้ทางเลือก)\r\n– 1x Biovore (ซึ่งสามารถสร้างเป็น Pyrovore ได้ทางเลือก)\r\n– 3x Spore Mines\r\n– 10x Genestealers\r\n\r\nมินิทัวร์ในกล่องนี้ปรับแต่งได้ง่าย Genestealers แต่ละตัวมีตัวเลือกหัวให้เลือก และ Biovore สามารถสร้างเป็น Pyrovore ที่พ่นไฟได้\r\n\r\nTyrant Guard สามารถติดอาวุธด้วยกรงเล็บบดกร่อน, กรงเล็บเคียว หรือดาบกระดูกและแส้ หัว ตัว ลำตัว หาง ขา แขน และอาวุธสามารถสลับเปลี่ยนกันได้ระหว่างมินิทัวร์ ทำให้คุณสามารถปลดปล่อยความคิดแบบ Hive Mind ภายในของคุณตอนประกอบได้ พวกเขายังสามารถสร้างเป็น Hive Guard ติดอาวุธด้วยปืน impaler cannon หรือ shockcannon\r\n\r\nชุดนี้ประกอบด้วยชิ้นส่วนพลาสติก 260 ชิ้น, ฐานกลม Citadel ขนาด 80 มม. 1 ชิ้น, ฐานกลม Citadel ขนาด 40 มม. 1 ชิ้น, ฐานกลม Citadel ขนาด 25 มม. 3 ชิ้น, ฐานกลม Citadel ขนาด 50 มม. 3 ชิ้น, และฐานกลม Citadel ขนาด 32 มม. 10 ชิ้น\r\n\r\nมินิทัวร์เหล่านี้ต้องประกอบเองและส่งมาแบบยังไม่ทาสี — เราแนะนำให้ใช้กาวพลาสติก Citadel และสี Citadel Color ในการทาสี', 45, '2025-11-20 13:14:45', 1, 'product_18_1.jpg', 'product_18_2.jpg', 'product_18_3.jpg', 'product_18_4.jpg'),
(19, 'ULTIMATE STARTER SET WARHAMMER 40000', 7650.00, '1-2', 'สงคราม', 'The ideal way to begin your journey into the Warhammer 40,000 hobby\r\nIncludes full rules for the game, plus dice, gaming boards, reference sheets, and range rulers\r\nContains 44 push-fit models make up two balanced forces - Space Marines and Tyranids - plus nine pieces of modular terrain to battle over', 54, '2025-11-20 13:19:37', 1, 'product_19_1.png', 'product_19_2.png', 'product_19_3.png', 'product_19_4.png'),
(20, 'Titanicus Bag', 6950.00, '1-2', 'อุปกรณ์', 'A large-sized bag with 3 plastic-frame drawers, each containing 3 metal sheets—ideal for convenient magnetic model transport.\r\n\r\nReflex Armor คือกระเป๋าที่ออกแบบมาสำหรับการขนย้ายมิเนเจอร์โมเดล (เช่น Warhammer) โดยเฉพาะ\r\n\r\nมีทั้งแบบถาดฟองน้ำ (Foam Tray) ที่ช่วยปกป้องโมเดลได้ดี และแบบลิ้นชักแผ่นเหล็ก (Drawers) ที่เน้นความสะดวกคล่องตัว รุ่น ‘Titanicus’ ถูกอัปเกรดเพิ่มหลายด้าน\r\n\r\n⬆️ เพิ่มความจุ 16 ลิตร -> 30 ลิตร\r\n\r\n⬆️ เพิ่มฟองน้ำกันกระแทกรอบด้าน\r\n\r\n⬆️ อัปเกรดฝาซิปรูปตัว L หยิบของสะดวกขึ้น\r\n\r\n⬆️ อัปเกรดกระเป๋าย่อยใหม่\r\n\r\nใช้งานได้หลากหลายขึ้น มาพร้อมจุดเด่นเดิม ที่ลูกค้าของเราวางใจ\r\n\r\n⭐️ ตัวกระเป๋าสวยงาม ทนทาน กันฝุ่น กันละอองน้ำ ทำความสะอาดง่าย\r\n\r\n⭐️ ขนาดไม่เกินข้อกำหนดของสัมภาระติดตัว (Carry On) ของสายการบินส่วนใหญ่ (ขนาดภายนอก 56 x 22 x 36 ซ.ม.)\r\n\r\n⭐️ ถาดฟองน้ำเป็นพลัคโฟม (Pluck Foam) ที่เนื้อนุ่มละเอียด แบ่งช่องถี่ สามารถดึงออกตามรูปทรงที่ต้องการได้ง่าย\r\n\r\n⭐️ ลิ้นชักแผ่นเหล็ก (แม่เหล็กดูดติด) ที่ปรับความสูงตามการใช้งานในแต่ละวันได้ง่าย ขนโมเดลได้เยอะและสะดวก จะปรับลิสอย่างไรก็ขนออกไปเล่นได้\r\n\r\n⭐️ บริการให้คำปรึกษาและบริการหลังการขายที่รวดเร็วและวางใจได้ เพราะผลิตและบริหารจัดการภายในประเทศทั้งหมด อย่าปล่อยให้ ‘ใคร’ หรือ ‘อะไร’ มาหยุดยั้งการออกไปเล่นเกมของคุณ\r\n\r\n(โมเดลภายในภาพเพื่อแสดงตัวอย่างการใช้งานกระเป๋าเท่านั้น)', 18, '2025-11-20 13:22:12', 1, 'product_20_1.jpg', 'product_20_2.jpg', 'product_20_3.jpg', 'product_20_4.jpg'),
(21, 'CRUSADE CASE', 6750.00, '1-2', 'อุปกรณ์', 'The Warhammer Figure Cases are the ideal way to transport and protect your miniatures. Containing four sets of our revolutionary channel foam, the Warhammer Crusade Figure Case has been specially designed to fit almost any model that we make, any shape and size, quickly and easily, without the chore of cutting and shaping to fit.\r\n\r\nPacking and unpacking the case is absurdly quick and easy – any model, however pointy, placed anywhere within the channels will be protected as well as if you’d spent countless hours hacking away at a custom fit. You’ll free up more time to concentrate on games, painting, or just showing off your miniatures collection. The channel foam is as efficient a use of space as possible, allowing you to store more models more safely than any other case.\r\n\r\nWe know that you want the best protection for your miniatures – the foam inside the case is slightly larger than the case itself, and will compress around the figures when closed, ensuring a minimum of movement for any miniature. It also has nylon catches, so if you should drop it the catches won\'t break. To ensure the robustness of the stress points, a metal hinge runs along the back, strengthening and adding a reassuring weightiness.\r\n\r\nWe\'ve put a lot of effort and research into making the case as comfortable as possible to transport, with ergonomically-designed handles for maximum grip – and the lid locks open, meaning no terrible accidents crushing your beloved miniatures on the gaming table. The Warhammer Crusade Figure Case also comes with a padded shoulder strap, making it even easier to transport.\r\n\r\nThe Warhammer Crusade Case measures 49(w) x 23(d) x 32(h)cm.', 63, '2025-11-20 13:27:32', 1, 'product_21_1.jpg', 'product_21_2.jpg', 'product_21_3.jpg', ''),
(22, 'SKULL PALETTE', 550.00, '1-2', 'อุปกรณ์', 'ถาดสีซีลีโคนแบบพิเศษ ใช้สำหรับสีอะคลิลิคเมื่อสีแก้งสามารถลอกออกได้ง่ายเนื่องจากเป็นวัสดุซีลีโคนพิเศษ', 39, '2025-11-20 13:30:01', 1, 'product_22_1.jpg', 'product_22_2.jpg', '', ''),
(23, 'DICE SET - Bone CITADEL 12mm', 450.00, '1-2', 'อุปกรณ์', 'A hard-wearing, tough plastic cube containing 20 bone 12mm dice with skull icons in place of the 1, this dice cube features an embossed skull lid (you can never have too many skulls, after all) and is stackable – create your very own multicoloured henge of dice!', 96, '2025-11-20 13:32:28', 1, 'product_23_1.jpg', '', '', ''),
(24, 'DICE SET - RED CITADEL 12mm', 450.00, '1-2', 'อุปกรณ์', 'A hard-wearing, tough plastic cube containing 20 red 12mm dice with skull icons in place of the 1, this dice cube features an embossed skull lid (you can never have too many skulls, after all) and is stackable – create your very own multicoloured henge of dice!', 96, '2025-11-20 13:33:29', 1, 'product_24_1.jpg', '', '', ''),
(25, 'Bloodborne: Chalice Dungeon บอร์ดเกม', 3000.00, '2-4', 'สยองขวัญ', 'The Chalice Dungeon คือสถานที่ ที่เต็มไปด้วยสัตว์ประหลาดที่ดุร้ายน่ากลัวมากมาย\r\nมีเหล่านักล่าหลายคนหมายมั่นเข้ามา ณ. ที่แห่งนี้ เพื่อที่จะล่าสัตว์ประหลาด ค้นหาของมีค่า\r\nแต่น้อยคนนัก ที่จะมีชีวิตรอดออกไปได้ !\r\n\r\nThe Chalice Dungeon คือภาคเสริมของ Bloodborne: The Board Game ที่จะให้ผู้เล่นได้เล่นเนื้อเรื่องการล่าสัตว์ประหลาดแบบสั้น ๆ\r\n(เกมตัวหลักจะใช้เวลาเล่นยาวนานกว่านี้)\r\nเป้าหมายการเล่นมีเพียงอย่างเดียว: กำจัดบอสใหญ่ประจำดันเจี้ยนและมีชีวิตรอดออกมา\r\nโดยระหว่างทาง ผู้เล่นจะได้พัฒนาตัวละครนักล่าของตนให้เก่งขึ้นไปเรื่อย ๆ เพื่อเตรียมการสำหรับศึกกับบอสใหญ่\r\n\r\n**จำเป็นต้องมี Bloodborne: The Board Game ภาคหลักในการเล่น**\r\n\r\nจำนวนผู้เล่น 1-4 คน\r\nระยะเวลา 60-90 นาที\r\nอายุ 14 ปีขึ้นไป\r\nขนาดซอง 70x120 mm จำนวน 7 ใบ\r\nขนาดซอง 63.5x88 mm จำนวน 19 ใบ\r\nขนาดซอง 41x63 mm จำนวน 70 ใบ', 42, '2025-11-20 13:37:24', 1, 'product_25_1.jpg', 'product_25_2.jpg', 'product_25_3.jpg', ''),
(26, 'KELP - Standard Edition Kickstarter บอร์ดเกม', 1980.00, '1-2', 'ดูโอ้', 'Kelp is a two-player asymmetrical game that offers players a unique opportunity to delve into the natural world of Pyjama Sharks and Common Octopuses, set in a South African kelp forest. Hide and seek meets bluffing and manipulation. Deck builder meets dice bag builder. As players take on the roles of these iconic sea creatures, they will discover that the gameplay mechanics closely mirror their real-life counterparts. Each has a unique path to victory. The Octopus, known for its cunning and adaptability, sneaks around the board by playing cards and managing their hidden and revealed blocks, channeling the creature\'s remarkable ability to camouflage and deceive. On the other hand, the Shark, embodying the ruthless and determined predator, patrols their territory and attempts to hunt down the elusive Octopus by rolling dice and using special abilities to mitigate their luck, showcasing the creature\'s natural instincts and predatory behavior. The game is a thrilling mix of deck-building and dice bag building, as well as hide and seek, bluffing, and manipulation. There are 3 ways the game can end: The Shark wins by successfully attacking the Octopus. The Octopus wins by surviving until the Shark is exhausted or by eating all four seafoods. จำนวนผู้เล่น 2 คน ระยะเวลา 40-60 นาที อายุ 10 ปีขึ้นไป', 40, '2025-12-17 01:07:52', 1, 'product_26_1.jpg', 'product_26_2.jpg', 'product_26_3.jpg', ''),
(27, 'Coverniant', 29223.00, '1-2', 'เหนือจินตนาการ', 'the feel of aliend in the universal of cambridg', 50, '2026-01-07 18:20:06', 1, 'product_27_1.jpg', '', '', '');

-- --------------------------------------------------------

--
-- Table structure for table `users`
--

CREATE TABLE `users` (
  `UserID` int(11) NOT NULL,
  `Username` varchar(50) NOT NULL,
  `PasswordHash` varchar(255) NOT NULL,
  `FirstName` varchar(100) NOT NULL,
  `LastName` varchar(100) NOT NULL,
  `Email` varchar(150) NOT NULL,
  `PhoneNumber` varchar(10) NOT NULL,
  `DateOfBirth` date NOT NULL,
  `CreatedAt` datetime NOT NULL DEFAULT current_timestamp(),
  `Role` varchar(50) NOT NULL DEFAULT '''user'''
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `users`
--

INSERT INTO `users` (`UserID`, `Username`, `PasswordHash`, `FirstName`, `LastName`, `Email`, `PhoneNumber`, `DateOfBirth`, `CreatedAt`, `Role`) VALUES
(3, 'Admin01', 'd4735e3a265e16eee03f59718b9b5d03019c07d8b6c51f90da3a666eec13ab35', 'เกรียงศักดิ์', 'งามทรัพย์', 'Kriangsak.n@kkumail.com', '0971818207', '2025-10-01', '2025-10-31 01:37:08', 'admin'),
(13, 'BossBank', 'fc8648ed7d8ecf329549a122456033317a3d03f2b8b6b838ed645b8b166e0032', 'เกรียงศักดิ์', 'งามทรัพย์', 'Bossbank12@gmail.com', '0616489108', '2000-06-10', '2025-12-17 01:02:09', 'user'),
(17, 'Somchai_99', '9ec74b67f0034cd71e8c4a88ec0829f3e0ca8374a692650f11fe089280a4a4da', 'สมชาย', 'ใจดี', 'somchai.j@email.com', '0812345678', '2025-12-18', '2025-12-18 11:52:24', 'user'),
(18, 'Kanya_Rich', '7987c3843e6327889bedf16cbf7d422cd5030480cf5ebcc9ecbe0212644fc15a', 'กัญญา', 'พรหมมา', 'kanya.p@email.com', '0898765432', '2025-12-18', '2025-12-18 11:57:54', 'user'),
(19, 'Anon_King', '57aa93e917ae472143678b2a7383152ae4b73814deda222cd8625c36340067ba', 'อานนท์', 'สุขสวัสดิ์', 'anon.s@email.com', '0821112233', '2025-12-18', '2025-12-18 11:59:42', 'user'),
(20, 'Wichai_Best', '9762cb6dfa5806f2e31b5a23f43584bb559fcf99649bbd6b38d65c9f5900c96a', 'วิชัย', 'ตั้งใจเรียน', 'wichai.t@email.com', '0854445566', '2025-12-18', '2025-12-18 12:04:35', 'user'),
(21, 'Manee_Ploi', '698f19d98b7281bd117252d7df002d38d4e58225ad9aa664746a19060d727ab1', 'มานี', 'รัตนวารี', 'manee.r@email.com', '0867778899', '2025-12-18', '2025-12-18 12:07:20', 'user'),
(22, 'Prasert_8', 'b80be8cd24f9685e0b73db13385739e123f98b97b45e9322736cac78dd11a278', 'ประเสริฐ', 'เกิดผล', 'prasert.k@email.com', '0830001122', '2025-12-18', '2025-12-18 12:11:31', 'user'),
(23, 'Sunisa_Joy', 'b2812643808a4754f5d1c2853e1bde5529c33ad30a63b0908f60d4b54db63f80', 'สุนิสา', 'มั่นคง', 'sunisa.m@email.com', '0903334455', '2025-12-18', '2025-12-18 12:15:04', 'user'),
(24, 'Thana_Cool', '838048a677d3ffcfc3aebab6cd9080ba6a104d33c84e48dbf64373c597786598', 'ธนา', 'รุ่งเรื่อง', 'thana.r@email.com', '0819998877', '2025-12-27', '2025-12-27 17:33:58', 'user'),
(25, 'thatanon.t', '942057fd0f2af9204ec81196bd68b408132652ff73bdaadce71b2a68a65bb2f6', 'thanabob', 'swnrona', 'wasd5247@gmail.com', '0989928374', '2004-01-07', '2026-01-07 17:58:33', 'user'),
(26, 'miyuna', '6b86b273ff34fce19d6b804eff5a3f5747ada4eaa22f1d49c01e52ddb7875b4b', 'Ebata', 'kosuki', 'wasd5247w@gmail.com', '0989987677', '2026-01-07', '2026-01-07 18:01:23', 'user');

-- --------------------------------------------------------

--
-- Table structure for table `user_coupon_usage`
--

CREATE TABLE `user_coupon_usage` (
  `UsageID` int(11) NOT NULL,
  `UserID` int(11) NOT NULL,
  `CouponID` int(11) NOT NULL,
  `DateUsed` datetime NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `user_coupon_usage`
--

INSERT INTO `user_coupon_usage` (`UsageID`, `UserID`, `CouponID`, `DateUsed`) VALUES
(3, 13, 3, '2025-12-18 11:50:16'),
(4, 17, 3, '2025-12-18 11:56:19'),
(5, 18, 3, '2025-12-18 11:58:58'),
(6, 19, 3, '2025-12-18 12:01:37'),
(7, 20, 3, '2025-12-18 12:06:12'),
(8, 21, 3, '2025-12-18 12:08:35'),
(9, 22, 3, '2025-12-18 12:12:45'),
(10, 23, 3, '2025-12-18 12:16:45'),
(11, 24, 3, '2025-12-27 17:38:54'),
(12, 26, 5, '2026-01-07 18:05:04');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `banner_paths`
--
ALTER TABLE `banner_paths`
  ADD PRIMARY KEY (`banner_id`);

--
-- Indexes for table `categories`
--
ALTER TABLE `categories`
  ADD PRIMARY KEY (`CategoryID`),
  ADD UNIQUE KEY `CategoryName_UNIQUE` (`CategoryName`);

--
-- Indexes for table `coupons`
--
ALTER TABLE `coupons`
  ADD PRIMARY KEY (`CouponID`),
  ADD UNIQUE KEY `Code` (`Code`);

--
-- Indexes for table `order`
--
ALTER TABLE `order`
  ADD PRIMARY KEY (`OrderID`),
  ADD KEY `UserID` (`UserID`),
  ADD KEY `ShippingAddressID` (`ShippingAddressDetail`);

--
-- Indexes for table `order_items`
--
ALTER TABLE `order_items`
  ADD PRIMARY KEY (`OrderItemID`),
  ADD KEY `OrderID` (`OrderID`),
  ADD KEY `ProductID` (`ProductID`);

--
-- Indexes for table `shipping_addresses`
--
ALTER TABLE `shipping_addresses`
  ADD PRIMARY KEY (`AddressID`),
  ADD KEY `UserID` (`UserID`);

--
-- Indexes for table `stock`
--
ALTER TABLE `stock`
  ADD PRIMARY KEY (`productID`);

--
-- Indexes for table `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`UserID`),
  ADD UNIQUE KEY `Username` (`Username`),
  ADD UNIQUE KEY `Email` (`Email`),
  ADD UNIQUE KEY `Email_2` (`Email`),
  ADD UNIQUE KEY `Email_3` (`Email`),
  ADD UNIQUE KEY `Email_5` (`Email`),
  ADD UNIQUE KEY `Username_2` (`Username`,`Email`),
  ADD KEY `Email_4` (`Email`),
  ADD KEY `Username_3` (`Username`,`Email`);

--
-- Indexes for table `user_coupon_usage`
--
ALTER TABLE `user_coupon_usage`
  ADD PRIMARY KEY (`UsageID`),
  ADD KEY `UserID` (`UserID`),
  ADD KEY `CouponID` (`CouponID`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `categories`
--
ALTER TABLE `categories`
  MODIFY `CategoryID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=14;

--
-- AUTO_INCREMENT for table `coupons`
--
ALTER TABLE `coupons`
  MODIFY `CouponID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT for table `order`
--
ALTER TABLE `order`
  MODIFY `OrderID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=24;

--
-- AUTO_INCREMENT for table `order_items`
--
ALTER TABLE `order_items`
  MODIFY `OrderItemID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=71;

--
-- AUTO_INCREMENT for table `shipping_addresses`
--
ALTER TABLE `shipping_addresses`
  MODIFY `AddressID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=21;

--
-- AUTO_INCREMENT for table `stock`
--
ALTER TABLE `stock`
  MODIFY `productID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=28;

--
-- AUTO_INCREMENT for table `users`
--
ALTER TABLE `users`
  MODIFY `UserID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=27;

--
-- AUTO_INCREMENT for table `user_coupon_usage`
--
ALTER TABLE `user_coupon_usage`
  MODIFY `UsageID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=13;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `order`
--
ALTER TABLE `order`
  ADD CONSTRAINT `order_ibfk_1` FOREIGN KEY (`UserID`) REFERENCES `users` (`UserID`);

--
-- Constraints for table `order_items`
--
ALTER TABLE `order_items`
  ADD CONSTRAINT `order_items_ibfk_1` FOREIGN KEY (`OrderID`) REFERENCES `order` (`OrderID`),
  ADD CONSTRAINT `order_items_ibfk_2` FOREIGN KEY (`ProductID`) REFERENCES `stock` (`productID`);

--
-- Constraints for table `shipping_addresses`
--
ALTER TABLE `shipping_addresses`
  ADD CONSTRAINT `shipping_addresses_ibfk_1` FOREIGN KEY (`UserID`) REFERENCES `users` (`UserID`);

--
-- Constraints for table `user_coupon_usage`
--
ALTER TABLE `user_coupon_usage`
  ADD CONSTRAINT `user_coupon_usage_ibfk_1` FOREIGN KEY (`UserID`) REFERENCES `users` (`UserID`),
  ADD CONSTRAINT `user_coupon_usage_ibfk_2` FOREIGN KEY (`CouponID`) REFERENCES `coupons` (`CouponID`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
