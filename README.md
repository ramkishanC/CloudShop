# ☁️ Distributed CloudShop E-Commerce

A modern, distributed e-commerce application built with **.NET 8 Microservices**, utilizing **Event-Driven Architecture** and a **Blazor Interactive Server** frontend.

---

## 🚀 Overview

CloudShop demonstrates a complete microservices-based e-commerce system covering the *happy path*:

* Browsing products
* Managing a shopping basket
* Secure checkout
* Asynchronous order processing using message brokers

The system is designed for scalability, resiliency, and real-world enterprise patterns.

---

## 🏗️ Architecture

### Frontend

* **Blazor Web App (Interactive Server)**
* **Radzen Blazor Components** for UI

### Gateway

* **YARP (Yet Another Reverse Proxy)**

### Microservices

* **Catalog API** – Product management (SQL Server)
* **Basket API** – Shopping cart management (Redis)
* **Ordering API** – Order placement & status (SQL Server)
* **Payment API** – Mock payment processor (Event-based)

### Infrastructure

* **RabbitMQ** – Message broker (MassTransit)
* **SQL Server** – Relational data storage
* **Redis** – Distributed caching
* **Seq** – Centralized structured logging

---

## 🛠️ Tech Stack

* **Framework**: .NET 8
* **Language**: C#
* **Frontend**: Blazor, Radzen
* **Databases**: SQL Server (EF Core), Redis (StackExchange.Redis)
* **Messaging**: MassTransit + RabbitMQ
* **Containerization**: Docker, Docker Compose

---

## 📋 Prerequisites

Ensure the following are installed:

* Docker Desktop (must be running)
* .NET 8 SDK
* Visual Studio 2022 (recommended) or VS Code

---

## ⚙️ How to Run

### Option 1: Docker Compose (Recommended)

Runs infrastructure services and APIs in Docker, while the Web UI can run locally.

1. Open a terminal in the solution root directory (where `docker-compose.yml` exists)
2. Run:

```powershell
docker-compose up -d --build
```

3. Wait for all containers to start
4. Verify with:

```powershell
docker ps
```

---

### Option 2: Visual Studio (Debug Mode)

1. Open the solution in Visual Studio
2. Right-click **Solution → Properties → Startup Project**
3. Select **Multiple startup projects**
4. Set **Start** for:

   * Catalog.API
   * Basket.API
   * Ordering.API
   * Payment.API
   * YarpGateway
   * Web.UI
5. Press **F5**

---

## 🔌 Service Endpoints

| Service      | Local URL                                        | Docker Port | Description                    |
| ------------ | ------------------------------------------------ | ----------- | ------------------------------ |
| Web UI       | [https://localhost:7000](https://localhost:7000) | —           | Main Storefront                |
| YARP Gateway | [http://localhost:5000](http://localhost:5000)   | 8080        | API Gateway                    |
| Catalog API  | [http://localhost:5050](http://localhost:5050)   | 8080        | Products & Categories          |
| Basket API   | [http://localhost:5070](http://localhost:5070)   | 8080        | Cart Management                |
| Ordering API | [http://localhost:5090](http://localhost:5090)   | 8080        | Order Processing               |
| Payment API  | [http://localhost:8004](http://localhost:8004)   | 8080        | Payment Simulation             |
| RabbitMQ     | [http://localhost:15672](http://localhost:15672) | 15672       | Broker Dashboard (guest/guest) |
| Seq          | [http://localhost:5341](http://localhost:5341)   | 80          | Centralized Logging            |

---

## 💡 Key Business Logic & Mocking

### 1️⃣ Payment Simulation

The **Payment API** simulates a real bank transaction:

* ✅ **Success**: Order Total < $10,000
* ❌ **Failure**: Order Total ≥ $10,000

A **2-second artificial delay** is added to simulate real-world processing latency.

---

### 2️⃣ Order Saga (Event Flow)

1. User clicks **Place Order**
2. Basket API publishes `BasketCheckoutEvent`
3. Ordering API:

   * Consumes event
   * Creates Order (Status: *Pending*)
   * Publishes `OrderCreatedEvent`
4. Payment API:

   * Consumes order event
   * Publishes `PaymentSucceededEvent` or `PaymentFailedEvent`
5. Ordering API updates order status to **Paid** or **Cancelled**

---

## 📂 Project Structure

```plaintext
Root
├── src
│   ├── BuildingBlocks          # Shared libraries (events, messaging)
│   ├── Services
│   │   ├── Basket              # Redis-based cart service
│   │   ├── Catalog             # SQL-based product catalog
│   │   ├── Ordering            # Order lifecycle management
│   │   ├── Payment             # Payment simulation service
│   │   ├── Identity            # (Optional) Authentication service
│   ├── Web
│   │   ├── Web.UI              # Blazor Frontend
│   ├── YarpGateway             # API Gateway
├── docker-compose.yml          # Container orchestration
└── README.md
```

---

## 🐛 Troubleshooting

### Database Connection Errors

* Ensure SQL Server container is running
* Verify password consistency between `appsettings.json` and `docker-compose.yml`

### RabbitMQ Connection Refused

* Use `rabbitmq` hostname inside Docker
* Use `localhost` when running locally

### Product Image Upload Issues

* Ensure image size is under **5MB** (configured limit)

### Product Filtering Not Working

* Ensure query string is passed correctly:

```
?category=CategoryName
```

* Home page listens to URL changes

---

## ✅ Status

✔ Fully functional microservices architecture
✔ Event-driven order processing
✔ Dockerized infrastructure
✔ Production-style patterns

---

**Happy Coding 🚀**
