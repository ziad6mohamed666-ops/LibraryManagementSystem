# Library Management System — Libra Pro (C# Windows Forms)

A commercial-grade, multi-page Windows Desktop application built with **C#**, **Windows Forms**, and **System.Drawing** on **.NET 10 Windows**. Designed with a cohesive Dark Navy and Blue UI, the system manages books, members, borrowing/returning circulation, hierarchical categories, dynamic grouped reports, and overdue fine calculations while demonstrating Windows Programming concepts (Course Sections 1–5).

> **In-Memory Data Notice:** In v1.0, all books, members, categories, borrowing transactions, and activity logs reside in shared in-memory collections (`LibraryStore`). All edits synchronize live across every form while running and **reset to the initial sample dataset when the application closes**.

---

## 1. Purpose & Objectives

Traditional manual or spreadsheet-based library management struggles with duplicate catalog IDs, inaccurate shelf availability, unverified suspended accounts, and error-prone overdue fine math. **Libra Pro** solves these issues by providing:

- **Centralized Catalog & Stock Control:** Unique Book ID enforcement, total vs. available copy validation, live search, and local PNG book covers.
- **Member Directory & Eligibility Checks:** Mutually exclusive membership tiers (`Standard`, `Student`, `Faculty`, `Premium`), active/suspended status flags, and regex email/phone validation.
- **Safe Circulation & Return Settlement:** Prevents lending to suspended members or out-of-stock books, automatically adjusts available stock on checkout/return, and calculates overdue days and fines (`$1.50/day`).
- **Hierarchical Taxonomy & Analytics:** Multi-level category `TreeView` with `ImageList` icons, 6 grouped `ListView` reports, and a standalone fine & discount calculator.

---

## 2. Main Features

| Module / Form | Key Capabilities |
|---|---|
| **`MainDashboardForm`** | 6 live KPI cards (Total Books, Total Members, Available, Borrowed, Overdue, Outstanding Fines), Recent Activities `ListView`, Quick Navigation buttons, `MouseClick` card shortcuts, and multicast `LibraryStore.DataChanged` updates. |
| **`BooksManagementForm`** | Add, Edit, Delete, and live search by ID/Title/Author; duplicate ID rejection; `PictureBox` cover preview + `OpenFileDialog`; `ComboBox` category; `DomainUpDown` edition; `NumericUpDown` stock bounds; `RadioButton` toggle between `Details` (`SmallImageList`) and `Covers` (`LargeIcon` + `LargeImageList`). |
| **`MembersManagementForm`** | Register, Edit, Delete, and multi-field search; `RadioButton` membership tiers; `CheckBox` active/notification toggles; `Active Only` filter; grouped `ListView`; regex email/phone validation. |
| **`BorrowReturnForm`** | Member & Book `ComboBox` selection with live eligibility alerts, synced `DomainUpDown` loan presets (`7–30` days) & `NumericUpDown`, `ReadOnly` due date, return settlement with fine math, grouped transaction history, and link to `FineCalculatorForm`. |
| **`CategoriesForm`** | Multi-level `TreeView` with 22×22 PNG icons in `ImageList`, `MouseDown` node selection (`GetNodeAt`), subtree book filtering in `lvCategoryBooks`, and protected add/remove category actions. |
| **`ReportsForm`** | 6 dynamic `Details` reports (`All Books`, `Available Books`, `Borrowed Books`, `Members`, `Overdue Transactions`, `Fine Summary`), `ListViewGroup` toggle, `SmallImageList` status dots, and `DomainUpDown` sorting. |
| **`FineCalculatorForm`** | Overloaded constructor `FineCalculatorForm(int initialOverdueDays)`, `CalculatedFinalAmount` property, `NumericUpDown` inputs, optional percentage discount `CheckBox`, `ReadOnly` outputs, and dual handlers on `btnCalculate.Click`. |
| **`AboutForm`** | System summary, explicit in-memory storage disclosure, `PictureBox` logo, and 5-group `ListView` mapping Course Sections 1–5. |

---

## 3. Technologies & Frameworks Used

- **Language & Runtime:** C# on **.NET 10.0 (`net10.0-windows`)**
- **UI Framework:** `System.Windows.Forms` (WinForms Designer-compatible `*.Designer.cs` + `BaseLibraryForm` inheritance)
- **Graphics & Custom Rendering:** `System.Drawing` & `System.Drawing.Drawing2D` (`GraphicsPath` rounded cards, custom `OwnerDraw` dark `ListView` headers/rows, PNG asset loading)
- **IDE & Build Tooling:** Visual Studio .NET / MSBuild (`LibraryManagementSystem.sln`)
- **Data Structures & Validation:** Standard .NET `List<T>`, `Dictionary<K,V>`, `HashSet<string>`, `Queue<CategoryItem>`, LINQ, custom delegates/events, and `System.Text.RegularExpressions`

---

## 4. System Architecture

The solution follows a clean 3-layer separation:

1. **Presentation Layer (`Forms/`):** `BaseLibraryForm` provides the unified 230px Dark Navy sidebar (`BuildSidebarNavigation()`), top header bar, status footer, and safe closing lifecycle. All 8 operational forms inherit from `BaseLibraryForm`.
2. **Helper Layer (`Helpers/`):** `NavigationHelper` (multi-form caching & switching), `ThemeHelper` (Dark Navy palette, rounded cards, flat hover buttons, `OwnerDraw` `ListView`), `AssetHelper` (cover & icon `ImageList` builders), and `ValidationHelper` (regex checks & `MessageBox` dialogs).
3. **Data & Domain Layer (`Data/` & `Models/`):** `LibraryStore` maintains shared static in-memory collections, enforces business rules, and broadcasts `DataChanged` and `ActivityLogged` delegate events whenever state mutates.

