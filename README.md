# DVLD System – Driving & Vehicle License Department.

![Version](https://img.shields.io/badge/Version-1.0-blue)
![Status](https://img.shields.io/badge/Status-Initial%20Release-success)

## 📌 Overview

**DVLD System** is a desktop application designed to manage and organize the operations of a Driving and Vehicle License Department.

The system provides an integrated environment for managing people, users, applications, driving license tests, and license-related operations through a structured and user-friendly interface.

## ✨ Features

- **People Management:** Add, update, view, and manage people records.
- **User Management:** Manage system users and their accounts.
- **Applications Management:** Handle driving license applications.
- **Tests Management:** Schedule test appointments and record test results.
- **Driving Licenses Management:** Manage license issuance and related operations.
- **Detained Licenses Management:** Manage detained licenses and their release operations.
- **Database Integration:** Store and retrieve system data using SQL Server.

## 🏗️ Architecture

The project follows a **Three-Tier Architecture** to separate responsibilities and improve maintainability.

```text
DVLD System
│
├── Presentation Layer
│   └── Windows Forms UI
│
├── Business Layer
│   └── Business Logic and Rules
│
└── Data Access Layer
    └── SQL Server Database Operations
```

### Architecture Layers

- **Presentation Layer:** Handles the user interface and user interactions.
- **Business Layer:** Contains business logic and application rules.
- **Data Access Layer:** Handles communication with the SQL Server database.

## 🛠️ Technologies Used

- **Programming Language:** C#
- **Desktop Framework:** Windows Forms
- **Platform:** .NET Framework
- **Database:** Microsoft SQL Server
- **IDE:** Visual Studio
- **Architecture:** Three-Tier Architecture

## ⚙️ Requirements

To run this project, you need:

- Windows Operating System.
- Visual Studio.
- The .NET Framework version targeted by the solution.
- Microsoft SQL Server.
- The DVLD database and its required schema.

## 🚀 Getting Started

1. Clone the repository:

```bash
git clone https://github.com/YOUR_USERNAME/DVLD-System.git
```

2. Open the solution file (`.sln`) in Visual Studio.

3. Restore the required NuGet packages, if applicable.

4. Set up the DVLD database in SQL Server using the database scripts provided with the project.

5. Update the database connection string in the application configuration to match your SQL Server instance.

6. Build and run the application.

## 📸 Screenshots

Screenshots of the application will be added here.

## 📦 Version History

### Version 1.0 – Initial Release

- Initial release of the DVLD System.
- Core system modules implemented.
- Three-Tier Architecture established.
- SQL Server database integration.

## 👨‍💻 Author

**Asem Mohammed Alkainaei**

## 📄 License

This project is currently provided for educational and portfolio purposes. No separate open-source license has been specified.
