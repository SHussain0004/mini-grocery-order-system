
# Mini Grocery Order System – Demo Task 1

##  Overview
This project is a **Mini Grocery Order System** built as part of **Demo Task 1**.
The goal of this task is to demonstrate **backend architecture**, **business logic separation**, and **API discipline**.

> UI is intentionally kept minimal.  
> Focus is on backend responsibility and clean design.

---

## Tech Stack
- Backend: **ASP.NET Core Web API**
- ORM: **Entity Framework Core**
- Database: Any SQL database (SQL Server / SQLite)
- Frontend: Ionic + Angular (basic, optional)

---

### Project Structure

```
MiniGrocery.Api
│
├── Controllers
│   ├── ProductsController.cs
│   └── OrdersController.cs
│
├── Services
│   ├── IOrderService.cs
│   └── OrderService.cs
│
├── Repositories
│   ├── IProductRepository.cs
│   ├── ProductRepository.cs
│   ├── IOrderRepository.cs
│   └── OrderRepository.cs
│
├── Models
│   ├── Product.cs
│   └── Order.cs
│
├── Data
│   └── AppDbContext.cs
```

---

## Architecture Responsibility

### Controller
- Handles HTTP request & response only
- No business logic

### Service
- Contains all business logic
- Order validation
- Stock checking
- Price calculation
- Transaction handling

### Repository
- Database access only
- No business rules

### Model
- Database schema
- Entity definitions

---

## APIs (STRICTLY LIMITED)

### 1️ GET /products
- Fetches list of available products

### 2️ POST /orders
- Places an order
- Handles **all order logic**:
  - Product existence check
  - Stock availability check
  - Stock reduction
  - Order creation
  - Total price calculation

 No additional APIs are used as per task rules.

---

## Order Logic Flow (POST /orders)

1. Start database transaction
2. Check if product exists
3. Validate stock availability
4. Reject order if stock is insufficient
5. Reduce product stock
6. Create order record
7. Commit transaction

All operations are executed in **ONE database transaction** to ensure consistency.

---

##  Important Rules Followed
- Only **2 APIs** are created
- No business logic inside controllers
- No separate stock-check APIs
- No database triggers or stored procedures
- No business logic in frontend

---

##  Edge Case Handling
- If stock is insufficient, order is rejected
- Prevents partial updates using transactions

---

##  Screen Recording Explanation (Expected)
- Folder structure walkthrough
- Order flow explanation
- Why transaction is required
- Why logic is placed in service layer

---

##  Conclusion
This project strictly follows the task guidelines and focuses on:
- Clean architecture
- Backend responsibility
- Logic clarity
- API discipline

## thank you sir 