---

## 5. Folder & File Structure

```text
LibraryManagementSystem/
├── .env.example
├── .gitignore
├── LICENSE                                       # Proprietary All Rights Reserved (2026)
├── LibraryManagementSystem.sln
├── README.md
├── LibraryManagementSystem/
│   ├── LibraryManagementSystem.csproj
│   ├── Program.cs                                # Application entry point (Main & Application.Run)
│   ├── Assets/
│   │   ├── Covers/                               # 8 local PNG book cover images
│   │   └── Icons/                                # app_logo.png + 11 category PNG icons
│   ├── Data/
│   │   └── LibraryStore.cs                       # Shared in-memory store, seed data, delegates & CRUD
│   ├── Forms/
│   │   ├── BaseLibraryForm.cs / .Designer.cs
│   │   ├── MainDashboardForm.cs / .Designer.cs
│   │   ├── BooksManagementForm.cs / .Designer.cs
│   │   ├── MembersManagementForm.cs / .Designer.cs
│   │   ├── BorrowReturnForm.cs / .Designer.cs
│   │   ├── CategoriesForm.cs / .Designer.cs
│   │   ├── ReportsForm.cs / .Designer.cs
│   │   ├── FineCalculatorForm.cs / .Designer.cs
│   │   └── AboutForm.cs / .Designer.cs
│   ├── Helpers/
│   │   ├── AssetHelper.cs
│   │   ├── NavigationHelper.cs
│   │   ├── ThemeHelper.cs
│   │   └── ValidationHelper.cs
│   └── Models/
│       ├── ActivityLogItem.cs
│       ├── Book.cs
│       ├── BorrowTransaction.cs
│       ├── CategoryItem.cs
│       ├── Enums.cs
│       └── Member.cs
└── Library_Management_System_Documentation/      # Complete PDF documentation package
    ├── README.md
    ├── Library_Management_System_Complete_Documentation.pdf
    ├── Library_Management_System_Presentation.pdf
    ├── Library_Management_System_Study_Guide.pdf
    ├── Team_Work_Distribution.pdf
    ├── Team_Member_01_Individual_Work.pdf ... Team_Member_10_Individual_Work.pdf
    └── assets/screenshots/                       # Actual captured PNG screenshots
```

---

## 6. Installation, Setup & Environment Configuration

### Prerequisites
- **Operating System:** Windows 10 or Windows 11
- **.NET SDK:** [.NET 10.0 SDK](https://dotnet.microsoft.com/download) (with Windows Desktop runtime)
- **IDE (Optional):** Visual Studio 2022/2026 with the **.NET desktop development** workload

### Installation
```powershell
git clone <repository-url>
cd LibraryManagementSystem
```

### Environment Variables Configuration
The application runs self-contained in memory in v1.0 and does **not** require external credentials or a `.env` file to run. A reference template is provided in [`.env.example`](.env.example):

```powershell
# Optional: review default configuration parameters in .env.example
Copy-Item .env.example .env
```

*(Never commit `.env` or sensitive credentials; `.gitignore` excludes `.env` and `*.Local.json` automatically.)*

---

## 7. Building & Running Locally

### Using .NET CLI
```powershell
# Restore & build Debug
dotnet build LibraryManagementSystem.sln --configuration Debug

# Build Release
dotnet build LibraryManagementSystem.sln --configuration Release

# Run the desktop application
dotnet run --project LibraryManagementSystem\LibraryManagementSystem.csproj
```

### Using Visual Studio
1. Open `LibraryManagementSystem.sln`.
2. Ensure `LibraryManagementSystem` is set as the Startup Project.
3. Press **F5** (or **Ctrl+F5**) to launch `MainDashboardForm` centered on screen.

---

## 8. Application Screenshots

### Executive Dashboard & Books Catalog
![Executive Dashboard](Library_Management_System_Documentation/assets/screenshots/01_MainDashboardForm.png)
![Books Management](Library_Management_System_Documentation/assets/screenshots/02_BooksManagementForm_Details.png)

### Members Directory & Borrow / Return Desk
![Members Management](Library_Management_System_Documentation/assets/screenshots/03_MembersManagementForm.png)
![Borrow and Return](Library_Management_System_Documentation/assets/screenshots/04_BorrowReturnForm.png)

### Categories TreeView, Reports & Fine Calculator
![Categories Taxonomy](Library_Management_System_Documentation/assets/screenshots/05_CategoriesForm.png)
![Overdue Reports](Library_Management_System_Documentation/assets/screenshots/06b_ReportsForm_Overdue.png)
![Fine Calculator](Library_Management_System_Documentation/assets/screenshots/07_FineCalculatorForm.png)

---

## 9. Documentation Package

Complete academic and technical PDFs (including full documentation, a 19-slide presentation, a 32-question study guide, a 10-member work distribution plan, and 10 individual member portfolios) are available in [`Library_Management_System_Documentation/`](Library_Management_System_Documentation/README.md).

---

## 10. Copyright & Usage Restrictions

**Copyright © 2026 [Project Author / Copyright Holder Name]. All Rights Reserved.**

This repository is made **publicly viewable** solely for academic evaluation, demonstration, and portfolio review. **Public visibility does NOT grant an open-source license.** Copying, modifying, redistributing, publishing, sublicensing, or using this software or its documentation commercially without prior explicit written permission from the copyright holder is strictly prohibited. See [`LICENSE`](LICENSE) for full legal terms.
