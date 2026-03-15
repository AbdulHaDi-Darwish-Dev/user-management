# User Management System (Authentication & Authorization)

## Description
This is a **simple and reusable User Management module** for .NET 10 projects, built as a **RESTful API using ASP.NET Core Web API**.  
It provides essential features like:  
- **Authentication** (login with secure password hashing)  
- **Authorization** (role-based access control)  
- **OTP verification** for extra security  
- **JWT token issuance** for API protection  
- **Onion Architecture** for clean layered design  
- **Rate Limiting** to prevent brute force attacks  
- **CORS configuration** for secure cross-origin requests  
- **Seven Layers of Security** implemented for defense-in-depth  

This module can be integrated into any project to save time and maintain consistent authentication logic.

---

## Features
- RESTful API endpoints for **User Management**  
- Register new users with **Argon2id hashed passwords**  
- Login with **username & password**  
- **OTP generation and verification**  
- **JWT token creation and validation**  
- **Role-based access control** (Admin / User)  
- **Account lock** after multiple failed login attempts  
- Clear **OutputResult pattern** for API responses  
- **Onion Architecture**: separates Domain, Application, Infrastructure, and Presentation layers  
- **Rate Limiting** on login and OTP endpoints  
- **CORS support** for frontend integration  
- **Multiple layers of protection**: input validation, hashing, auth checks, HTTPS enforcement, JWT, roles, rate limiting

---

## Tech Stack
- **Backend:** C# .NET 10, **ASP.NET Core Web API**  
- **Database:** SQL Server 
- **Security:** Argon2id, JWT, OTP, Rate Limiting, Seven Layers of Protection  
- **Architecture:** Onion Architecture  
- **API Style:** RESTful endpoints  

---
