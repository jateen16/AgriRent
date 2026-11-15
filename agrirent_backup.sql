-- MySQL dump 10.13  Distrib 8.0.46, for Win64 (x86_64)
--
-- Host: localhost    Database: AgricultureEquipmentRentalDB
-- ------------------------------------------------------
-- Server version	8.0.46

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Current Database: `AgricultureEquipmentRentalDB`
--

CREATE DATABASE /*!32312 IF NOT EXISTS*/ `AgricultureEquipmentRentalDB` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;

USE `AgricultureEquipmentRentalDB`;

--
-- Table structure for table `__efmigrationshistory`
--

DROP TABLE IF EXISTS `__efmigrationshistory`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `__efmigrationshistory` (
  `MigrationId` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `ProductVersion` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`MigrationId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `__efmigrationshistory`
--

LOCK TABLES `__efmigrationshistory` WRITE;
/*!40000 ALTER TABLE `__efmigrationshistory` DISABLE KEYS */;
INSERT INTO `__efmigrationshistory` VALUES ('20260829062349_InitialCreate','9.0.2');
/*!40000 ALTER TABLE `__efmigrationshistory` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `aspnetroleclaims`
--

DROP TABLE IF EXISTS `aspnetroleclaims`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `aspnetroleclaims` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `RoleId` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `ClaimType` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci,
  `ClaimValue` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci,
  PRIMARY KEY (`Id`),
  KEY `IX_AspNetRoleClaims_RoleId` (`RoleId`),
  CONSTRAINT `FK_AspNetRoleClaims_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `aspnetroles` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `aspnetroleclaims`
--

LOCK TABLES `aspnetroleclaims` WRITE;
/*!40000 ALTER TABLE `aspnetroleclaims` DISABLE KEYS */;
/*!40000 ALTER TABLE `aspnetroleclaims` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `aspnetroles`
--

DROP TABLE IF EXISTS `aspnetroles`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `aspnetroles` (
  `Id` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Name` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `NormalizedName` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `ConcurrencyStamp` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `RoleNameIndex` (`NormalizedName`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `aspnetroles`
--

LOCK TABLES `aspnetroles` WRITE;
/*!40000 ALTER TABLE `aspnetroles` DISABLE KEYS */;
INSERT INTO `aspnetroles` VALUES ('1997c4d2-1b3a-43ef-9a7f-eff83b39ee6c','Admin','ADMIN',NULL),('717916be-b956-4bf9-be3e-bfc212e5fccf','Farmer','FARMER',NULL),('99b7ba94-ef36-422d-bb09-2a65fa484640','Organization','ORGANIZATION',NULL),('eb4d5118-cd17-4bcd-9c5f-72ee4f87d442','Owner','OWNER',NULL);
/*!40000 ALTER TABLE `aspnetroles` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `aspnetuserclaims`
--

DROP TABLE IF EXISTS `aspnetuserclaims`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `aspnetuserclaims` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `UserId` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `ClaimType` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci,
  `ClaimValue` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci,
  PRIMARY KEY (`Id`),
  KEY `IX_AspNetUserClaims_UserId` (`UserId`),
  CONSTRAINT `FK_AspNetUserClaims_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `aspnetuserclaims`
--

LOCK TABLES `aspnetuserclaims` WRITE;
/*!40000 ALTER TABLE `aspnetuserclaims` DISABLE KEYS */;
/*!40000 ALTER TABLE `aspnetuserclaims` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `aspnetuserlogins`
--

DROP TABLE IF EXISTS `aspnetuserlogins`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `aspnetuserlogins` (
  `LoginProvider` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `ProviderKey` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `ProviderDisplayName` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci,
  `UserId` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`LoginProvider`,`ProviderKey`),
  KEY `IX_AspNetUserLogins_UserId` (`UserId`),
  CONSTRAINT `FK_AspNetUserLogins_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `aspnetuserlogins`
--

LOCK TABLES `aspnetuserlogins` WRITE;
/*!40000 ALTER TABLE `aspnetuserlogins` DISABLE KEYS */;
/*!40000 ALTER TABLE `aspnetuserlogins` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `aspnetuserroles`
--

DROP TABLE IF EXISTS `aspnetuserroles`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `aspnetuserroles` (
  `UserId` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `RoleId` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`UserId`,`RoleId`),
  KEY `IX_AspNetUserRoles_RoleId` (`RoleId`),
  CONSTRAINT `FK_AspNetUserRoles_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `aspnetroles` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_AspNetUserRoles_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `aspnetuserroles`
--

LOCK TABLES `aspnetuserroles` WRITE;
/*!40000 ALTER TABLE `aspnetuserroles` DISABLE KEYS */;
INSERT INTO `aspnetuserroles` VALUES ('1e815ec5-0699-498b-a887-6f85afec8dad','1997c4d2-1b3a-43ef-9a7f-eff83b39ee6c'),('09b3c93e-9669-4805-82dc-283375843817','717916be-b956-4bf9-be3e-bfc212e5fccf'),('12996631-88dc-4991-803f-becd08f4876d','717916be-b956-4bf9-be3e-bfc212e5fccf'),('386db53d-bb8f-4df0-a817-73dfc3eebe32','717916be-b956-4bf9-be3e-bfc212e5fccf'),('94380395-f78f-40b8-add2-385717a09452','717916be-b956-4bf9-be3e-bfc212e5fccf'),('dbea70a3-0c19-41dd-8278-f9bff59eac4d','717916be-b956-4bf9-be3e-bfc212e5fccf'),('e8eb8ccb-5977-4e97-9aa7-b50239aba335','99b7ba94-ef36-422d-bb09-2a65fa484640'),('eb62fb87-b9dc-47f8-88f2-d1bd948b232f','99b7ba94-ef36-422d-bb09-2a65fa484640'),('3dfefc35-6c86-4e79-a3e1-5ccbd1710684','eb4d5118-cd17-4bcd-9c5f-72ee4f87d442'),('8a423a04-8b6d-4ca2-bfc0-7a7cbf6e3f5c','eb4d5118-cd17-4bcd-9c5f-72ee4f87d442'),('c025143c-8730-4f5e-ac59-4cf23687f664','eb4d5118-cd17-4bcd-9c5f-72ee4f87d442');
/*!40000 ALTER TABLE `aspnetuserroles` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `aspnetusers`
--

DROP TABLE IF EXISTS `aspnetusers`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `aspnetusers` (
  `Id` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `FullName` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Address` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Village` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Taluka` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `District` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `State` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Pincode` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `ProfileImagePath` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci,
  `IsVerified` tinyint(1) NOT NULL,
  `IsActive` tinyint(1) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `UserName` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `NormalizedUserName` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Email` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `NormalizedEmail` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `EmailConfirmed` tinyint(1) NOT NULL,
  `PasswordHash` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci,
  `SecurityStamp` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci,
  `ConcurrencyStamp` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci,
  `PhoneNumber` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci,
  `PhoneNumberConfirmed` tinyint(1) NOT NULL,
  `TwoFactorEnabled` tinyint(1) NOT NULL,
  `LockoutEnd` datetime(6) DEFAULT NULL,
  `LockoutEnabled` tinyint(1) NOT NULL,
  `AccessFailedCount` int NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `UserNameIndex` (`NormalizedUserName`),
  KEY `EmailIndex` (`NormalizedEmail`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `aspnetusers`
--

LOCK TABLES `aspnetusers` WRITE;
/*!40000 ALTER TABLE `aspnetusers` DISABLE KEYS */;
INSERT INTO `aspnetusers` VALUES ('09b3c93e-9669-4805-82dc-283375843817','Ganesh More','Shahapur, Shahapur, Thane','Shahapur','Shahapur','Thane','Maharashtra','421601',NULL,1,1,'2026-09-04 15:16:22.135734','farmer5@example.com','FARMER5@EXAMPLE.COM','farmer5@example.com','FARMER5@EXAMPLE.COM',1,'AQAAAAIAAYagAAAAENbQ2Z5nfDqe6Q++Kcnp6d8RRvA8txVOxI4l+5b3HATgQvtl1p84mRObitra3xZJlA==','7UCYIZNPEYNSF4MC4TP6SGYB3NKZ5T2P','e6738451-8b3b-4a43-91f5-36604bb8fefb','9876543005',0,0,NULL,1,0),('12996631-88dc-4991-803f-becd08f4876d','Amit Deshmukh','Karad, Karad, Satara','Karad','Karad','Satara','Maharashtra','415110',NULL,1,1,'2026-09-04 15:16:21.947852','farmer3@example.com','FARMER3@EXAMPLE.COM','farmer3@example.com','FARMER3@EXAMPLE.COM',1,'AQAAAAIAAYagAAAAEB5C8FpDRj11YFdwWYB1ZeWdYsoxGXWlb6pKn9ODeqB1ckPPU59qCeVPbBA00JVrng==','Q5TWHYQS746GOZILV2I5NOVV3AF2SAPF','5a838720-a3cd-4ac4-9a62-9dfadc93f4ac','9876543003',0,0,NULL,1,0),('1e815ec5-0699-498b-a887-6f85afec8dad','System Administrator','Admin Office, Agricultural Hub','Shivajinagar','Haveli','Pune','Maharashtra','411005',NULL,1,1,'2026-09-04 15:16:21.416221','admin@agrirent.com','ADMIN@AGRIRENT.COM','admin@agrirent.com','ADMIN@AGRIRENT.COM',1,'AQAAAAIAAYagAAAAEF3WH/MCuugsCvX4PUQTnql7RApGNvbct1tdwyo1/yXnYxVoec8RKLWVTMMyN8FY+g==','CTSTWVDX7CJJTUFNLWKWRAYPD5OHRAXO','80a863ed-553e-4e81-9e10-f8ac43f74c7e','9999999999',0,0,NULL,1,0),('386db53d-bb8f-4df0-a817-73dfc3eebe32','Rajesh Patil','Khed, Haveli, Pune','Khed','Haveli','Pune','Maharashtra','411001',NULL,1,1,'2026-09-04 15:16:21.783729','farmer1@example.com','FARMER1@EXAMPLE.COM','farmer1@example.com','FARMER1@EXAMPLE.COM',1,'AQAAAAIAAYagAAAAEMgJz4pD1O7rLBw1utb0f3zl4t+KaaMOpWkNTj0zM36r16pjaBAFVT1fgEvXWFhq2A==','SVAW6727R2TN6SPFFEO7PWQJB2MVQF5U','cf1cd3b9-54cc-483a-8c32-711099f19866','9876543001',0,0,NULL,1,0),('3dfefc35-6c86-4e79-a3e1-5ccbd1710684','Prakash Kulkarni','Baramati, Baramati, Pune','Baramati','Baramati','Pune','Maharashtra','413102',NULL,1,1,'2026-09-04 15:16:22.229364','owner1@example.com','OWNER1@EXAMPLE.COM','owner1@example.com','OWNER1@EXAMPLE.COM',1,'AQAAAAIAAYagAAAAEJB6FTe1msfZXhiWI4yyVhHFkUIrR2heWcFdty9ayq7pn0mcMN9YV0h0jAQ7r0XBnA==','I7HLTVLTFPCAXXBD6736SSYP7UCQJEMR','b96dadec-db68-4638-b598-fa74eb9abc3e','9876543011',0,0,NULL,1,0),('8a423a04-8b6d-4ca2-bfc0-7a7cbf6e3f5c','Manoj Pawar','Indapur, Indapur, Pune','Indapur','Indapur','Pune','Maharashtra','413106',NULL,1,1,'2026-09-04 15:16:22.461521','owner3@example.com','OWNER3@EXAMPLE.COM','owner3@example.com','OWNER3@EXAMPLE.COM',1,'AQAAAAIAAYagAAAAEBVjqp3QVwO/fT++FeH84wkf63QUQn7GiJiIUlfZUEu2Jif2SJvB54dDFDm+vVC7+g==','NY65NVJKO7XSPROJ5OK2J4BJKCGR5RHV','5dd6bf95-542e-407b-9df2-85b912b0d09b','9876543013',0,0,NULL,1,0),('94380395-f78f-40b8-add2-385717a09452','Sunil Jadhav','Niphad, Niphad, Nashik','Niphad','Niphad','Nashik','Maharashtra','422303',NULL,1,1,'2026-09-04 15:16:21.870886','farmer2@example.com','FARMER2@EXAMPLE.COM','farmer2@example.com','FARMER2@EXAMPLE.COM',1,'AQAAAAIAAYagAAAAEGz2Kt0Nu25Vy+l9B578cPqprhlLmeyhpGZ2N0jJu2/4HJtXFQ9DBnIHRKzJq3hbgg==','KZIMVT2AAN3E5RLVT46R6DPDNEHP6YZM','4e19cdf5-2b53-4f40-823a-43586b4d3d02','9876543002',0,0,NULL,1,0),('c025143c-8730-4f5e-ac59-4cf23687f664','Sanjay Wagh','Sinnar, Sinnar, Nashik','Sinnar','Sinnar','Nashik','Maharashtra','422103',NULL,1,1,'2026-09-04 15:16:22.348886','owner2@example.com','OWNER2@EXAMPLE.COM','owner2@example.com','OWNER2@EXAMPLE.COM',1,'AQAAAAIAAYagAAAAEDCrpY13CXriwzH5c8oJztPIVEFmiYpSOxtmCLKN5OFKptcAYAZnqcnLGxssoj0eKQ==','6ZA3B4DIZUBPBGVDXFE6HLWLGHKAYUUA','1f1964ec-630b-4c15-99b1-24ced027063b','9876543012',0,0,NULL,1,0),('dbea70a3-0c19-41dd-8278-f9bff59eac4d','Vijay Shinde','Karveer, Karveer, Kolhapur','Karveer','Karveer','Kolhapur','Maharashtra','416001',NULL,1,1,'2026-09-04 15:16:22.046831','farmer4@example.com','FARMER4@EXAMPLE.COM','farmer4@example.com','FARMER4@EXAMPLE.COM',1,'AQAAAAIAAYagAAAAEAyMCR50e2jMklVCxnvSZjFfM/kVeTXjYnFERWzIwbLlZeFcN2r39/z1MDO+wubgow==','IPXQFGEO4V6IYDKHA2D246CQCOOSPL5U','4b445c99-280a-4ec7-b037-134515472946','9876543004',0,0,NULL,1,0),('e8eb8ccb-5977-4e97-9aa7-b50239aba335','Pune District CHC','Shivajinagar, Haveli, Pune','Shivajinagar','Haveli','Pune','Maharashtra','411005',NULL,1,1,'2026-09-04 15:16:22.542336','org1@example.com','ORG1@EXAMPLE.COM','org1@example.com','ORG1@EXAMPLE.COM',1,'AQAAAAIAAYagAAAAEPln/p1QetPibsbANl/0sCHUA7qiqe9GbQBqB2JqSp+iDh7efvc+iBe7w/4uVayQsQ==','K3N3YTM7EQ6MHY3T5ATIBTDP6CMS2IZC','8c0e0aca-ac60-4216-9217-83ceb8c32e6c','9876543021',0,0,NULL,1,0),('eb62fb87-b9dc-47f8-88f2-d1bd948b232f','Nashik Krishi Kendra','Nashik Road, Nashik, Nashik','Nashik Road','Nashik','Nashik','Maharashtra','422101',NULL,1,1,'2026-09-04 15:16:22.620764','org2@example.com','ORG2@EXAMPLE.COM','org2@example.com','ORG2@EXAMPLE.COM',1,'AQAAAAIAAYagAAAAEMHIrM0qh8htCsMZutKQfKQQPIahqK4s1w+VSwUgK93LT8PTjGzDAlwT1QA1ibMzEg==','FPMM6V6CK32ABYBZJYL6NPDFTYBJ3COT','bce51b1d-6012-4afe-bb1e-138bfeb44cc2','9876543022',0,0,NULL,1,0);
/*!40000 ALTER TABLE `aspnetusers` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `aspnetusertokens`
--

DROP TABLE IF EXISTS `aspnetusertokens`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `aspnetusertokens` (
  `UserId` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `LoginProvider` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Name` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Value` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci,
  PRIMARY KEY (`UserId`,`LoginProvider`,`Name`),
  CONSTRAINT `FK_AspNetUserTokens_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `aspnetusertokens`
--

LOCK TABLES `aspnetusertokens` WRITE;
/*!40000 ALTER TABLE `aspnetusertokens` DISABLE KEYS */;
/*!40000 ALTER TABLE `aspnetusertokens` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `bookings`
--

DROP TABLE IF EXISTS `bookings`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `bookings` (
  `BookingId` int NOT NULL AUTO_INCREMENT,
  `BookingCode` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `EquipmentId` int NOT NULL,
  `FarmerId` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `OwnerId` int NOT NULL,
  `StartDate` datetime(6) NOT NULL,
  `EndDate` datetime(6) NOT NULL,
  `NumberOfDays` int NOT NULL,
  `DailyRate` decimal(18,2) NOT NULL,
  `SecurityDeposit` decimal(18,2) NOT NULL,
  `SubTotal` decimal(18,2) NOT NULL,
  `TotalAmount` decimal(18,2) NOT NULL,
  `AdditionalCharges` decimal(18,2) NOT NULL,
  `Status` int NOT NULL,
  `RejectionReason` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci,
  `CancellationReason` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci,
  `DamageNotes` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci,
  `EquipmentConditionOnReturn` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci,
  `PickupDate` datetime(6) DEFAULT NULL,
  `ReturnDate` datetime(6) DEFAULT NULL,
  `QRCodePath` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci,
  `CreatedAt` datetime(6) NOT NULL,
  `UpdatedAt` datetime(6) NOT NULL,
  PRIMARY KEY (`BookingId`),
  UNIQUE KEY `IX_Bookings_BookingCode` (`BookingCode`),
  KEY `IX_Bookings_EquipmentId` (`EquipmentId`),
  KEY `IX_Bookings_FarmerId` (`FarmerId`),
  KEY `IX_Bookings_OwnerId` (`OwnerId`),
  CONSTRAINT `FK_Bookings_AspNetUsers_FarmerId` FOREIGN KEY (`FarmerId`) REFERENCES `aspnetusers` (`Id`) ON DELETE RESTRICT,
  CONSTRAINT `FK_Bookings_Equipment_EquipmentId` FOREIGN KEY (`EquipmentId`) REFERENCES `equipment` (`EquipmentId`) ON DELETE RESTRICT,
  CONSTRAINT `FK_Bookings_EquipmentOwners_OwnerId` FOREIGN KEY (`OwnerId`) REFERENCES `equipmentowners` (`OwnerId`) ON DELETE RESTRICT
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `bookings`
--

LOCK TABLES `bookings` WRITE;
/*!40000 ALTER TABLE `bookings` DISABLE KEYS */;
INSERT INTO `bookings` VALUES (1,'AGR-2026-000001',1,'386db53d-bb8f-4df0-a817-73dfc3eebe32',1,'2026-08-25 15:16:22.893197','2026-08-28 15:16:22.893213',4,1800.00,7000.00,7200.00,14200.00,0.00,7,NULL,NULL,NULL,'Excellent condition, cleaned and refueled.','2026-08-25 15:16:22.893331','2026-08-28 15:16:22.893346',NULL,'2026-08-23 15:16:22.893368','2026-08-28 15:16:22.893379'),(2,'AGR-2026-000002',2,'94380395-f78f-40b8-add2-385717a09452',1,'2026-08-30 15:16:22.981635','2026-09-01 15:16:22.981636',3,2000.00,8000.00,6000.00,14000.00,0.00,7,NULL,NULL,NULL,'Good working condition.','2026-08-30 15:16:22.981638','2026-09-01 15:16:22.981638',NULL,'2026-08-28 15:16:22.981638','2026-09-01 15:16:22.981638'),(3,'AGR-2026-000003',3,'12996631-88dc-4991-803f-becd08f4876d',1,'2026-09-05 15:16:23.028399','2026-09-07 15:16:23.028399',3,2500.00,10000.00,7500.00,17500.00,0.00,3,NULL,NULL,NULL,NULL,NULL,NULL,NULL,'2026-09-03 15:16:23.028401','2026-09-04 15:16:23.028401'),(4,'AGR-2026-000004',1,'386db53d-bb8f-4df0-a817-73dfc3eebe32',1,'2026-10-26 00:00:00.000000','2026-10-30 00:00:00.000000',5,1800.00,7000.00,9000.00,16000.00,0.00,3,NULL,NULL,NULL,NULL,NULL,NULL,'/uploads/qrcodes/QR_AGR-2026-000004_972786c014c34829be5445ef66285437.png','2026-10-25 13:38:01.452244','2026-10-28 04:18:09.655074'),(5,'AGR-2026-000005',13,'386db53d-bb8f-4df0-a817-73dfc3eebe32',4,'2026-10-29 00:00:00.000000','2026-10-30 00:00:00.000000',2,1000.00,3500.00,2000.00,5500.00,0.00,2,NULL,NULL,NULL,NULL,NULL,NULL,NULL,'2026-10-28 04:21:06.859835','2026-10-28 04:21:06.859865'),(6,'AGR-2026-000006',22,'386db53d-bb8f-4df0-a817-73dfc3eebe32',1,'2026-10-29 00:00:00.000000','2026-10-30 00:00:00.000000',2,1500.00,5000.00,3000.00,8000.00,0.00,0,NULL,NULL,NULL,NULL,NULL,NULL,NULL,'2026-10-28 04:22:13.628510','2026-10-28 04:22:13.628510');
/*!40000 ALTER TABLE `bookings` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `equipment`
--

DROP TABLE IF EXISTS `equipment`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `equipment` (
  `EquipmentId` int NOT NULL AUTO_INCREMENT,
  `OwnerId` int NOT NULL,
  `CategoryId` int NOT NULL,
  `EquipmentName` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Brand` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Model` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `ManufacturingYear` int NOT NULL,
  `Description` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `DailyRate` decimal(18,2) NOT NULL,
  `WeeklyRate` decimal(18,2) NOT NULL,
  `SecurityDeposit` decimal(18,2) NOT NULL,
  `Location` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Village` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Taluka` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `District` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `State` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Pincode` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Latitude` double DEFAULT NULL,
  `Longitude` double DEFAULT NULL,
  `AvailabilityStatus` int NOT NULL,
  `VerificationStatus` int NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `UpdatedAt` datetime(6) NOT NULL,
  PRIMARY KEY (`EquipmentId`),
  KEY `IX_Equipment_CategoryId` (`CategoryId`),
  KEY `IX_Equipment_OwnerId` (`OwnerId`),
  CONSTRAINT `FK_Equipment_EquipmentCategories_CategoryId` FOREIGN KEY (`CategoryId`) REFERENCES `equipmentcategories` (`CategoryId`) ON DELETE RESTRICT,
  CONSTRAINT `FK_Equipment_EquipmentOwners_OwnerId` FOREIGN KEY (`OwnerId`) REFERENCES `equipmentowners` (`OwnerId`) ON DELETE RESTRICT
) ENGINE=InnoDB AUTO_INCREMENT=24 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `equipment`
--

LOCK TABLES `equipment` WRITE;
/*!40000 ALTER TABLE `equipment` DISABLE KEYS */;
INSERT INTO `equipment` VALUES (1,1,1,'Mahindra 575 DI','Mahindra','575 DI',2022,'Mahindra 575 DI Mahindra 575 DI - well maintained, powerful, fuel-efficient and certified for heavy agricultural operations.',1800.00,10000.00,7000.00,'Baramati','Baramati','Baramati','Pune','Maharashtra','413102',NULL,NULL,0,1,'2026-09-04 15:16:22.756685','2026-09-04 15:16:22.756698'),(2,1,1,'Swaraj 744 FE','Swaraj','744 FE',2021,'Swaraj 744 FE Swaraj 744 FE - well maintained, powerful, fuel-efficient and certified for heavy agricultural operations.',2000.00,12000.00,8000.00,'Sinnar','Sinnar','Sinnar','Nashik','Maharashtra','422103',NULL,NULL,0,1,'2026-09-04 15:16:22.756718','2026-09-04 15:16:22.756718'),(3,1,1,'John Deere 5310','John Deere','5310',2023,'John Deere 5310 John Deere 5310 - well maintained, powerful, fuel-efficient and certified for heavy agricultural operations.',2500.00,15000.00,10000.00,'Indapur','Indapur','Indapur','Pune','Maharashtra','413106',NULL,NULL,0,1,'2026-09-04 15:16:22.756719','2026-09-04 15:16:22.756719'),(4,4,1,'TAFE 45 DI','TAFE','45 DI',2020,'TAFE 45 DI TAFE 45 DI - well maintained, powerful, fuel-efficient and certified for heavy agricultural operations.',1500.00,8500.00,5000.00,'Haveli','Shivajinagar','Haveli','Pune','Maharashtra','411005',NULL,NULL,0,1,'2026-09-04 15:16:22.756720','2026-09-04 15:16:22.756720'),(5,5,1,'Sonalika DI 60','Sonalika','DI 60',2022,'Sonalika DI 60 Sonalika DI 60 - well maintained, powerful, fuel-efficient and certified for heavy agricultural operations.',2200.00,13000.00,9000.00,'Nashik Road','Nashik Road','Nashik','Nashik','Maharashtra','422101',NULL,NULL,0,1,'2026-09-04 15:16:22.756721','2026-09-04 15:16:22.756721'),(6,1,2,'Preet 987','Preet','987',2021,'Preet 987 Preet 987 - well maintained, powerful, fuel-efficient and certified for heavy agricultural operations.',4000.00,24000.00,15000.00,'Baramati','Baramati','Baramati','Pune','Maharashtra','413102',NULL,NULL,0,1,'2026-09-04 15:16:22.756721','2026-09-04 15:16:22.756721'),(7,1,2,'Kartar 4000','Kartar','4000',2022,'Kartar 4000 Kartar 4000 - well maintained, powerful, fuel-efficient and certified for heavy agricultural operations.',4500.00,27000.00,18000.00,'Sinnar','Sinnar','Sinnar','Nashik','Maharashtra','422103',NULL,NULL,0,1,'2026-09-04 15:16:22.756722','2026-09-04 15:16:22.756722'),(8,4,2,'Dasmesh 9100','Dasmesh','9100',2023,'Dasmesh 9100 Dasmesh 9100 - well maintained, powerful, fuel-efficient and certified for heavy agricultural operations.',5000.00,30000.00,20000.00,'Haveli','Shivajinagar','Haveli','Pune','Maharashtra','411005',NULL,NULL,0,1,'2026-09-04 15:16:22.756722','2026-09-04 15:16:22.756722'),(9,1,3,'Shaktiman Regular','Shaktiman','Regular 5ft',2022,'Shaktiman Regular 5ft Shaktiman Regular - well maintained, powerful, fuel-efficient and certified for heavy agricultural operations.',1000.00,6000.00,4000.00,'Indapur','Indapur','Indapur','Pune','Maharashtra','413106',NULL,NULL,0,1,'2026-09-04 15:16:22.756723','2026-09-04 15:16:22.756723'),(10,1,3,'Fieldking FKRTM','Fieldking','FKRTM 150',2021,'Fieldking FKRTM 150 Fieldking FKRTM - well maintained, powerful, fuel-efficient and certified for heavy agricultural operations.',1200.00,7000.00,4500.00,'Baramati','Baramati','Baramati','Pune','Maharashtra','413102',NULL,NULL,0,1,'2026-09-04 15:16:22.756727','2026-09-04 15:16:22.756727'),(11,5,3,'Maschio Gaspardo','Maschio','C 205',2023,'Maschio C 205 Maschio Gaspardo - well maintained, powerful, fuel-efficient and certified for heavy agricultural operations.',1500.00,9000.00,5000.00,'Nashik Road','Nashik Road','Nashik','Nashik','Maharashtra','422101',NULL,NULL,0,1,'2026-09-04 15:16:22.756728','2026-09-04 15:16:22.756728'),(12,1,4,'Mahindra Seed Drill','Mahindra','SD 9',2022,'Mahindra SD 9 Mahindra Seed Drill - well maintained, powerful, fuel-efficient and certified for heavy agricultural operations.',800.00,5000.00,3000.00,'Sinnar','Sinnar','Sinnar','Nashik','Maharashtra','422103',NULL,NULL,0,1,'2026-09-04 15:16:22.756728','2026-09-04 15:16:22.756728'),(13,4,4,'Landforce Multi Drill','Landforce','Multi 11',2021,'Landforce Multi 11 Landforce Multi Drill - well maintained, powerful, fuel-efficient and certified for heavy agricultural operations.',1000.00,6000.00,3500.00,'Haveli','Shivajinagar','Haveli','Pune','Maharashtra','411005',NULL,NULL,0,1,'2026-09-04 15:16:22.756729','2026-09-04 15:16:22.756729'),(14,1,4,'Khhedut SD-9','Khhedut','SD-9',2023,'Khhedut SD-9 Khhedut SD-9 - well maintained, powerful, fuel-efficient and certified for heavy agricultural operations.',1200.00,7000.00,4000.00,'Indapur','Indapur','Indapur','Pune','Maharashtra','413106',NULL,NULL,0,1,'2026-09-04 15:16:22.756729','2026-09-04 15:16:22.756729'),(15,1,5,'Aspee HTP Power','Aspee','HTP 768',2022,'Aspee HTP 768 Aspee HTP Power - well maintained, powerful, fuel-efficient and certified for heavy agricultural operations.',500.00,3000.00,2000.00,'Baramati','Baramati','Baramati','Pune','Maharashtra','413102',NULL,NULL,0,1,'2026-09-04 15:16:22.756730','2026-09-04 15:16:22.756730'),(16,5,5,'Taishan Battery Sprayer','Taishan','TS-16L',2023,'Taishan TS-16L Taishan Battery Sprayer - well maintained, powerful, fuel-efficient and certified for heavy agricultural operations.',400.00,2500.00,1500.00,'Nashik Road','Nashik Road','Nashik','Nashik','Maharashtra','422101',NULL,NULL,0,1,'2026-09-04 15:16:22.756731','2026-09-04 15:16:22.756731'),(17,1,5,'Neptune Power Sprayer','Neptune','NF-999',2021,'Neptune NF-999 Neptune Power Sprayer - well maintained, powerful, fuel-efficient and certified for heavy agricultural operations.',600.00,3500.00,2500.00,'Sinnar','Sinnar','Sinnar','Nashik','Maharashtra','422103',NULL,NULL,0,1,'2026-09-04 15:16:22.756731','2026-09-04 15:16:22.756731'),(18,1,6,'Fieldking Cultivator','Fieldking','FK 9T',2022,'Fieldking FK 9T Fieldking Cultivator - well maintained, powerful, fuel-efficient and certified for heavy agricultural operations.',900.00,5500.00,3500.00,'Indapur','Indapur','Indapur','Pune','Maharashtra','413106',NULL,NULL,0,1,'2026-09-04 15:16:22.756732','2026-09-04 15:16:22.756732'),(19,4,6,'Lemken Cultivator','Lemken','Thorit 8',2023,'Lemken Thorit 8 Lemken Cultivator - well maintained, powerful, fuel-efficient and certified for heavy agricultural operations.',1200.00,7500.00,4000.00,'Haveli','Shivajinagar','Haveli','Pune','Maharashtra','411005',NULL,NULL,0,1,'2026-09-04 15:16:22.756732','2026-09-04 15:16:22.756732'),(20,1,7,'Kirloskar 5HP Pump','Kirloskar','KDS-522',2022,'Kirloskar KDS-522 Kirloskar 5HP Pump - well maintained, powerful, fuel-efficient and certified for heavy agricultural operations.',600.00,3500.00,2500.00,'Baramati','Baramati','Baramati','Pune','Maharashtra','413102',NULL,NULL,0,1,'2026-09-04 15:16:22.756733','2026-09-04 15:16:22.756733'),(21,5,7,'Crompton 3HP Pump','Crompton','STCW',2021,'Crompton STCW Crompton 3HP Pump - well maintained, powerful, fuel-efficient and certified for heavy agricultural operations.',500.00,3000.00,2000.00,'Nashik Road','Nashik Road','Nashik','Nashik','Maharashtra','422101',NULL,NULL,0,1,'2026-09-04 15:16:22.756733','2026-09-04 15:16:22.756733'),(22,1,8,'Rajkumar Thresher','Rajkumar','RK-1200',2022,'Rajkumar RK-1200 Rajkumar Thresher - well maintained, powerful, fuel-efficient and certified for heavy agricultural operations.',1500.00,9000.00,5000.00,'Sinnar','Sinnar','Sinnar','Nashik','Maharashtra','422103',NULL,NULL,0,1,'2026-09-04 15:16:22.756733','2026-09-04 15:16:22.756733'),(23,4,8,'Amar Multi Crop','Amar','MC-800',2023,'Amar MC-800 Amar Multi Crop - well maintained, powerful, fuel-efficient and certified for heavy agricultural operations.',1800.00,11000.00,6000.00,'Haveli','Shivajinagar','Haveli','Pune','Maharashtra','411005',NULL,NULL,0,1,'2026-09-04 15:16:22.756734','2026-09-04 15:16:22.756734');
/*!40000 ALTER TABLE `equipment` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `equipmentcategories`
--

DROP TABLE IF EXISTS `equipmentcategories`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `equipmentcategories` (
  `CategoryId` int NOT NULL AUTO_INCREMENT,
  `CategoryName` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Description` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `IconClass` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `IsActive` tinyint(1) NOT NULL,
  PRIMARY KEY (`CategoryId`),
  UNIQUE KEY `IX_EquipmentCategories_CategoryName` (`CategoryName`)
) ENGINE=InnoDB AUTO_INCREMENT=9 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `equipmentcategories`
--

LOCK TABLES `equipmentcategories` WRITE;
/*!40000 ALTER TABLE `equipmentcategories` DISABLE KEYS */;
INSERT INTO `equipmentcategories` VALUES (1,'Tractor','Agricultural tractors for plowing, tilling, and hauling','bi-truck',1),(2,'Harvester','Combine harvesters and crop cutting machines','bi-scissors',1),(3,'Rotavator','Rotary tillers for soil preparation','bi-gear',1),(4,'Seed Drill','Precision seed sowing and planting equipment','bi-flower1',1),(5,'Sprayer','Pesticide and fertilizer spraying equipment','bi-droplet',1),(6,'Cultivator','Soil cultivation and weed control equipment','bi-tools',1),(7,'Water Pump','Irrigation water pumps and motor sets','bi-water',1),(8,'Thresher','Grain threshing and separating machines','bi-fan',1);
/*!40000 ALTER TABLE `equipmentcategories` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `equipmentimages`
--

DROP TABLE IF EXISTS `equipmentimages`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `equipmentimages` (
  `ImageId` int NOT NULL AUTO_INCREMENT,
  `EquipmentId` int NOT NULL,
  `ImagePath` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `IsPrimary` tinyint(1) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  PRIMARY KEY (`ImageId`),
  KEY `IX_EquipmentImages_EquipmentId` (`EquipmentId`),
  CONSTRAINT `FK_EquipmentImages_Equipment_EquipmentId` FOREIGN KEY (`EquipmentId`) REFERENCES `equipment` (`EquipmentId`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=24 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `equipmentimages`
--

LOCK TABLES `equipmentimages` WRITE;
/*!40000 ALTER TABLE `equipmentimages` DISABLE KEYS */;
/*!40000 ALTER TABLE `equipmentimages` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `equipmentowners`
--

DROP TABLE IF EXISTS `equipmentowners`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `equipmentowners` (
  `OwnerId` int NOT NULL AUTO_INCREMENT,
  `UserId` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `OwnerType` int NOT NULL,
  `OrganizationName` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci,
  `GovRegistrationNumber` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci,
  `Description` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `VerificationStatus` int NOT NULL,
  `AutoApproveBookings` tinyint(1) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  PRIMARY KEY (`OwnerId`),
  UNIQUE KEY `IX_EquipmentOwners_UserId` (`UserId`),
  CONSTRAINT `FK_EquipmentOwners_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE RESTRICT
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `equipmentowners`
--

LOCK TABLES `equipmentowners` WRITE;
/*!40000 ALTER TABLE `equipmentowners` DISABLE KEYS */;
INSERT INTO `equipmentowners` VALUES (1,'3dfefc35-6c86-4e79-a3e1-5ccbd1710684',0,NULL,NULL,'Prakash Kulkarni\'s Farm Equipment Rental',1,0,'2026-09-04 15:16:22.324856'),(2,'c025143c-8730-4f5e-ac59-4cf23687f664',0,NULL,NULL,'Sanjay Wagh\'s Farm Equipment Rental',1,0,'2026-09-04 15:16:22.460042'),(3,'8a423a04-8b6d-4ca2-bfc0-7a7cbf6e3f5c',0,NULL,NULL,'Manoj Pawar\'s Farm Equipment Rental',1,0,'2026-09-04 15:16:22.541110'),(4,'e8eb8ccb-5977-4e97-9aa7-b50239aba335',1,'Pune District CHC','CHC-MH-PUNE-001','Pune District CHC - Government Community Hiring Centre',1,1,'2026-09-04 15:16:22.619370'),(5,'eb62fb87-b9dc-47f8-88f2-d1bd948b232f',1,'Nashik Krishi Kendra','CHC-MH-NSK-001','Nashik Krishi Kendra - Government Community Hiring Centre',1,1,'2026-09-04 15:16:22.703920');
/*!40000 ALTER TABLE `equipmentowners` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `notifications`
--

DROP TABLE IF EXISTS `notifications`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `notifications` (
  `NotificationId` int NOT NULL AUTO_INCREMENT,
  `UserId` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Title` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Message` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Type` int NOT NULL,
  `ReferenceUrl` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci,
  `IsRead` tinyint(1) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  PRIMARY KEY (`NotificationId`),
  KEY `IX_Notifications_UserId` (`UserId`),
  CONSTRAINT `FK_Notifications_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=10 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `notifications`
--

LOCK TABLES `notifications` WRITE;
/*!40000 ALTER TABLE `notifications` DISABLE KEYS */;
INSERT INTO `notifications` VALUES (1,'3dfefc35-6c86-4e79-a3e1-5ccbd1710684','New Booking Request Received','You received a new booking request #AGR-2026-000004 for \'Mahindra 575 DI\' from 26 Oct to 30 Oct.',3,'/Owner/BookingRequests',0,'2026-10-25 13:38:01.867522'),(2,'386db53d-bb8f-4df0-a817-73dfc3eebe32','Booking Request Submitted','Your booking request #AGR-2026-000004 for \'Mahindra 575 DI\' has been submitted. The owner will review it shortly.',3,'/Booking/Details/4',1,'2026-10-25 13:38:01.907083'),(3,'386db53d-bb8f-4df0-a817-73dfc3eebe32','Booking Approved!','Your booking request for \'Mahindra 575 DI\' (#AGR-2026-000004) was approved. Please proceed to payment to confirm.',4,'/Payment/Checkout/4',0,'2026-10-25 13:41:00.802399'),(4,'386db53d-bb8f-4df0-a817-73dfc3eebe32','Payment Successful & Booking Confirmed!','Your payment of ₹16,000.00 for \'Mahindra 575 DI\' (#AGR-2026-000004) was successful. Your pickup QR pass is now ready.',6,'/Payment/Receipt/4',0,'2026-10-28 04:18:10.400471'),(5,'3dfefc35-6c86-4e79-a3e1-5ccbd1710684','Payment Received for Booking','Payment of ₹16,000.00 was received for \'Mahindra 575 DI\' (#AGR-2026-000004). The booking is now confirmed for pickup on 26 Oct.',6,'/Owner/BookingRequests',0,'2026-10-28 04:18:10.405494'),(6,'e8eb8ccb-5977-4e97-9aa7-b50239aba335','Booking Auto-Approved','Booking #AGR-2026-000005 for \'Landforce Multi Drill\' was auto-approved. Awaiting farmer payment.',3,'/Owner/BookingRequests',0,'2026-10-28 04:21:06.905761'),(7,'386db53d-bb8f-4df0-a817-73dfc3eebe32','Booking Ready for Payment!','Your booking #AGR-2026-000005 for \'Landforce Multi Drill\' has been auto-approved! Please complete payment to confirm.',4,'/Payment/Checkout/5',0,'2026-10-28 04:21:06.906065'),(8,'c025143c-8730-4f5e-ac59-4cf23687f664','New Booking Request Received','You received a new booking request #AGR-2026-000006 for \'Rajkumar Thresher\' from 29 Oct to 30 Oct.',3,'/Owner/BookingRequests',0,'2026-10-28 04:22:13.647029'),(9,'386db53d-bb8f-4df0-a817-73dfc3eebe32','Booking Request Submitted','Your booking request #AGR-2026-000006 for \'Rajkumar Thresher\' has been submitted. The owner will review it shortly.',3,'/Booking/Details/6',0,'2026-10-28 04:22:13.647235');
/*!40000 ALTER TABLE `notifications` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `payments`
--

DROP TABLE IF EXISTS `payments`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `payments` (
  `PaymentId` int NOT NULL AUTO_INCREMENT,
  `BookingId` int NOT NULL,
  `UserId` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Amount` decimal(18,2) NOT NULL,
  `PaymentMethod` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `TransactionId` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `PaymentStatus` int NOT NULL,
  `PaymentDate` datetime(6) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  PRIMARY KEY (`PaymentId`),
  UNIQUE KEY `IX_Payments_BookingId` (`BookingId`),
  KEY `IX_Payments_UserId` (`UserId`),
  CONSTRAINT `FK_Payments_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE RESTRICT,
  CONSTRAINT `FK_Payments_Bookings_BookingId` FOREIGN KEY (`BookingId`) REFERENCES `bookings` (`BookingId`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `payments`
--

LOCK TABLES `payments` WRITE;
/*!40000 ALTER TABLE `payments` DISABLE KEYS */;
INSERT INTO `payments` VALUES (1,1,'386db53d-bb8f-4df0-a817-73dfc3eebe32',14200.00,'UPI','TXN-20260815-UPI001',1,'2026-08-24 15:16:22.952507','2026-08-24 15:16:22.952521'),(2,2,'94380395-f78f-40b8-add2-385717a09452',14000.00,'DebitCard','TXN-20260818-DC002',1,'2026-08-29 15:16:23.028220','2026-08-29 15:16:23.028221'),(3,3,'12996631-88dc-4991-803f-becd08f4876d',17500.00,'UPI','TXN-20260822-UPI003',1,'2026-09-04 15:16:23.036578','2026-09-04 15:16:23.036578'),(4,4,'386db53d-bb8f-4df0-a817-73dfc3eebe32',16000.00,'UPI','TXN-20261028041809-630160',1,'2026-10-28 04:18:09.622510','2026-10-28 04:18:09.622543');
/*!40000 ALTER TABLE `payments` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `reviews`
--

DROP TABLE IF EXISTS `reviews`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `reviews` (
  `ReviewId` int NOT NULL AUTO_INCREMENT,
  `BookingId` int NOT NULL,
  `UserId` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `EquipmentId` int NOT NULL,
  `Rating` int NOT NULL,
  `ReviewText` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `IsApproved` tinyint(1) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  PRIMARY KEY (`ReviewId`),
  UNIQUE KEY `IX_Reviews_BookingId` (`BookingId`),
  KEY `IX_Reviews_EquipmentId` (`EquipmentId`),
  KEY `IX_Reviews_UserId` (`UserId`),
  CONSTRAINT `FK_Reviews_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE RESTRICT,
  CONSTRAINT `FK_Reviews_Bookings_BookingId` FOREIGN KEY (`BookingId`) REFERENCES `bookings` (`BookingId`) ON DELETE CASCADE,
  CONSTRAINT `FK_Reviews_Equipment_EquipmentId` FOREIGN KEY (`EquipmentId`) REFERENCES `equipment` (`EquipmentId`) ON DELETE RESTRICT
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `reviews`
--

LOCK TABLES `reviews` WRITE;
/*!40000 ALTER TABLE `reviews` DISABLE KEYS */;
INSERT INTO `reviews` VALUES (1,1,'386db53d-bb8f-4df0-a817-73dfc3eebe32',1,5,'Mahindra 575 DI worked exceptionally well during our harvest. Fuel efficiency was great and the owner was very cooperative.',1,'2026-08-29 15:16:22.969406'),(2,2,'94380395-f78f-40b8-add2-385717a09452',2,5,'Smooth booking and handover process. The machine cut our field preparation time in half.',1,'2026-09-02 15:16:23.028331');
/*!40000 ALTER TABLE `reviews` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-10-28 11:20:26
