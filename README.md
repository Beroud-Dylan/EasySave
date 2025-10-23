# 💾 EasySave - Backup Management Software

*EasySave* is a comprehensive backup management application with **real-time remote monitoring** via WebSocket.  
Developed as a **school project** for CESI's Genius Software initiative, this solution provides an intuitive and efficient way to handle file backups with advanced monitoring capabilities.

---

## 💡 Application Concept

EasySave allows you to **create, manage, and execute file backups** with ease.  
The application features a **remote monitoring system** that uses WebSocket technology to track backup progress in real-time from any connected device.

Key capabilities:
- **Full backup management** — Create, modify, delete, and view all your backups
- **Real-time monitoring** — Track backup progress remotely via WebSocket
- **Batch operations** — Execute single or multiple backups simultaneously
- **Detailed reporting** — View comprehensive backup details and status

---

## ✨ Features

### Core Functionality
- **📋 View Backups** — Display a list of all configured backups with detailed information
- **➕ Create Backup** — Add new backups by specifying source files and/or folders
- **✏️ Modify Backup** — Update parameters of existing backup configurations
- **🗑️ Delete Backup** — Remove outdated or unnecessary backups
- **▶️ Execute Backup** — Run a specific backup task
- **🚀 Run All Backups** — Execute all configured backups in batch mode

### Advanced Features
- **🔌 WebSocket Monitoring** — Real-time progress tracking from remote devices
- **📊 Progress Dashboard** — Visual feedback on backup operations
- **⚡ Efficient Processing** — Optimized backup execution

---

## ⚙️ Project Information

| Category | Details |
|----------|---------|
| **Language** | C# |
| **Framework** | .NET 8.0 |
| **IDE** | Visual Studio |
| **Architecture** | Client-Server with WebSocket |
| **Status** | Finished |
| **Type** | Backup Management System |

---

## 🚀 Applications

The project consists of three distinct software components:

- **EasySave** — The main backup application
  - Performs all backup operations
  - Available with WPF graphical interface or console mode
  - Handles file and folder backup management
  
- **EasyViewer** — Remote monitoring application
  - Monitors backup progress in real-time via WebSocket
  - Tracks backups running on specific machines
  - Provides live status updates and progress information
  
- **CryptoSoft** — Encryption utility
  - Handles backup file encryption
  - Provides secure data protection
  - Integrates with EasySave for automated encryption

---

## 👥 Authors

**Developed by Team Genius Software 3:**
- **Dylan Beroud** — [@Beroud-Dylan](https://github.com/Beroud-Dylan)
- **Trystan Julien** — [@Trystancesi](https://github.com/trystancesi)
- **Xavier Ferber** — [@Xavier-Ferber](https://github.com/xavier-ferber)
- **Nicolas Mas** — [@MasNicolas](https://github.com/MasNicolas)

*A school project developed as part of the CESI Genius Software curriculum.*

---

## 📜 License

This project is developed as part of CESI training and is intended for educational purposes.