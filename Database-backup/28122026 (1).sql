-- MySQL dump 10.13  Distrib 8.0.46, for Win64 (x86_64)
--
-- Host: localhost    Database: valousworlddatabase
-- ------------------------------------------------------
-- Server version	8.0.46

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `__efmigrationshistory`
--

DROP TABLE IF EXISTS `__efmigrationshistory`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `__efmigrationshistory` (
  `MigrationId` varchar(150) NOT NULL,
  `ProductVersion` varchar(32) NOT NULL,
  PRIMARY KEY (`MigrationId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `__efmigrationshistory`
--

LOCK TABLES `__efmigrationshistory` WRITE;
/*!40000 ALTER TABLE `__efmigrationshistory` DISABLE KEYS */;
INSERT INTO `__efmigrationshistory` VALUES ('20261012161846_InitialMySql','10.0.12'),('20261213170705_AddHomeContent','10.0.12'),('20261214000000_AddCategoryIdToHomeBanner','10.0.1'),('20261220193304_AddHomeBannerFields','10.0.12'),('20261228162412_bannershit','10.0.12'),('20261228182717_instaposts','10.0.12');
/*!40000 ALTER TABLE `__efmigrationshistory` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `addresses`
--

DROP TABLE IF EXISTS `addresses`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `addresses` (
  `AddressId` int NOT NULL AUTO_INCREMENT,
  `UserId` int NOT NULL,
  `FullName` varchar(100) NOT NULL,
  `Phone` varchar(20) NOT NULL,
  `Line1` varchar(200) NOT NULL,
  `Line2` varchar(200) DEFAULT NULL,
  `City` varchar(100) NOT NULL,
  `State` varchar(100) NOT NULL,
  `Pincode` varchar(10) NOT NULL,
  `Country` varchar(100) NOT NULL,
  `IsDefault` tinyint(1) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `UpdatedAt` datetime(6) DEFAULT NULL,
  PRIMARY KEY (`AddressId`),
  KEY `IX_Addresses_UserId_IsDefault` (`UserId`,`IsDefault`),
  CONSTRAINT `FK_Addresses_Users_UserId` FOREIGN KEY (`UserId`) REFERENCES `users` (`UserId`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `addresses`
--

LOCK TABLES `addresses` WRITE;
/*!40000 ALTER TABLE `addresses` DISABLE KEYS */;
/*!40000 ALTER TABLE `addresses` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `announcements`
--

DROP TABLE IF EXISTS `announcements`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `announcements` (
  `AnnouncementId` int NOT NULL AUTO_INCREMENT,
  `Text` varchar(300) NOT NULL,
  `DisplayOrder` int NOT NULL,
  `IsActive` tinyint(1) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `UpdatedAt` datetime(6) DEFAULT NULL,
  PRIMARY KEY (`AnnouncementId`),
  KEY `IX_Announcements_DisplayOrder` (`DisplayOrder`),
  KEY `IX_Announcements_IsActive` (`IsActive`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `announcements`
--

LOCK TABLES `announcements` WRITE;
/*!40000 ALTER TABLE `announcements` DISABLE KEYS */;
/*!40000 ALTER TABLE `announcements` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `cartitems`
--

DROP TABLE IF EXISTS `cartitems`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `cartitems` (
  `CartItemId` int NOT NULL AUTO_INCREMENT,
  `CartId` int NOT NULL,
  `ProductId` int NOT NULL,
  `Size` varchar(50) DEFAULT NULL,
  `Color` varchar(50) DEFAULT NULL,
  `Quantity` int NOT NULL,
  `UnitPrice` decimal(10,2) NOT NULL,
  `OriginalMRP` decimal(10,2) NOT NULL,
  `AddedAt` datetime(6) NOT NULL,
  PRIMARY KEY (`CartItemId`),
  KEY `IX_CartItems_CartId_ProductId_Size_Color` (`CartId`,`ProductId`,`Size`,`Color`),
  KEY `IX_CartItems_ProductId` (`ProductId`),
  CONSTRAINT `FK_CartItems_Carts_CartId` FOREIGN KEY (`CartId`) REFERENCES `carts` (`CartId`) ON DELETE CASCADE,
  CONSTRAINT `FK_CartItems_Products_ProductId` FOREIGN KEY (`ProductId`) REFERENCES `products` (`ProductId`) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `cartitems`
--

LOCK TABLES `cartitems` WRITE;
/*!40000 ALTER TABLE `cartitems` DISABLE KEYS */;
/*!40000 ALTER TABLE `cartitems` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `carts`
--

DROP TABLE IF EXISTS `carts`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `carts` (
  `CartId` int NOT NULL AUTO_INCREMENT,
  `UserId` int NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `UpdatedAt` datetime(6) DEFAULT NULL,
  PRIMARY KEY (`CartId`),
  UNIQUE KEY `IX_Carts_UserId` (`UserId`),
  CONSTRAINT `FK_Carts_Users_UserId` FOREIGN KEY (`UserId`) REFERENCES `users` (`UserId`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `carts`
--

LOCK TABLES `carts` WRITE;
/*!40000 ALTER TABLE `carts` DISABLE KEYS */;
/*!40000 ALTER TABLE `carts` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `categories`
--

DROP TABLE IF EXISTS `categories`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `categories` (
  `CategoryId` int NOT NULL AUTO_INCREMENT,
  `Name` longtext NOT NULL,
  `IsActive` tinyint(1) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  PRIMARY KEY (`CategoryId`),
  UNIQUE KEY `IX_Categories_CategoryId` (`CategoryId`)
) ENGINE=InnoDB AUTO_INCREMENT=9 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `categories`
--

LOCK TABLES `categories` WRITE;
/*!40000 ALTER TABLE `categories` DISABLE KEYS */;
INSERT INTO `categories` VALUES (1,'T-Shirt',1,'2026-10-12 16:30:30.989696'),(2,'Saree',1,'2026-10-15 17:16:34.649335'),(3,'Pants',1,'2026-10-15 17:16:43.132373'),(4,'Suits',1,'2026-10-15 17:16:47.700244'),(5,'Caps',1,'2026-10-15 17:16:52.817906'),(6,'Jacket',1,'2026-10-15 17:17:32.658999'),(8,'Kurta',1,'2026-10-17 14:21:06.709682');
/*!40000 ALTER TABLE `categories` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `homebanners`
--

DROP TABLE IF EXISTS `homebanners`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `homebanners` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Position` varchar(255) NOT NULL,
  `MediaType` longtext NOT NULL,
  `DesktopImage` longtext NOT NULL,
  `Title` longtext,
  `Subtitle` longtext,
  `ButtonText` longtext,
  `LinkUrl` longtext,
  `DisplayOrder` int NOT NULL,
  `IsActive` tinyint(1) NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `IX_HomeBanners_IsActive` (`IsActive`),
  KEY `IX_HomeBanners_Position` (`Position`)
) ENGINE=InnoDB AUTO_INCREMENT=8 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `homebanners`
--

LOCK TABLES `homebanners` WRITE;
/*!40000 ALTER TABLE `homebanners` DISABLE KEYS */;
INSERT INTO `homebanners` VALUES (7,'Hero','video','/uploads/banners/82a6c373a7aa4667846eb2d7a9c79d32.mp4',NULL,NULL,NULL,NULL,1,1);
/*!40000 ALTER TABLE `homebanners` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `instagramads`
--

DROP TABLE IF EXISTS `instagramads`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `instagramads` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Url` longtext NOT NULL,
  `Type` longtext NOT NULL,
  `DisplayOrder` int NOT NULL,
  `IsActive` tinyint(1) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `MediaUrl` varchar(400) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `IX_InstagramAds_DisplayOrder` (`DisplayOrder`),
  KEY `IX_InstagramAds_IsActive` (`IsActive`)
) ENGINE=InnoDB AUTO_INCREMENT=13 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `instagramads`
--

LOCK TABLES `instagramads` WRITE;
/*!40000 ALTER TABLE `instagramads` DISABLE KEYS */;
INSERT INTO `instagramads` VALUES (4,'https://www.instagram.com/reel/DZozcnXPM59/','reel',2,1,'2026-12-28 18:34:40.970143',NULL),(5,'https://www.instagram.com/reel/DQmLiQ9gKZt/','reel',3,1,'2026-12-28 18:34:47.390236',NULL),(6,'https://www.instagram.com/reel/DOaxrYND_23/','reel',4,1,'2026-12-28 18:34:54.470806',NULL),(7,'https://www.instagram.com/p/DfaBxtZN77I/','post',5,1,'2026-12-28 18:35:07.960562',NULL),(8,'https://www.instagram.com/p/DfZkOXhAtFO/','post',6,1,'2026-12-28 18:35:14.724190',NULL),(9,'https://www.instagram.com/p/DfZkOXhAtFO/','post',7,1,'2026-12-28 18:35:16.771446',NULL),(10,'https://www.instagram.com/p/DfZkOXhAtFO/','post',8,1,'2026-12-28 18:35:18.690031',NULL),(11,'https://www.instagram.com/p/DfZkOXhAtFO/','post',9,1,'2026-12-28 18:35:20.086603',NULL),(12,'https://www.instagram.com/share/G1uW9GO_A','post',10,1,'2026-12-28 19:08:44.920954',NULL);
/*!40000 ALTER TABLE `instagramads` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `orderitems`
--

DROP TABLE IF EXISTS `orderitems`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `orderitems` (
  `OrderItemId` int NOT NULL AUTO_INCREMENT,
  `OrderId` int NOT NULL,
  `ProductId` int NOT NULL,
  `ProductName` varchar(200) NOT NULL,
  `ProductImage` varchar(300) DEFAULT NULL,
  `Size` varchar(50) DEFAULT NULL,
  `Color` varchar(50) DEFAULT NULL,
  `Quantity` int NOT NULL,
  `UnitPrice` decimal(10,2) NOT NULL,
  `OriginalMRP` decimal(10,2) NOT NULL,
  `LineTotal` decimal(10,2) NOT NULL,
  PRIMARY KEY (`OrderItemId`),
  KEY `IX_OrderItems_OrderId` (`OrderId`),
  KEY `IX_OrderItems_ProductId` (`ProductId`),
  CONSTRAINT `FK_OrderItems_Orders_OrderId` FOREIGN KEY (`OrderId`) REFERENCES `orders` (`OrderId`) ON DELETE CASCADE,
  CONSTRAINT `FK_OrderItems_Products_ProductId` FOREIGN KEY (`ProductId`) REFERENCES `products` (`ProductId`) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `orderitems`
--

LOCK TABLES `orderitems` WRITE;
/*!40000 ALTER TABLE `orderitems` DISABLE KEYS */;
/*!40000 ALTER TABLE `orderitems` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `orders`
--

DROP TABLE IF EXISTS `orders`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `orders` (
  `OrderId` int NOT NULL AUTO_INCREMENT,
  `OrderNumber` varchar(50) NOT NULL,
  `UserId` int NOT NULL,
  `Status` varchar(30) NOT NULL,
  `Subtotal` decimal(10,2) NOT NULL,
  `Discount` decimal(10,2) NOT NULL,
  `Shipping` decimal(10,2) NOT NULL,
  `Total` decimal(10,2) NOT NULL,
  `PaymentMethod` varchar(50) NOT NULL,
  `PaymentStatus` varchar(30) NOT NULL,
  `RazorpayOrderId` varchar(100) DEFAULT NULL,
  `RazorpayPaymentId` varchar(100) DEFAULT NULL,
  `RazorpaySignature` varchar(200) DEFAULT NULL,
  `PaymentAttempts` int NOT NULL,
  `LastPaymentAttemptAt` datetime(6) DEFAULT NULL,
  `FailureReason` varchar(500) DEFAULT NULL,
  `ExpiresAt` datetime(6) DEFAULT NULL,
  `PaidAt` datetime(6) DEFAULT NULL,
  `RefundId` varchar(100) DEFAULT NULL,
  `RefundedAmount` decimal(10,2) DEFAULT NULL,
  `RefundedAt` datetime(6) DEFAULT NULL,
  `ShippingFullName` varchar(100) NOT NULL,
  `ShippingPhone` varchar(20) NOT NULL,
  `ShippingLine1` varchar(200) NOT NULL,
  `ShippingLine2` varchar(200) DEFAULT NULL,
  `ShippingCity` varchar(100) NOT NULL,
  `ShippingState` varchar(100) NOT NULL,
  `ShippingPincode` varchar(10) NOT NULL,
  `ShippingCountry` varchar(100) NOT NULL,
  `CourierName` varchar(100) DEFAULT NULL,
  `TrackingNumber` varchar(100) DEFAULT NULL,
  `ShippedAt` datetime(6) DEFAULT NULL,
  `DeliveredAt` datetime(6) DEFAULT NULL,
  `DelhiveryWaybill` varchar(50) DEFAULT NULL,
  `DelhiveryStatus` varchar(50) DEFAULT NULL,
  `LastTrackingSyncAt` datetime(6) DEFAULT NULL,
  `CodFee` decimal(10,2) NOT NULL,
  `CodCollectedAt` datetime(6) DEFAULT NULL,
  `CancelledAt` datetime(6) DEFAULT NULL,
  `CancelledBy` varchar(50) DEFAULT NULL,
  `CancellationReason` varchar(300) DEFAULT NULL,
  `RefundStatus` varchar(50) DEFAULT NULL,
  `PlacedAt` datetime(6) NOT NULL,
  `UpdatedAt` datetime(6) DEFAULT NULL,
  PRIMARY KEY (`OrderId`),
  UNIQUE KEY `IX_Orders_OrderNumber` (`OrderNumber`),
  KEY `IX_Orders_UserId` (`UserId`),
  CONSTRAINT `FK_Orders_Users_UserId` FOREIGN KEY (`UserId`) REFERENCES `users` (`UserId`) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `orders`
--

LOCK TABLES `orders` WRITE;
/*!40000 ALTER TABLE `orders` DISABLE KEYS */;
/*!40000 ALTER TABLE `orders` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `otplogs`
--

DROP TABLE IF EXISTS `otplogs`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `otplogs` (
  `OtpLogId` int NOT NULL AUTO_INCREMENT,
  `Phone` varchar(20) NOT NULL,
  `OtpCode` varchar(10) NOT NULL,
  `Purpose` varchar(30) NOT NULL,
  `IsUsed` tinyint(1) NOT NULL,
  `AttemptCount` int NOT NULL,
  `ExpiresAt` datetime(6) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  PRIMARY KEY (`OtpLogId`),
  KEY `IX_OtpLogs_ExpiresAt` (`ExpiresAt`),
  KEY `IX_OtpLogs_Phone` (`Phone`)
) ENGINE=InnoDB AUTO_INCREMENT=31 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `otplogs`
--

LOCK TABLES `otplogs` WRITE;
/*!40000 ALTER TABLE `otplogs` DISABLE KEYS */;
INSERT INTO `otplogs` VALUES (1,'9424369372','1234','Register',1,1,'2026-10-12 16:44:29.359822','2026-10-12 16:39:29.359971'),(2,'9424369372','1234','Login',1,1,'2026-10-12 18:11:13.906084','2026-10-12 18:06:13.906285'),(3,'9340930641','1234','Login',1,1,'2026-10-13 11:59:46.373319','2026-10-13 11:54:46.373497'),(4,'9340930641','1234','Login',1,1,'2026-10-13 12:00:13.062279','2026-10-13 11:55:13.062280'),(5,'9424369372','1234','Login',1,1,'2026-10-13 12:09:12.317695','2026-10-13 12:04:12.317697'),(6,'9424369372','1234','Login',1,1,'2026-10-13 12:13:44.811584','2026-10-13 12:08:44.811585'),(7,'9340930641','1234','Login',1,1,'2026-10-13 13:02:12.975934','2026-10-13 12:57:12.976091'),(8,'8962812465','1234','Register',1,1,'2026-10-13 13:03:28.663697','2026-10-13 12:58:28.663699'),(9,'8962812465','1234','Login',1,1,'2026-10-13 15:39:52.659745','2026-10-13 15:34:52.659873'),(10,'8962812465','1234','Login',1,1,'2026-10-14 06:20:33.846643','2026-10-14 06:15:33.846812'),(11,'9424369372','1234','Register',1,1,'2026-10-17 15:39:25.465316','2026-10-17 15:34:25.465456'),(12,'9424369372','1234','Login',1,1,'2026-10-17 15:41:06.629266','2026-10-17 15:36:06.629267'),(13,'9424369372','1234','Login',1,1,'2026-10-17 16:47:19.772301','2026-10-17 16:42:19.772422'),(14,'9424369372','1234','Login',1,1,'2026-10-17 18:59:42.689105','2026-10-17 18:54:42.689269'),(15,'9424369372','1234','Login',1,1,'2026-10-17 19:00:40.275641','2026-10-17 18:55:40.275643'),(16,'9424369372','1234','Login',1,1,'2026-10-17 19:01:48.621373','2026-10-17 18:56:48.621375'),(17,'8085682775','1234','Register',1,1,'2026-10-17 19:03:34.148211','2026-10-17 18:58:34.148212'),(18,'9340930641','1234','Login',1,1,'2026-10-18 12:46:59.761572','2026-10-18 12:41:59.761712'),(19,'8000000094','1234','Register',1,1,'2026-10-18 12:47:50.612967','2026-10-18 12:42:50.612968'),(20,'9340930641','1234','Login',1,1,'2026-10-18 16:32:54.952821','2026-10-18 16:27:54.952943'),(21,'8000000094','1234','Login',1,1,'2026-10-18 16:33:52.122983','2026-10-18 16:28:52.122984'),(22,'9340930641','1234','Login',1,1,'2026-10-18 16:35:20.682135','2026-10-18 16:30:20.682136'),(23,'8000000094','1234','Login',1,1,'2026-10-18 16:35:27.819953','2026-10-18 16:30:27.819954'),(24,'9340930641','1234','Login',1,1,'2026-10-21 17:17:43.957585','2026-10-21 17:12:43.957812'),(25,'8000000094','1234','Login',1,1,'2026-10-21 17:17:53.725419','2026-10-21 17:12:53.725438'),(26,'9340930641','1234','Login',1,1,'2026-10-24 20:42:20.549899','2026-10-24 20:37:20.550128'),(27,'8085682775','1234','Login',1,1,'2026-10-24 20:42:31.352397','2026-10-24 20:37:31.352399'),(28,'8085682775','1234','Login',1,1,'2026-10-25 09:26:59.833477','2026-10-25 09:21:59.833613'),(29,'8085682775','1234','Login',1,1,'2026-10-25 09:28:28.030583','2026-10-25 09:23:28.030584'),(30,'8080808080','1234','Login',1,1,'2026-10-25 09:38:23.546311','2026-10-25 09:33:23.546459');
/*!40000 ALTER TABLE `otplogs` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `paymentattempts`
--

DROP TABLE IF EXISTS `paymentattempts`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `paymentattempts` (
  `PaymentAttemptId` int NOT NULL AUTO_INCREMENT,
  `OrderId` int NOT NULL,
  `RazorpayOrderId` varchar(100) DEFAULT NULL,
  `RazorpayPaymentId` varchar(100) DEFAULT NULL,
  `Status` varchar(30) NOT NULL,
  `ErrorCode` varchar(100) DEFAULT NULL,
  `ErrorDescription` varchar(500) DEFAULT NULL,
  `ErrorReason` varchar(50) DEFAULT NULL,
  `ErrorStep` varchar(50) DEFAULT NULL,
  `Amount` decimal(10,2) NOT NULL,
  `AttemptedAt` datetime(6) NOT NULL,
  PRIMARY KEY (`PaymentAttemptId`),
  KEY `IX_PaymentAttempts_OrderId` (`OrderId`),
  KEY `IX_PaymentAttempts_RazorpayPaymentId` (`RazorpayPaymentId`),
  CONSTRAINT `FK_PaymentAttempts_Orders_OrderId` FOREIGN KEY (`OrderId`) REFERENCES `orders` (`OrderId`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `paymentattempts`
--

LOCK TABLES `paymentattempts` WRITE;
/*!40000 ALTER TABLE `paymentattempts` DISABLE KEYS */;
/*!40000 ALTER TABLE `paymentattempts` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `products`
--

DROP TABLE IF EXISTS `products`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `products` (
  `ProductId` int NOT NULL AUTO_INCREMENT,
  `Name` varchar(200) NOT NULL,
  `ShortDescription` varchar(500) DEFAULT NULL,
  `Description` longtext,
  `MRP` decimal(10,2) NOT NULL,
  `SalePrice` decimal(10,2) DEFAULT NULL,
  `SavePercent` int DEFAULT NULL,
  `CategoryId` int NOT NULL,
  `Sizes` varchar(200) DEFAULT NULL,
  `Colors` varchar(200) DEFAULT NULL,
  `Image1` varchar(300) NOT NULL,
  `Image2` varchar(300) NOT NULL,
  `Image3` varchar(300) DEFAULT NULL,
  `Image4` varchar(300) DEFAULT NULL,
  `VideoUrl` varchar(300) DEFAULT NULL,
  `SKU` varchar(100) DEFAULT NULL,
  `Brand` varchar(100) DEFAULT NULL,
  `Composition` varchar(200) DEFAULT NULL,
  `GSM` varchar(50) DEFAULT NULL,
  `PrintType` varchar(200) DEFAULT NULL,
  `Neckline` varchar(100) DEFAULT NULL,
  `FitType` varchar(100) DEFAULT NULL,
  `CountryOfProduction` varchar(100) DEFAULT NULL,
  `WashCare` longtext,
  `SizingNote` varchar(500) DEFAULT NULL,
  `MRPNote` varchar(200) DEFAULT NULL,
  `AdditionalNote` longtext,
  `Tags` varchar(1000) DEFAULT NULL,
  `Benefits` varchar(1000) DEFAULT NULL,
  `VoucherCode` varchar(100) DEFAULT NULL,
  `VoucherDiscountPercent` int DEFAULT NULL,
  `VoucherMinOrderValue` decimal(10,2) DEFAULT NULL,
  `VoucherMaxDiscount` decimal(10,2) DEFAULT NULL,
  `VoucherValidUntil` datetime(6) DEFAULT NULL,
  `VoucherIsActive` tinyint(1) NOT NULL,
  `IsActive` tinyint(1) NOT NULL,
  `IsFeatured` tinyint(1) NOT NULL,
  `IsNewArrival` tinyint(1) NOT NULL,
  `Stock` int NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `UpdatedAt` datetime(6) DEFAULT NULL,
  `WeightGrams` int NOT NULL,
  `LengthCm` int DEFAULT NULL,
  `WidthCm` int DEFAULT NULL,
  `HeightCm` int DEFAULT NULL,
  PRIMARY KEY (`ProductId`),
  UNIQUE KEY `IX_Products_ProductId` (`ProductId`),
  KEY `IX_Products_CategoryId` (`CategoryId`),
  CONSTRAINT `FK_Products_Categories_CategoryId` FOREIGN KEY (`CategoryId`) REFERENCES `categories` (`CategoryId`) ON DELETE RESTRICT
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `products`
--

LOCK TABLES `products` WRITE;
/*!40000 ALTER TABLE `products` DISABLE KEYS */;
INSERT INTO `products` VALUES (1,'T-Shirt','lorem ipsum dolor sit amet consectetur adipiscing elit aliqua atque non cum soluta harum et ','lorem ipsum dolor sit amet consectetur adipiscing elit aliqua atque non cum soluta harum et ex libero quibusdam deleniti amet tempor et occaecat id placeat eum occaecat nisi dolore harum aliqua cum consequat amet et quas culpa omnis similique irure culpa dolorem ut in culpa temporibus ut rerum fugiat dolore',999.00,NULL,NULL,1,'S,M,L,XL','Maroon,Balck,Brown','/uploads/products/2026/10/6a5d9588bbe34ca79b5acddc21809098.jpeg','/uploads/products/2026/10/5a01ee9b0e5b42069b063c0d8813378e.jpeg','/uploads/products/2026/10/7e21cd4fc5754ac4822f8a43ed09a56c.webp','/uploads/products/2026/10/eb752d724c744fb49ddef47dc09daf09.webp','/uploads/products/videos/2026/10/9a02d5737d7448e7891073f61a93a660.mp4',NULL,'Valous world','100% Cotton ','240','Embroediery','Round Neck','Relaxed Fit','India','Machine Wash',NULL,NULL,NULL,NULL,'7-Days-Return, Free Shipping','Kurta100',20,1500.00,NULL,'2026-10-21 21:58:00.000000',1,1,0,1,100,'2026-10-12 16:38:03.485446','2026-10-24 23:42:34.727002',500,NULL,NULL,NULL),(2,'Boot Cut Pants for men','Lorem ipsum is a standardized placeholder or dummy text used widely in graphic de','Lorem ipsum is a standardized placeholder or dummy text used widely in graphic de',999.00,499.00,50,3,'S,M,L,Free size','Black','/uploads/products/2026/10/e55a974c396e4d9fa559d87e8f72b03e.webp','/uploads/products/2026/10/5ab167711d3449bbab8a85afb50d19d5.webp','/uploads/products/2026/10/79a4bf09565e43e095063fc059009fb5.webp',NULL,'/uploads/products/videos/2026/10/010558bf01f349e6b4145e4d19c62b85.mp4',NULL,'H&M','100% Cotton ','250',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,'BOOT10',10,1300.00,NULL,'2026-10-20 19:48:00.000000',1,1,0,1,100,'2026-10-17 14:19:46.111406','2026-10-24 23:42:05.046213',500,NULL,NULL,NULL),(3,'Kurta for girls','Lorem ipsum is a standardized placeholder or dummy text used widely in graphic de',NULL,599.00,NULL,NULL,8,NULL,NULL,'/uploads/products/2026/10/37d777ca237d425781704609f5996622.webp','/uploads/products/2026/10/50481919f3344f0da62b0bb6a5e8aaf9.webp','/uploads/products/2026/10/2af96b5a3318435083eeaf58c4c5e622.webp','/uploads/products/2026/10/40e5f68694a6451998292287aec9fabb.webp','/uploads/products/videos/2026/10/f1f20d19a0904a038f7e4715a9fcd3e1.mp4',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,'Kurta1000',100,499.00,100.00,'2026-11-07 21:00:00.000000',0,1,0,1,100,'2026-10-17 14:21:47.911433','2026-10-25 00:05:17.982538',500,NULL,NULL,NULL);
/*!40000 ALTER TABLE `products` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `refreshtokens`
--

DROP TABLE IF EXISTS `refreshtokens`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `refreshtokens` (
  `TokenId` int NOT NULL AUTO_INCREMENT,
  `UserId` int NOT NULL,
  `Token` longtext NOT NULL,
  `ExpiryDate` datetime(6) NOT NULL,
  `IsRevoked` tinyint(1) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  PRIMARY KEY (`TokenId`),
  KEY `IX_RefreshTokens_UserId` (`UserId`),
  CONSTRAINT `FK_RefreshTokens_Users_UserId` FOREIGN KEY (`UserId`) REFERENCES `users` (`UserId`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=87 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `refreshtokens`
--

LOCK TABLES `refreshtokens` WRITE;
/*!40000 ALTER TABLE `refreshtokens` DISABLE KEYS */;
INSERT INTO `refreshtokens` VALUES (1,1,'Qadaz2haaEtswjzjSeylNz+DH7ZrCSAzG1aK0J3fmgQo+3nW9geg8xWb1geoiOwMi+6NpZNHl6u3XfFCLZfJLA==','2026-10-19 16:26:29.176506',0,'2026-10-12 16:26:29.176382'),(3,1,'ASms42mBRqNhjzvxxuRi2pHVhQtM8pH2nWisuEYXN/BSaj6FsQXpe2zv9Wa86IIdw+rCSbalyAX1e48NyBcnSg==','2026-10-19 16:43:10.154971',0,'2026-10-12 16:43:10.154971'),(5,1,'LBtQUtx+NfWskZDyBvwe5TTC5JhGxJeGxJlKCmzb8+Ea2DVPiF36By8nvE9rgueUAXarTvxn7+gc+tmB6T6Brw==','2026-10-19 18:35:50.138801',0,'2026-10-12 18:35:50.138675'),(6,1,'kxdWTuV9WpnsgYZqKB9PXfW1CmGgzvvQrprHVZtSf+oywfrTMb4ibaKMrsHF0hfy0Dm7QYEBCmbYZdkQD9JJCA==','2026-10-20 11:51:46.025369',0,'2026-10-13 11:51:46.025103'),(7,1,'Nq5wjPaYC2zzCZsIn9lRF6b+D6+eLKzJSz9n8lsaRgs+kmr3Z7a1d0osunuKFmicStfC0yelCDNTsrkdYyKxuw==','2026-10-20 11:54:52.069089',0,'2026-10-13 11:54:52.069089'),(8,1,'yCTT40b0E7WQHx20/THD5xi5KJA2f/RH51BqAnDBSaYcQmyw6PI1jX/cab+qHwy6jMIB/4K64S8WlShkyX+d0w==','2026-10-20 11:55:15.611748',0,'2026-10-13 11:55:15.611748'),(9,1,'iP096sAZq7EgT+UT7qADQi8uLtbgRFLcpxAjsYjP3bX0dFg2AeZhSYhUB2+fG9eEOWkoDZdm+DvdHNlEmKBInQ==','2026-10-20 11:59:34.716817',0,'2026-10-13 11:59:34.716817'),(11,1,'3xvwHr/9QSUTS0V8Pwe1uPdm9foZhOABCSB5UinDjrvg9/1mba3U82O3UwaCiE5LEEeonBbVgG7th0hCWLOpeQ==','2026-10-20 12:07:09.455971',0,'2026-10-13 12:07:09.455970'),(13,1,'3KotcZMW0T2GcsAMXLyJ9RBgCFnXSsr3mJneWZ1//T0gFs3PEYjrD57KjLDzSlGuIoihqlnBtXJHqZb6TO1Rdw==','2026-10-20 12:57:49.811626',0,'2026-10-13 12:57:49.811497'),(15,1,'9HlyOVS/B/shdmGyVBxLAOWZ/doaxhL7e/P4emEUsD+QXXujMr/j41YWPTUxlGYCzrutEmkJjihBrDe10m8HOg==','2026-10-20 15:33:29.969848',0,'2026-10-13 15:33:29.969721'),(17,1,'nYcwTJP6m83OtC62IsJtjEWBD2j054UyuA9ZbXZgN9Fhn2d/M7XYTqML6CbKxxoWScb+045xE6I5rPGTOIzQ3g==','2026-10-20 16:05:51.191692',0,'2026-10-13 16:05:51.191569'),(18,1,'Qs4v4XTk2DsqhKStDD7Rmu7n6skRlqC6KUs1JPcwalcdkqXDwqIXgNeIk28OgsjFH4JFNnzuPbLpx4/64J2PFw==','2026-10-21 06:14:25.478149',0,'2026-10-14 06:14:25.478000'),(20,1,'cR420a6b2+zwv8PpDrQb2nji2TcI9+DOb/NrsPyxK0Nb1fa+9IssAh4ONOcsy0yqUu5t/dfsHyaUFT+3s1DfxQ==','2026-10-22 16:52:36.973584',0,'2026-10-15 16:52:36.973453'),(21,1,'NFknkxqoH6I5NlHWp4JHtS5B5tNkq32XRfig8jcydUGVPqkjLxl/qmdnCaWMqlYSRtCNz539hrb+PT0Mq9oEdw==','2026-10-22 18:15:54.184776',0,'2026-10-15 18:15:54.184635'),(22,1,'MlcW+1qMvbT9fzGHKpkV//uTaMXzPTRD64LVI5kxQmx7d+AA6euK5BUDk3uKH08AmVAaOTrp7aq/6rH6WGVgrg==','2026-10-24 09:37:34.702664',0,'2026-10-17 09:37:34.702541'),(23,1,'eXUe9mw0F1cN82RgU1TL+d1NB4EAa6lHtQB+oZy2q7xqO52Tj62TlJyYJBJJCZH4J92/RIY0IBfHBFq3mfM1cQ==','2026-10-24 12:47:50.393859',0,'2026-10-17 12:47:50.393858'),(24,1,'qV6o6unAKKZIZjdb99Q477UcKzXp1nbFoMupLbQnUTF0g1F7bSrClex3bcbPgT/pQBWxCJYMThElVAgRRPV8CQ==','2026-10-24 12:49:24.958978',0,'2026-10-17 12:49:24.958978'),(25,1,'33ooRxXHh9zN8YszGfMh0q41AEV96Df/TEs4090/mqiJYACnGHDijh4EFtznmzXGsPodBXv/GIQNzRzgptkkbg==','2026-10-24 14:17:46.450953',0,'2026-10-17 14:17:46.450799'),(26,1,'EZVcR/h0fA867Xl667vVF2vkL4n/Yqy9guhrcIDCe1CMi4aViPSJvZKDqitRmXlXhNsPIPt8/QCzgErNbtvI/g==','2026-10-24 15:24:18.121885',0,'2026-10-17 15:24:18.121729'),(28,1,'n+plIYreE8R5OKY1YAlB9GDpjVwa+oCxPp3STHCqAHeFj5bVTu9CDJIHIsw3qM9HrxAMNTLwjTZjHEs2z9hcDg==','2026-10-24 15:35:24.784463',0,'2026-10-17 15:35:24.784463'),(30,1,'7KGQKxMHxFnOp1woV4Vhs4dLLger9sPRmwsIiVGQF+2EshGXFJmzTBgPUHi/w/0igpkMPSs3W4wcinDlnDDCBQ==','2026-10-24 16:32:20.085693',0,'2026-10-17 16:32:20.085543'),(32,1,'c3HkkyUXhG2dxXO+AOeg5DtbHJFa3lPxWJVxXWNhhD3xe2NdhPXvgEXZoSnqKhI/S95w4T28gJo/6KTetlmWcg==','2026-10-24 18:53:19.097306',0,'2026-10-17 18:53:19.097086'),(34,1,'EtKajlHgEWZPCyM3mCn9hFigG/L15oUOqdIHsrvOC1p0PEE/nt0FhrVXHyNdXwhiKv/XSBv3FqaDQd5jMsNSqA==','2026-10-24 18:54:56.937802',0,'2026-10-17 18:54:56.937802'),(36,1,'j1bGrfGXIhJpQPVmTHAQb3Sb0h3MxmBrn3NcMc9xhTZV9AdwD8Gtenv8NZPKixnN1zRW2NKuCLl/sEglklvXmA==','2026-10-24 18:56:20.734330',0,'2026-10-17 18:56:20.734330'),(38,1,'j5X/PBeUIo7QC1trCxZzn0KHXoc6rD6mdzmArmN4WGZA9cyjukM1rC2ZJcS1BGLQOpsthhat0/arsscba8XOWA==','2026-10-24 18:57:56.695060',0,'2026-10-17 18:57:56.695060'),(40,1,'6EabIlBEzc+vXHCDhUb0+y3Zxv1SX6v0xuZhqyVsIxCZ1sl5Ltz5RxWhKLFDBDiqcNGEVG8PPBwxCAlnDW5C/Q==','2026-10-25 12:40:57.764568',0,'2026-10-18 12:40:57.764442'),(41,1,'0olaTB3t7y1cBcAv9rJou3BxXU1JxkjwJcrII+BwsXaRJ3agp5p3FX9hhPy8d6DyZRtAaNzKGyO/5gXyYun1WA==','2026-10-25 12:42:03.686536',0,'2026-10-18 12:42:03.686536'),(43,1,'d3PCvY955xrMjX5s9X1Vo5o+trDPzeEpbfa9KoWVK6H28hlpm/p6G5KOZk958E3Z/9mWykv+m7mSNdVvFzJ1CA==','2026-10-25 16:27:57.317077',0,'2026-10-18 16:27:57.316899'),(45,1,'+Agq9eEswM6+sTyrrOzP2MglpT3riiudT1jeOBz5NM6SYa2T+fQAzujZxabounD/wnSEntJbMb3VucifVAjlFQ==','2026-10-25 16:29:40.881164',0,'2026-10-18 16:29:40.881164'),(46,1,'r/lF34vZuelzmv1KrBxCCug3k+AjEYUlPb0vWoW+3i6ekIGnUOqwP/R46UgpBtEKuRr0GVR+tCii7Qam1mziqQ==','2026-10-25 16:30:22.408977',0,'2026-10-18 16:30:22.408977'),(48,1,'spuAh2Om90AmAoyeq0dbHkHBiIEdySD5PpVkow4291/RFIdGUDMheOm1emH1SGEberwuCGtA+iauvwdqUg0Y4A==','2026-10-28 17:12:34.214653',0,'2026-10-21 17:12:34.214398'),(49,1,'tD+hS6JY0A3+ED9iNwyYV3y+GfgSB75sJJvpSq/PigqG/G4mdYwLMVXBo8YtSfrgcK8F/w5jU4yEi/NvH7BJ6g==','2026-10-28 17:12:46.260194',0,'2026-10-21 17:12:46.260193'),(51,1,'z1Iv8CMut3953XHuXjdITZvYOLzegSaoklUUYh2h3FTYUHurtEF0rU/1BHEw8ojTnJtc6ZGZQ8vWsLpUaMpF3A==','2026-10-31 20:26:53.521148',0,'2026-10-24 20:26:53.520976'),(52,1,'YuQhana8fpcimhy9qrrqjiEE/oqEaP8aCzrja2NH7/0MBUlR7e9OCkz2U21EjcFp1aoQMuIG4EqMVUbDDFFgQg==','2026-10-31 20:37:22.970025',0,'2026-10-24 20:37:22.969846'),(54,1,'gczxjWve3/0OZSyX5W9rB3unW4aKgyDgeChhAZMJNldi+LKxcxXkY98T9hwzii7qvtmd+Ap50a17tHDkFT3rCw==','2026-10-31 20:57:41.294766',0,'2026-10-24 20:57:41.294639'),(58,1,'WjsJPujY17lLiceoV5Oq83NKsCd1j8iXoTqD7NP1HyIbdw9D8tC8WSKIkd/ueQRwKSOY/wSEiFWrWGozv58l0Q==','2026-11-03 14:06:42.141348',0,'2026-10-27 14:06:42.141227'),(63,1,'CmJR5okN3xS4KDCfJFw2fBAUbjL5JK4Z3AsuoUvyo578xHeLWhoHWz77W1sxg637IZpWFk43fIxDHvrdyisCNw==','2026-12-05 09:48:31.803845',0,'2026-11-28 09:48:31.803686'),(64,1,'IVNYD9G1jCFJ1qMuMOYqED5TMFTQXiklH5JhauOeLkHrjgEPf/TekUTYliyK2v/8rQmXOd/URJexfYAco5xGYQ==','2026-12-05 09:48:39.788810',0,'2026-11-28 09:48:39.788810'),(65,1,'MHaQzO4AgO2jbwNvVJad1amZQSQzEFKX26dqyZyk0tITdkt2cxdOGl90EfGr8NRnxrrbbBMJ46cGB64A9g57Dg==','2026-12-05 10:05:15.321826',0,'2026-11-28 10:05:15.321653'),(66,8,'i7xoroclkvlN5U5NG46VNvanpqOjxwIpDYO7C7bsoYPMF2Qqi70BPZyvx3bxnSO6eKxem7ts9YM4QSM33xTKOQ==','2026-12-05 10:06:22.515796',0,'2026-11-28 10:06:22.515795'),(67,1,'AA6xPD0YXJPiMJYGosX/tBx1HQlgPmtPkYDMJF/B1AAlXVqiQMMIVXLEuxVPJ9K+H0+B06FL0Zl/fsrq7nsoyQ==','2026-12-05 10:07:18.826089',0,'2026-11-28 10:07:18.826089'),(68,1,'sWVCmiFjZqJZXK2Hww3/psar2p7fp9pnRr5mKaIFiuhNbDb1VtQxilf04hux1TuQhXSnNiGezC5YNcXiOFAAUg==','2026-12-05 10:09:05.371718',0,'2026-11-28 10:09:05.371717'),(69,1,'P6sIIOOmTSJmg0FrkkMBiw2vsnJWRW7vsfmy8fJbzpCPLIqSpcSV5EoD20aUKK95lCOgVhG7IcH5zviFKZSSvw==','2026-12-05 10:32:04.844618',0,'2026-11-28 10:32:04.844426'),(70,9,'9xqTI17taUsDHQanqrkcIBXObRGm0AHfPM4qu3xgvi98CWddPkIktM4bMZJyTqUG5Zt/RLsQrwYHBy5FksCftA==','2026-12-05 10:33:22.350759',0,'2026-11-28 10:33:22.350759'),(71,9,'2K2VTwIP4V8c/pdyEbnRudwk3FN3l/o3HGyxCkADso1SNjEUf78Z6vu0P+930pvodVcBChupKAoFAAV84f+Wrg==','2026-12-05 10:33:46.742883',0,'2026-11-28 10:33:46.742883'),(72,9,'4J/z4rtd/YoE6yvbC12+v2RT+CTPziZKMvImOHEGlknwBqIU7AxjhSNwZ2yATyGSsPa/KtFMfEOzCfGgZSOQsA==','2026-12-05 10:53:43.670461',0,'2026-11-28 10:53:43.670270'),(73,1,'2w3yEKK56jpY0jP2aCVW/9vyvUvNgBEuXNtRvSFsAaOW3BU/Wq9gf1SaBUr6EiCKnsgaX9RC+JVGoaV5LrTQYQ==','2026-12-05 10:54:11.817471',0,'2026-11-28 10:54:11.817471'),(74,9,'7RCTicp+clGInxGnYCdQ4HuTexe8tLVVIWD/yWhbQcYsztiivIqU33lzenOZcO3YzhmAoGfZ2Bhp0Z82J8rQ8A==','2026-12-05 10:54:19.841054',0,'2026-11-28 10:54:19.841054'),(75,1,'d4FibuoXB7EenSZ1LBQRu6lcl04s8NZyfrtFPiEc33fIZm08Su3yFpLF+3/0BrjvyRnuiBckj2M7Z5tzJXIhPQ==','2026-12-05 10:54:54.002123',0,'2026-11-28 10:54:54.002122'),(76,1,'rtMdB0/4Nu3nyG/quUW3R42ViisdE729txdT6mycIUK08wHaDT0/YKXJTR90R40nXdDH83YWQF4LoGRXGIIq2Q==','2026-12-20 15:49:10.519698',0,'2026-12-13 15:49:10.519528'),(77,9,'AUBVcJwgHGAVAzJ/RFKyx8W6ndv9kG300pbGQ+HpqoRDJSyIn4w7TpqROCazcO+6JA0M1MYTkUb2m+ZdpVK8bg==','2026-12-20 16:34:12.163820',0,'2026-12-13 16:34:12.163671'),(78,10,'QBdoBE1ssj+9Dn39llcuLl6Sxui8c/TuoRS9XeOgl5dXdLXop7gBBoYYloIu6cligcApRHR/nyCqI9FAb21crQ==','2026-12-20 16:41:19.348860',0,'2026-12-13 16:41:19.348736'),(79,1,'+iqnmM6/YWXgqn/EsoUkXxGlNkeTN4uVu6HWcuBhSRiBgjO6QFCva1ZEKz2IyZkITVOap+YKZBGHUMo+eLs5wQ==','2026-12-20 16:48:44.759442',0,'2026-12-13 16:48:44.759319'),(80,1,'g47X88hvl0A4GTyUsrAaKtiYOaqjDgBOeJ6/q5F+0VHyB7GHcr16oUZoKpR+NIhxl7ttferrShc/sp8lhjgOGQ==','2026-12-20 22:47:53.849486',0,'2026-12-13 22:47:53.849359'),(81,1,'drcrSaCk98eOHxKkWpp7t7K0z0/VXExCQ+oUTlOmdP6xs+E0PuJc8lO0GRGMVqoIUQdU9/HunU3quI9SE0y5Ng==','2026-12-27 17:34:09.704317',0,'2026-12-20 17:34:09.704134'),(82,1,'q41mbWckIJ6IOxGcBF9kkDXbKyIPkFmpvSJTsDeZGbCUFtD6xFpafgngqyLW5MkfGmm5StuZDlwmrTjRIfEBSQ==','2026-12-27 18:51:50.649348',0,'2026-12-20 18:51:50.649224'),(83,1,'1t9CnbeEJ2u2Z96/gR6E1TlvFUPjVqeChvFFKAYkSNJzN/teIV8dRpwPQEVLS0RzUCUXOaceMyaMwnXWrYmifQ==','2026-12-27 19:42:32.181822',0,'2026-12-20 19:42:32.181663'),(84,1,'5vQSpuVO438OeHrLfy08yyI43DJZ1iDCNbm3LwjPc6kOreMKv43WMytWRN1AedLMpid5QppZ8pqRKys5tRLOrQ==','2027-01-04 15:11:06.271122',0,'2026-12-28 15:11:06.270895'),(85,1,'5WW/WzdMTpS7p3qyGsKJpiOrUGEmUQag5a5uSkMuSo+9Mq0ZLbiPzZ+hgBUKuN1F7Ujn5HRXnFNUsEXL1D5wSw==','2027-01-04 17:21:09.293343',0,'2026-12-28 17:21:09.291374'),(86,1,'qNdfZC2Vh1FgtppLDID1D4PGmsi/cSY1JqbyqnJYvBG34m2LL1u5+5DMo2reYB3uzvehE7t7Db2Si1JY/qqyLw==','2027-01-04 17:33:55.648118',0,'2026-12-28 17:33:55.647960');
/*!40000 ALTER TABLE `refreshtokens` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `roles`
--

DROP TABLE IF EXISTS `roles`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `roles` (
  `RoleId` int NOT NULL AUTO_INCREMENT,
  `RoleName` varchar(255) NOT NULL,
  PRIMARY KEY (`RoleId`),
  UNIQUE KEY `IX_Roles_RoleName` (`RoleName`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `roles`
--

LOCK TABLES `roles` WRITE;
/*!40000 ALTER TABLE `roles` DISABLE KEYS */;
INSERT INTO `roles` VALUES (1,'Admin'),(2,'User');
/*!40000 ALTER TABLE `roles` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `users`
--

DROP TABLE IF EXISTS `users`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `users` (
  `UserId` int NOT NULL AUTO_INCREMENT,
  `FullName` longtext NOT NULL,
  `Email` varchar(255) DEFAULT NULL,
  `Password` longtext,
  `Phone` varchar(255) DEFAULT NULL,
  `RoleId` int NOT NULL,
  `IsActive` tinyint(1) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `UpdatedAt` datetime(6) DEFAULT NULL,
  PRIMARY KEY (`UserId`),
  UNIQUE KEY `IX_Users_Email` (`Email`),
  UNIQUE KEY `IX_Users_Phone` (`Phone`),
  KEY `IX_Users_RoleId` (`RoleId`),
  CONSTRAINT `FK_Users_Roles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `roles` (`RoleId`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `users`
--

LOCK TABLES `users` WRITE;
/*!40000 ALTER TABLE `users` DISABLE KEYS */;
INSERT INTO `users` VALUES (1,'Super Admin','ashishrajlife@gmail.com','1234','9340930641',1,1,'2026-10-12 21:53:01.000000',NULL),(8,'Ashish Raj','ashishraj8962@gmail.com',NULL,NULL,2,1,'2026-11-28 10:06:22.482836',NULL),(9,'Ashish raj','ashishrajandco@gmail.com','8962178595Ark$','8962812465',2,1,'2026-11-28 10:33:22.311191',NULL),(10,'ASHISH RAJ','ashishraj8962812465@gmail.com','9sZVcEZw8dkSK3S','9424369372',2,1,'2026-12-13 16:41:18.984684',NULL);
/*!40000 ALTER TABLE `users` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `webhookevents`
--

DROP TABLE IF EXISTS `webhookevents`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `webhookevents` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `EventId` varchar(100) NOT NULL,
  `EventType` varchar(60) DEFAULT NULL,
  `RazorpayOrderId` varchar(100) DEFAULT NULL,
  `RazorpayPaymentId` varchar(100) DEFAULT NULL,
  `Payload` longtext NOT NULL,
  `Status` varchar(20) NOT NULL,
  `Attempts` int NOT NULL,
  `Error` varchar(1000) DEFAULT NULL,
  `ReceivedAt` datetime(6) NOT NULL,
  `ProcessedAt` datetime(6) DEFAULT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `IX_WebhookEvents_EventId` (`EventId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `webhookevents`
--

LOCK TABLES `webhookevents` WRITE;
/*!40000 ALTER TABLE `webhookevents` DISABLE KEYS */;
/*!40000 ALTER TABLE `webhookevents` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-12-29  1:12:33
