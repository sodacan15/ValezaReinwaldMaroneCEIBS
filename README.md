# InventoryMvcApp

Campus Equipment Inventory & Borrowing System - ASP.NET Core MVC, Entity Framework Core (SQLite), Bootstrap 5.

## Run

    dotnet ef database update    # creates inventory.db from the migrations (starts empty)
    dotnet run

Then open the URL printed in the console (http://localhost:5292 with the `http` profile).

## Features

- Equipments: full CRUD, server-side search by item name or asset tag, category filter
- Borrow records: borrowing blocked when the item is under repair or stock is too low; stock is deducted on borrow and restored by the Return action
- Categories and borrowers: CRUD so records can be managed from the UI
- Sample data is entered through the UI; there is no seed data in the code
