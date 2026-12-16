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

> **Last updated:** 16 December 2026  
> **Status:** Core frontend API integration is complete. Dashboard verification and extra inventory features are pending.
>
> Sections marked **Illustrative** or **Proposed** are examples and suggestions. Confirm real names and code against the source.

## 🎯 Overview

The goal of this phase was to connect the existing **Liquid Glass frontend** to the **ASP.NET Core Web API**, while **preserving the UI design and all business functionality**.

| Layer | Technology |
|-------|------------|
| Frontend | HTML, CSS, JavaScript, Tailwind CSS (Liquid Glass design) |
| Backend | ASP.NET Core Web API (.NET 10) |
| Database | SQL Server |
| Charts | Chart.js |

**Integrated modules:** Products · Customers · Sales · Invoice Details · Dashboard

**API base URL**

```text
https://localhost:7212/api
```

> The earlier version used Bootstrap. The current Liquid Glass frontend uses **Tailwind CSS**.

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

> ✅ **No backend business logic was moved into the frontend.**

**How each page works.** Every page has its own JavaScript file that:

1. **Loads** data from the API when the page opens.
2. **Renders** it (tables, cards, charts).
3. Sends **create, update, delete** requests on user action.
4. **Reloads** the data and shows a **toast** (success or error).

## 📦 Modules

### 🛍 Products

`products.html` · `js/products.js`

| Method | Endpoint | Function |
|--------|----------|----------|
| GET | `/api/Products` | Get all products |
| GET | `/api/Products/{id}` | Get a product by ID |
| POST | `/api/Products` | Create a product |
| PUT | `/api/Products/{id}` | Update a product |
| DELETE | `/api/Products/{id}` | Delete a product |

**Features:** load, add, edit, delete, search (name and code), stock status filter, statistics, database persistence.
**Testing:** GET, POST, PUT, DELETE, search ✅ · data persistence ✅ verified.

### 👥 Customers

`customers.html` · `js/customers.js`

| Method | Endpoint | Function |
|--------|----------|----------|
| GET | `/api/Customers` | Get all customers |
| GET | `/api/Customers/{id}` | Get a customer by ID |
| POST | `/api/Customers` | Create a customer |
| PUT | `/api/Customers/{id}` | Update a customer |
| DELETE | `/api/Customers/{id}` | Delete a customer |

**Features:** load, add, edit, delete (with **confirmation modal**), search, form validation, toast notifications.
**Testing:** GET, POST, PUT, DELETE, search ✅ · modal functionality ✅ verified.

### 💰 Sales

`sales.html` · `js/sales.js`

| Method | Endpoint | Function |
|--------|----------|----------|
| GET | `/api/Sales` | Get all sales |
| GET | `/api/Sales/{id}` | Get sale details |
| POST | `/api/Sales` | Create a new sale |
| DELETE | `/api/Sales/{id}` | Delete a sale |

**Features:** load sales, create sales, select customer and products, add multiple products, calculate totals, apply discounts, save, view invoice, delete.

## 🔐 Sales Business Logic

> **The backend calculates prices using the selling prices stored in the database.**
> The frontend **cannot override** the price by sending a different one.

**Why it matters:** anything sent by the browser can be changed (developer tools, API tools). If the server trusted the request price, a user could sell a product at any price. The server reads the price from the database and **ignores any price sent by the client**.

| | Trusting the client | This system |
|---|---------------------|-------------|
| Price | Used as sent | **Read from the database** |
| Risk | Manipulated totals | **Totals always correct** |

### Creating a sale

```mermaid
flowchart TD
    A[Validate products exist and are available] --> B[Validate requested quantities]
    B --> C[Retrieve selling prices from database]
    C --> D[Calculate sale total and net amount]
    D --> E[Save sale and sale details]
    E --> F[Deduct sold quantities from stock]
```

### Deleting a sale

```mermaid
flowchart TD
    A[Retrieve related sale details] --> B[Restore previously deducted stock]
    B --> C[Delete sale details]
    C --> D[Delete sale record]
```

**Example (Illustrative)**

| Event | Product stock |
|-------|--------------:|
| Before the sale | 10 |
| After a sale of 2 units | **8** (deducted) |
| After that sale is deleted | **10** (restored) |

> 💡 Stock changes and record changes should happen together inside **one database transaction**, so a failure cannot leave stock and sales out of step.

**Testing:** GET all, GET by ID, POST, DELETE ✅ · price validation ✅ · stock deduction ✅ · stock restoration ✅ (all verified).

## 🧾 Invoice and Printing

`sales.html` · `js/sales.js` · An **Invoice Details modal** opened with a **View** button on each sales record.

| Section | Content |
|---------|---------|
| Header | Invoice number, customer name, sale date, sale notes |
| Items | Product names and codes, quantities, unit prices, item totals |
| Summary | Subtotal, discount, net amount |
| Action | **Print invoice** |

**Testing:** View Invoice, Invoice Details, Product Details, Invoice Summary, Print Invoice ✅ all successful.

## 📊 Dashboard

`index.html` · `js/dashboard.js`

**Endpoints used:** `/api/Sales` (sales and revenue) · `/api/Customers` (customers) · `/api/Products` (products and stock)

### KPI cards

| KPI | Source | Calculation |
|-----|--------|-------------|
| **Monthly Revenue** | Sales API | Current month's net amount |
| **Orders Completed** | Sales API | Total number of sales records |
| **Registered Customers** | Customers API | Total number of customer records |
| **Total Products** | Products API | Total number of product records |
| **Total Stock Units** | Products API | Sum of stock quantities |

