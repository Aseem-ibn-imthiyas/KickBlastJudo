# 🥋 KickBlastJudo

> A C# Windows Forms-based Judo Club Management System for managing athletes, coaches, competitions, training, payments, and club activities.

---

## 📌 About The Project

**KickBlastJudo** is a desktop-based Judo Club Management System developed using **C# Windows Forms** and the **.NET Framework**.

The system helps manage the day-to-day operations of a Judo club, including athlete registration, coach management, training assignments, competitions, payments, reports, and membership-related information.

The application provides a centralized interface for managing club activities and maintaining organized records.

---

## ✨ Features

### 🔐 Authentication

- User login
- User registration
- Authentication-based access
- Secure application entry

### 🥋 Athlete Management

- Athlete registration
- Athlete information management
- Athlete records
- Athlete-related activities
- Training management

### 👨‍🏫 Coach Management

- Coach registration
- Coach information management
- Coach records
- Coach assignment

### 🏆 Competition Management

- Competition management
- Competition registration
- Athlete competition assignments
- Competition-related records

### 🏋️ Training Management

- Training assignments
- Private training management
- Athlete training records
- Coach/training management

### 💳 Payment Management

- Payment records
- Training-related payments
- Competition-related payments
- Cost calculation

### 💰 Cost Calculation

- Training cost calculation
- Competition-related cost calculation
- Membership/activity cost management

### 📊 Reports

- Generate management reports
- View athlete-related information
- View competition information
- View payment information

### 🏠 Dashboard

- Centralized dashboard
- Quick access to application modules
- Club management overview

---

## 🛠️ Technologies Used

### Programming Language

- **C#**

### Framework

- **.NET Framework**

### User Interface

- **Windows Forms (WinForms)**

### Database

- SQL Database

### Development Environment

- **Visual Studio 2022**

### Package Management

- **NuGet**

---

## 📂 Project Structure

```text
KickBlastJudo/
│
├── DataBase/
│   └── Database files
│
├── KickBlastJudo/
│   │
│   ├── Class/
│   ├── Properties/
│   ├── Resources/
│   │
│   ├── App.config
│   ├── Program.cs
│   ├── KickBlastJudo.csproj
│   ├── packages.config
│   │
│   ├── AthleteRegistration.cs
│   ├── CoachRegistration.cs
│   ├── Competition.cs
│   ├── CompetitionAssignment.cs
│   ├── CostCalculation.cs
│   ├── Dashboard.cs
│   ├── DashboardHome.cs
│   ├── Login.cs
│   ├── Payment.cs
│   ├── PrivateTraining.cs
│   ├── Register.cs
│   ├── Reports.cs
│   ├── TrainingAssignment.cs
│   └── ...
│
├── .gitignore
├── KickBlastJudo.slnx
└── README.md