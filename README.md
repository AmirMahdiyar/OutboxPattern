# 📥 .NET 9 Transactional Outbox Pattern

A high-performance, practical implementation of the **Transactional Outbox Pattern** using **.NET 9**, **SQL Server**, and **Quartz.NET**. This project demonstrates how to guarantee consistency in **Event-Driven Designs** by ensuring database updates and message publishing occur as a single atomic unit.

## 🚀 The Core Problem
In a distributed system, you often need to save data to a database and simultaneously publish an event to a message broker. If the database save succeeds but the network fails before the event is sent, your services become desynchronized.

## 💡 The Solution
This implementation uses the **Outbox Pattern**:
1. **Atomic Persistence:** Your domain entities and outbox messages are saved in a single SQL Server transaction.
2. **EF Core Interceptor:** Uses a `SaveChangesInterceptor` to automatically detect domain events and convert them into Outbox entries.
3. **Guaranteed Delivery:** A Quartz.NET background worker polls the Outbox table and dispatches messages to the broker.

## 🛠️ Tech Stack
* **Framework:** .NET 9 (Latest)
* **Database:** SQL Server
* **ORM:** Entity Framework Core 9
* **Scheduler:** Quartz.NET (Background Worker)
* **Architecture:** Event-Driven Design

---

