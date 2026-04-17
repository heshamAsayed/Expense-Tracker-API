# 💰 Expense Tracker API

A RESTful API for managing personal expenses with user authentication using JWT. Each user can securely create, read, update, and delete their own expenses with full data isolation.

---

## 📌 Project Reference

This project is based on the roadmap.sh backend challenge:

👉 https://roadmap.sh/projects/expense-tracker-api

---

## 🚀 Features

### 👤 Authentication
- User signup
- User login
- JWT-based authentication
- Protected routes using Bearer token

### 💰 Expenses Management
- Create a new expense
- Update an existing expense
- Delete an expense
- Retrieve all expenses for the authenticated user

### 🔎 Filtering Support
- Past week
- Past month
- Last 3 months
- Custom date range (start & end date)

---

## 🧾 Expense Categories

- Groceries  
- Leisure  
- Electronics  
- Utilities  
- Clothing  
- Health  
- Others  

---

## 🧰 Tech Stack (Suggested)

- ASP.NET Core Web API
- Entity Framework Core
- SQL Server / PostgreSQL
- JWT Authentication
- BCrypt for password hashing

---

## 🏗️ System Design Overview

- Controllers → Handle HTTP requests
- Services → Business logic layer
- Database → Stores users & expenses
- JWT → Secures API endpoints
- Middleware → Handles authentication

---

## 🔐 Authentication Flow

1. User signs up
2. User logs in
3. Server generates JWT token
4. Token is used in requests:

```http
Authorization: Bearer <token>