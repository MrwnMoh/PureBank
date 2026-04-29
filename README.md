# 🏦 PureBank (C# WinForms & SQL Server)

<p align="center">
  <img src="https://readme-typing-svg.herokuapp.com?font=Fira+Code&size=28&pause=1000&color=0078D4&width=800&lines=PureBank+Digital+System;C%23+WinForms+Project;3-Tier+Architecture;Secure+Banking+Logic" alt="Typing Animation" />
</p>

<p align="center">
  <img src="https://img.shields.io/badge/C%23-Project-purple?style=for-the-badge&logo=c-sharp" alt="C#">
  <img src="https://img.shields.io/badge/.NET-Framework-blue?style=for-the-badge&logo=.net" alt=".NET">
  <img src="https://img.shields.io/badge/DB-SQL--Server-red?style=for-the-badge&logo=microsoft-sql-server" alt="SQL Server">
  <img src="https://img.shields.io/badge/UI-Guna2UI-00BFFF?style=for-the-badge" alt="GunaUI">
  <img src="https://img.shields.io/badge/Architecture-3--Tier-green?style=for-the-badge" alt="Architecture">
</p>

---

> [!CAUTION]
> **Important Note:** This project is for **Showcase Only**. Cloning the repository will not work out of the box because it is tightly coupled with a local SQL Server database and specific connection strings. It is shared here to demonstrate the **Architecture, UI Design, and Logic.**

---

## 📝 Introduction
**PureBank** is a professional, high-performance desktop banking application developed using **C# WinForms** and **SQL Server**. The system is built on a **3-Tier Architecture** (Presentation, Business Logic, and Data Access), providing a secure and organized way to manage users, bank accounts, and financial transactions.

---

## 🖼️ Project Screenshots

### 🔐 Authentication & Security
| 🔑 Login Screen | 📝 User Registration |
| :---: | :---: |
| <img src="https://github.com/MrwnMoh/PureBank/blob/main/Pics/Login.png" width="450" /> | <img src="https://github.com/MrwnMoh/PureBank/blob/main/Pics/Sign%20Up.png" width="450" /> |

### 👤 Customer Experience
| 📊 Customer Dashboard | 💸 Quick Transactions |
| :---: | :---: |
| <img src="https://github.com/MrwnMoh/PureBank/blob/main/Pics/Dashboard.png" width="450" /> | <img src="https://github.com/MrwnMoh/PureBank/blob/main/Pics/Transactions.png" width="450" /> |

### 🛠️ Admin Management
| 👥 User Management | 📂 Account Management |
| :---: | :---: |
| <img src="https://github.com/MrwnMoh/PureBank/blob/main/Pics/Users.png" width="450" /> | <img src="https://github.com/MrwnMoh/PureBank/blob/main/Pics/Accounts.png" width="450" /> |

---

## 🚀 Main Features

### 🏢 1. Admin Management Suite
* **Comprehensive User Control:** Manage all system users (Admins/Customers) with full CRUD operations.
* **Account Supervision:** Monitor all bank accounts, total liquidity, and system-wide statistics.
* **Advanced Search:** Filter users and accounts by ID, Name, or Role.

### 🧾 2. Banking Transactions
* **Financial Operations:** Real-time Deposit, Withdrawal, and Bill Payment logic.
* **Transaction Tracking:** Every action is recorded with a "Before" and "After" balance for audit.
* **Smart UI Updates:** Dynamic balance refreshing across the dashboard.

### 🛠️ 3. Robust Backend (3-Tier)
* **Logic Separation:** Business rules are separated from the SQL code for better maintainability.
* **Data Integrity:** Ensuring transactions only proceed if the balance is sufficient.
* **OOP Principles:** Built with clean classes and object-oriented logic.

---

## 📂 Project Structure

| Component | Responsibility | 
| :--- | :--- |
| **Presentation Layer** | WinForms UI (Guna2UI) for User and Admin interaction |
| **Business Logic (BLL)** | Validations, calculation logic, and transaction rules |
| **Data Access (DAL)** | Direct communication with SQL Server using ADO.NET |

---

## 👨‍💻 Author
**Marwan Mohammed**
> "Building secure and scalable desktop solutions – Focused on C#, SQL Server, and Clean Architecture."
