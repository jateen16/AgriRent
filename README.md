# AgriRent 🚜🌾
### Agricultural Equipment Rental & Custom Hiring Center (CHC) Management Platform

[![.NET](https://img.shields.io/badge/.NET-9.0-blue.svg)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-13.0-green.svg)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![Database](https://img.shields.io/badge/MySQL-8.0-orange.svg)](https://www.mysql.com/)
[![ORM](https://img.shields.io/badge/EF%20Core-9.0-purple.svg)](https://learn.microsoft.com/en-us/ef/core/)
[![Reporting](https://img.shields.io/badge/QuestPDF-2026.8-red.svg)](https://www.questpdf.com/)
[![License](https://img.shields.io/badge/License-MIT-lightgrey.svg)](LICENSE)

---

## 📌 Project Overview
**AgriRent** is an enterprise-grade ASP.NET Core web application engineered to democratize access to modern farming machinery (tractors, harvesters, rotavators, tillers) for smallholder farmers. 

The platform connects **Farmers**, **Private Equipment Owners**, and **Government Custom Hiring Centers (CHCs)**, delivering verified machinery discovery, conflict-free booking, automated transit billing, digital QR pickup verification, and comprehensive administrative reporting.

---

## ✨ Key Features

### 1. Multi-Role Portals & RBAC
* **Farmer Portal:** Machinery search & filtering, real-time availability check, transit distance cost estimation, secure simulated checkout, pickup QR passes, and verified review submission.
* **Owner / CHC Portal:** Fleet inventory management, booking approval/rejection workflows, equipment handover verification via QR scanner, condition check upon return, and revenue dashboards.
* **Admin Portal:** Platform oversight, user management, equipment listing approvals, dispute resolution, and exportable financial audit reports.

### 2. Intelligent Conflict-Free Booking Engine
* Prevents double-booking using non-overlapping date interval mathematical validation.
* Real-time AJAX availability verification directly on the booking date picker.

### 3. Automated Lifecycle & Background Monitoring
* Equipped with an ASP.NET Core background worker (`BookingStatusBackgroundService`) running every 60 seconds.
* Automatically transitions bookings:
  * **`Confirmed` ➔ `InUse`** when today enters the rental window (`StartDate <= today <= EndDate`).
  * **`InUse` ➔ `Completed`** when the rental duration concludes (`today > EndDate`), instantly restoring machinery status to `Available`.

### 4. Distance-Based Transit Cost Billing
* Calculates dynamic transit charges based on farm distance ($\text{₹20/km}$).
* Formula: $\text{Total} = \text{Rental Subtotal} + \text{Distance Transit Fee} + \text{Refundable Security Deposit}$.
* Itemized across order summaries, receipts, and invoices.

### 5. Digital QR Handover Verification
* Automatically generates a cryptographically verifiable QR pass upon payment.
* Owners scan/verify the pass at physical pickup to validate booking authenticity and safely dispatch the machinery.

### 6. Document Generation & Analytics
* **QuestPDF Engine:** Generates official GST/tax invoices with itemized breakdowns and printable Landscape A4 admin booking audit reports.
* **ClosedXML & CsvHelper:** One-click data exports of bookings, fleet utilization, and financial revenue in `.xlsx` and `.csv` formats.

---

## 🛠️ Technology Stack

| Layer | Technologies |
|---|---|
| **Framework** | ASP.NET Core 9.0 (MVC Pattern) |
| **Language** | C# 13.0 |
| **ORM** | Entity Framework Core 9.0 (Pomelo MySQL Provider) |
| **Database** | MySQL 8.0 InnoDB (ACID compliant) |
| **PDF Generation** | QuestPDF |
| **Excel & CSV** | ClosedXML, CsvHelper |
| **QR Code Engine** | QRCoder |
| **Frontend** | HTML5, CSS3, JavaScript (Fetch API), Bootstrap 5, Bootstrap Icons |

---

## 🚀 Getting Started

### Prerequisites
* [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
* [MySQL Server 8.0+](https://dev.mysql.com/downloads/mysql/)

### 1. Clone the Repository
```bash
git clone https://github.com/your-username/AgriRent.git
cd AgriRent
```

### 2. Configure Database Connection
Update the MySQL connection string in `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=3306;Database=AgricultureEquipmentRentalDB;User Id=root;Password=your_password;CharSet=utf8mb4;"
}
```

### 3. Run Migrations & Seed Data
```bash
dotnet ef database update
```
*(On first application launch, sample users, machinery categories, and verified equipment are automatically seeded.)*

### 4. Run the Application
```bash
dotnet run
```
Open your browser and navigate to:
👉 `http://localhost:5148`

---

## 👥 Default Demo Credentials

| Role | Email | Password | Access Rights |
|---|---|---|---|
| **Admin** | `admin@agrirent.com` | `Admin@123` | Full platform control, approvals & reports |
| **CHC Organization** | `chc.haveli@agrirent.com` | `Owner@123` | Auto-approved government machinery fleet |
| **Private Owner** | `owner1@example.com` | `Owner@123` | Machinery listings, manual booking approval |
| **Farmer** | `farmer1@example.com` | `Farmer@123` | Booking machinery, payment, and QR passes |

---

## 📄 License
This project is developed for educational and academic demonstration purposes under the MIT License.
