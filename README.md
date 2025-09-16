# Customer/Lead Image Upload Feature (Blazor + .NET 8)

This project is a demo implementation of an image upload feature for **Customers** and **Leads** using **Razor Pages + Minimal APIs** with an **in-memory database**.

## Features
- Upload multiple images for Customers and Leads.
- Images are stored as Base64 strings in the database.
- Limit of **10 images per customer/lead** (enforced in API & UI).
- View all uploaded images in a simple gallery.
- Delete images individually.
- Horizontal scrollable gallery for easy navigation.

## Tech Stack
- **.NET 8**
- **Entity Framework Core** (InMemory provider)
- **Razor Pages** for UI
- **Minimal APIs** for backend


## How to Run
1. Clone the repo
2. Run the app:
   ```bash
   dotnet run
