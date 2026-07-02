# E-Commerce REST API

This is a full-featured E-Commerce backend API I built using ASP.NET Core, Entity Framework Core, and PostgreSQL. I built this project to strengthen my backend development skills and understand how real-world APIs are structured — from authentication all the way to business analytics.

---

## Why I built this

I wanted to go beyond simple CRUD tutorials and build something that actually mirrors what a real e-commerce backend looks like. That meant handling things like JWT refresh tokens, stock validation during checkout, purchase-verified reviews, and an admin dashboard — not just basic endpoints.

Every phase of this project taught me something new, and I debugged a lot of real EF Core and PostgreSQL issues along the way.

---

## Tech Stack

- **ASP.NET Core (.NET 9)** — Web API framework
- **Entity Framework Core** — ORM for database access
- **PostgreSQL** — Relational database
- **JWT Bearer Tokens** — Authentication
- **Swagger** — API documentation and testing

---

## What I built

### Authentication
I implemented JWT-based login and registration with a refresh token system. The access token is short-lived (1 hour) and the refresh token lasts 7 days — so users stay logged in without re-entering their password. I also built change password, which automatically invalidates the refresh token for security.

I also implemented the admin email system — admin emails are stored in the database, and when a user registers with one of those emails, they automatically get the Admin role assigned.

### Products & Categories
Admins can create, update, and delete products. Regular users can browse all products, search by keyword, or filter by category. Stock is automatically updated when orders are placed or cancelled.

### Cart
The cart auto-creates itself the first time a user adds an item. I added stock validation here too — users can't add more than what's available. Duplicate products just increase quantity instead of creating a new row.

### Orders
When a user places an order, the API checks stock one more time (because another user might have bought the same product between adding to cart and checking out). I also store the unit price at the time of purchase — so if the product price changes later, old orders still show what the user actually paid.

Cancelling an order restores stock automatically.

### Payments
Since this is a portfolio project, payments are simulated. But the logic is realistic — it checks for duplicate payments, generates a transaction ID, and updates the order status to "Confirmed" after a successful payment.

### Reviews
Users can only review products they have actually purchased and received (Confirmed order status). One review per product per user. Admins can delete any review; users can only delete their own.

### Admin Dashboard
A single endpoint that returns total users, total orders, total revenue from confirmed orders, order breakdown by status, low stock alerts, and the top 5 selling products. No new database tables needed — just querying what already exists.

---

## Key implementations and takeaways

- How JWT authentication and refresh token rotation works in practice
- Why EF Core creates shadow foreign key columns and how to fix it with `OnModelCreating`
- The difference between `Include` + `ThenInclude` vs direct `Select` in EF Core queries
- Why stock needs to be checked at order time even if it was checked at cart time (race conditions)
- How to store price snapshots in order items so historical data stays accurate
- PostgreSQL DateTime UTC issues and how to fix them with a global ValueConverter
- How to use `GroupBy` in EF Core for aggregated queries like top-selling products

---

## Project Structure

```
ECommerceAPI/
├── Controllers/       — API endpoints
├── Models/            — Database entities
├── DTOs/              — Request and response objects
├── Services/          — Business logic
├── Interfaces/        — Service contracts
├── Database/          — AppDbContext and migrations
└── appsettings.json   — Configuration
```

---

## Getting Started

**1. Clone the repo**
```bash
git clone https://github.com/yourusername/ECommerceAPI.git
cd ECommerceAPI
```

**2. Update `appsettings.json` with your PostgreSQL credentials and JWT secret**

**3. Run migrations**
```bash
dotnet ef database update
```

**4. Run the project**
```bash
dotnet run
```

**5. Open Swagger at `http://localhost:5039/swagger`**

To test: Register → Login → Copy the access token → Click Authorize in Swagger → Start testing endpoints.

---

## Author

**Praveen Sekar**

- GitHub: [github.com/yourusername](https://github.com/praveen13082000)