### Weekly Sales Trend chart

A dynamic **Chart.js** chart using real backend data.

| Feature | Details |
|---------|---------|
| Data | Real sales data from the backend |
| Period | Last seven days |
| Calculation | Daily sales from `netAmount` |
| Currency | Bangladeshi Taka |
| Styling | Existing gradient and chart styling kept |
| Layout | Responsive |

| Point | Why it matters |
|-------|----------------|
| All 7 days are always created | A day without sales shows **0**, with no gaps |
| Range uses `>= day` and `< nextDay` | Includes the whole day and avoids time-of-day mistakes |
| `netAmount` is used, not the pre-discount total | The chart shows **real revenue** |

**Dashboard testing**

| Test | Result |
|------|--------|
| Sales API connection | ✅ Successful |
| Customers API connection | ✅ Successful |
| Products API connection | ✅ Integrated |
| Loading message in console | ✅ Confirmed |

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

## 🔍 Console Verification

While testing the dashboard, this message appeared, confirming the API calls completed:

```text
dashboard.js:301 Dashboard data loaded successfully.
```

This Tailwind warning also appeared:

```text
cdn.tailwindcss.com should not be used in production.
```

| Question | Answer |
|----------|--------|
| What is it? | A production deployment warning |
| Is it an API error? | **No.** JavaScript and API integration are unaffected |
| What to do for production? | Build CSS with **Tailwind CLI** or **PostCSS** instead of the CDN script |

**Production setup (outline; follow the official Tailwind guide for your version)**

1. Install Tailwind CSS and its CLI with npm.
2. Create an input CSS file that imports Tailwind.
3. Build it into one static file (for example `css/tailwind.css`).
4. Replace the CDN `<script>` in each HTML page with a link to the built file.
5. Rebuild whenever classes change.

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

### Tasks 1 and 2: Verification plan (Proposed)

Table and column names are **examples**. Adjust them to your real schema.

| KPI | SQL check | Dashboard | Database | Match? |
|-----|-----------|-----------|----------|--------|
| Monthly Revenue | See query below | [ ] | [ ] | [ ] |
| Orders Completed | `SELECT COUNT(*) FROM Sales;` | [ ] | [ ] | [ ] |
| Registered Customers | `SELECT COUNT(*) FROM Customers;` | [ ] | [ ] | [ ] |
| Total Products | `SELECT COUNT(*) FROM Products;` | [ ] | [ ] | [ ] |
| Total Stock Units | `SELECT SUM(CurrentStock) FROM Products;` | [ ] | [ ] | [ ] |

<details>
<summary><b>SQL queries for verification</b></summary>

```sql
-- Monthly Revenue: current month's net amount
SELECT SUM(NetAmount) AS MonthlyRevenue
FROM Sales
WHERE SaleDate >= DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)
  AND SaleDate <  DATEADD(MONTH, 1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1));

-- Weekly Sales: daily net amount, last 7 days (days without sales are not returned)
SELECT CAST(SaleDate AS DATE) AS SaleDay, SUM(NetAmount) AS DailySales
FROM Sales
WHERE SaleDate >= DATEADD(DAY, -6, CAST(GETDATE() AS DATE))
GROUP BY CAST(SaleDate AS DATE)
ORDER BY SaleDay;
```

</details>

**How to verify**

1. Note the dashboard values.
2. Run the SQL queries and compare.
3. Add a **new sale** and check that Monthly Revenue, Orders Completed, Total Stock Units, and the chart update correctly.
4. **Delete** that sale and check the values go back (stock restored).
5. Test an **empty database** and a sale on the **first or last day of the month**.

### Tasks 3 and 4: Low Stock Alert and Inventory Health (Proposed)

| Feature | Proposed definition |
|---------|---------------------|
| **Out of stock** | Stock is `0` |
| **Low stock** | Stock above 0 and at or below a threshold (for example 10, ideally configurable) |
| **In stock** | Stock above the threshold |
| **Low Stock Alert** | Card or list of low and out-of-stock products with current stock |
| **Inventory Health Summary** | Product count per group, and optionally total stock value (stock × purchase price) |

> Use the **same thresholds** as the Products page stock filter so both pages agree.

<details>
<summary><b>Inventory health query (Proposed, threshold = 10)</b></summary>

```sql
SELECT
    SUM(CASE WHEN CurrentStock = 0              THEN 1 ELSE 0 END) AS OutOfStock,
    SUM(CASE WHEN CurrentStock BETWEEN 1 AND 10 THEN 1 ELSE 0 END) AS LowStock,
    SUM(CASE WHEN CurrentStock > 10             THEN 1 ELSE 0 END) AS InStock
FROM Products;
```

</details>

## 📌 Development Guidelines

- **Preserve** the current Liquid Glass frontend design and **do not reuse** the old one.
- Keep **frontend and backend responsibilities separate**.
- **Maintain existing API routes** unless changes are necessary.
- **Test every API operation** before calling a module complete.
- **Avoid unnecessary changes** to existing HTML and CSS.
- Continue development **one file at a time**.

<img src="docs/divider.svg" width="100%" alt=""/>

<div align="center"><sub>Sales Management System · Built with ASP.NET Core, SQL Server and a Liquid Glass UI</sub></div>