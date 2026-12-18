<div align="center">

<img src="docs/banner.svg" alt="Sales Management System" width="100%"/>

<br/>

![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Tailwind](https://img.shields.io/badge/Tailwind_CSS-06B6D4?style=for-the-badge&logo=tailwindcss&logoColor=white)
![Chart.js](https://img.shields.io/badge/Chart.js-FF6384?style=for-the-badge&logo=chartdotjs&logoColor=white)
![JavaScript](https://img.shields.io/badge/JavaScript-F7DF1E?style=for-the-badge&logo=javascript&logoColor=black)
![Status](https://img.shields.io/badge/Status-In_Progress-f59e0b?style=for-the-badge)

**A full-stack sales platform with a Liquid Glass UI, a secure ASP.NET Core API, and live dashboard analytics.**

[Overview](#-overview) · [Architecture](#-architecture) · [Modules](#-modules) · [Dashboard](#-dashboard) · [Structure](#-project-structure) · [Roadmap](#-roadmap)

</div>

<img src="docs/divider.svg" width="100%" alt=""/>

> **Last updated:** 18 December 2026  
> **Status:** Core frontend API integration is complete. Dashboard verification and extra inventory features are pending.

## 🎯 Overview

The goal of this phase was to connect the existing **Liquid Glass frontend** to the **ASP.NET Core Web API**, while **preserving the UI design and all business functionality**.

| Layer | Technology |
|-------|------------|
| Frontend | HTML, CSS, JavaScript, Tailwind CSS (Liquid Glass design) |
| Backend | ASP.NET Core Web API (.NET 10) |
| Database | SQL Server |

## 🏗 Architecture

```mermaid
flowchart LR
    A["🌐 Browser<br/>HTML + JavaScript"] -- "fetch() JSON" --> B["⚙️ ASP.NET Core API<br/>localhost:7212/api"]
    B -- "business rules" --> C[("🗄️ SQL Server")]
    C --> B --> A
```

| Responsibility | Lives in |
|----------------|----------|
| Display, forms, search, filters, charts | **Frontend** |
| Prices, stock checks, stock deduction and restoration, totals | **Backend** |
| Data storage | **Database** |

## 🎨 UI and Design

The **Liquid Glass design was fully preserved** during API integration.

| Retained | Retained |
|----------|----------|
| Liquid Glass UI | Glass cards |
| Ambient background effects | Modal designs |
| Responsive navbar | Toast notifications |
| Sidebar and mobile sidebar | Chart styling |
| Theme switcher and color themes | Responsive layouts |

## 🗂 Project Structure

```text
SalesManagement.UI/
├── index.html          # Dashboard
├── products.html       # Products
├── customers.html      # Customers
├── sales.html          # Sales + Invoice Details modal
├── css/
│   └── style.css       # Liquid Glass custom styles
└── js/
    ├── app.js          # Shared frontend logic
    ├── theme.js        # Theme switcher
    ├── dashboard.js    # Dashboard data, KPI cards, chart
    ├── products.js     # Products API integration
    ├── customers.js    # Customers API integration
    └── sales.js        # Sales + Invoice API integration
```

## ✅ Progress Summary

| Module / Feature | Status |
|------------------|--------|
| Products API integration and CRUD testing | ✅ Completed |
| Customers API integration and CRUD testing | ✅ Completed |
| Sales API integration and sale creation | ✅ Completed |
| Stock deduction and restoration | ✅ Completed |
| Invoice details and print invoice | ✅ Completed |
| Dashboard Sales, Customers, Products APIs | ✅ Integrated |
| Dynamic KPI cards | ✅ Implemented |
| Weekly Sales chart | ✅ Implemented |

## 🗺 Roadmap

| # | Task | Status |
|---|------|--------|
| 1 | Verify the five KPI values against database records | ⏳ Pending |
| 2 | Verify the Weekly Sales chart against sales records | ⏳ Pending |
| 3 | Implement Low Stock Alert | ⏳ Pending |
| 4 | Implement Inventory Health Summary | ⏳ Pending |
| 5 | Review the full application for UI and API issues | ⏳ Pending |
| 6 | Final end-to-end testing in the browser | ⏳ Pending |
| 7 | Prepare for production (including Tailwind build) | ⏳ Pending |

## 📌 Development Guidelines

- **Preserve** the current Liquid Glass frontend design and **do not reuse** the old one.
- Keep **frontend and backend responsibilities separate**.
- **Maintain existing API routes** unless changes are necessary.
- **Test every API operation** before calling a module complete.
- **Avoid unnecessary changes** to existing HTML and CSS.
- Continue development **one file at a time**.

<img src="docs/divider.svg" width="100%" alt=""/>

<div align="center"><sub>Sales Management System · Built with ASP.NET Core, SQL Server and a Liquid Glass UI</sub></div>