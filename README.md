# Harshit Coding Assessment - ABC Pharmacy Inventory

An ASP.NET Core Web API (built with MVC-style `[ApiController]` controllers)
paired with a vanilla-JavaScript single-page frontend for tracking pharmacy
drug stock and sales.

## What it does

- Lists drugs in an inventory table (all attributes except Notes), color-coded:
  - **Red** row: expiry date is less than 30 days away
  - **Yellow** row: quantity on hand is less than 10
- Register a new drug through the on-page form
- Filter the inventory by name or brand
- Record a sale from the inventory table, which deducts stock and appends
  an entry to the Transactions tab

## Tech stack

- **Backend**: ASP.NET Core (.NET 8) Web API using `ControllerBase` +
  `[ApiController]` classes (the same MVC-framework controller pattern the
  assessment brief describes), with attribute routing
- **Frontend**: Plain HTML/CSS/JavaScript served from `wwwroot`, using a
  `<template>` element for row rendering and a tabbed layout
- **Storage**: JSON files under `Data/` (`drugs.json`, `sales.json`),
  accessed through a shared generic `JsonFileStore<T>` - no database

## Project layout

```
Harshit_Coding_Assessment/
  Controllers/
    DrugsController.cs        api/inventory - list/register drugs
    TransactionsController.cs api/transactions - list/log sales
  Features/
    Drugs/         Drug, AddDrugRequest, DrugStore
    Sales/         SaleRecord, SellRequest, SalesLedger
  Storage/         JsonFileStore<T> - generic async JSON file persistence
  Data/            drugs.json, sales.json (seeded with sample data)
  wwwroot/         index.html, css/styles.css, js/main.js (the SPA)
  Program.cs       App startup: registers services and maps controllers
```

This mirrors Vyshnavi_Coding_Assessment's overall approach (Web API +
JavaScript SPA, backed by JSON files) but with a different project layout
(feature folders instead of flat `Models`/`Services`), different entity and
route naming (`Drug`/`DrugStore` vs `Medicine`/`MedicineService`, `api/inventory`
and `api/transactions` vs `api/medicines` and `api/sales`), a generic
`JsonFileStore<T>` shared by both features instead of duplicated file I/O
per service, and a differently themed, tabbed frontend.

## Prerequisites

Install the .NET 8 SDK if it isn't already installed:

```bash
brew install --cask dotnet-sdk
```

or download it from https://dotnet.microsoft.com/download/dotnet/8.0

Verify with:

```bash
dotnet --version
```

## How to run

From this project folder:

```bash
cd Harshit_Coding_Assessment
dotnet restore
dotnet run
```

The console output will show the URL it's listening on (for example
`http://localhost:5000`). Open that URL in a browser to use the app.

## API endpoints

| Method | Route                          | Description                                |
|--------|----------------------------------|---------------------------------------------|
| GET    | `/api/inventory?search=term`    | List drugs, optionally filtered              |
| POST   | `/api/inventory`                | Register a new drug                          |
| GET    | `/api/transactions`             | List all sale records                        |
| POST   | `/api/transactions`             | Log a sale (`drugId`, `quantitySold`)        |
