# 🚀 User Management System (Authentication & Authorization API)

A **modular and scalable User Management System** built with **ASP.NET Core (.NET 8)** following **Clean Architecture principles**, CQRS pattern, and modern security practices.

---

## 📌 Features

- 🔐 Authentication (JWT-based login system)
- 🔄 Refresh Token rotation
- 🧑‍⚖️ Role-Based Access Control (RBAC)
- 🔑 Permission-based authorization
- 📧 Email verification (Token & OTP)
- 🔁 Password reset (Token & OTP)
- 👤 User management (CRUD operations)
- 🛡️ Rate limiting for security
- 🌐 External login (Google OAuth)
- ⚙️ MediatR (CQRS pattern)
- 🧱 Clean Architecture structure
- 🐳 Docker support
- 📊 Monitoring-ready (Prometheus integration)

---

## 🏗️ Architecture

This project follows **Clean Architecture**:

```
API → Application → Domain → Infrastructure → BuildingBlocks (Shared Kernel)
```

| Layer | Responsibility |
|-------|----------------|
| **API** | Controllers & HTTP handling |
| **Application** | CQRS (Commands & Queries) using MediatR |
| **Domain** | Business rules & core entities |
| **Infrastructure** | Database, Identity, External services |
| **BuildingBlocks** | Shared utilities (Validation, Constants, etc.) |

---

## 🔐 Security Features

- JWT Authentication (Access + Refresh Tokens)
- Strong password policy validation
- Google OAuth login
- Rate limiting per endpoint
- Secure token-based email verification
- OTP-based security flows
- Account deletion protection flow

---

## ⚙️ Tech Stack

| Category | Technology |
|----------|------------|
| **Framework** | ASP.NET Core Web API (.NET 8) |
| **ORM** | Entity Framework Core |
| **Messaging** | MediatR (CQRS) |
| **Auth** | JWT + Google Identity Services |
| **Cache** | Redis |
| **DevOps** | Docker & Docker Compose |
| **Monitoring** | Prometheus |

---

## 🐳 Running with Docker

```bash
docker-compose up --build
```

---

## ⚙️ Configuration

Update `appsettings.json`:

```json
{
  "Jwt": {
    "Issuer": "UserManagementAPI",
    "Audience": ["WebFrontend", "MobileApp"],
    "ExpireMinutes": 15
  }
}
```

> 👉 Sensitive data should be stored in `appsettings.Development.json` or environment variables (`.env`)

---

## 📡 API Overview

### 🔑 Authentication

| Method | Endpoint | Description |
|--------|----------|-------------|
| `POST` | `/api/v1/auth/login` | Login and get tokens |
| `POST` | `/api/v1/auth/refresh` | Refresh access token |
| `POST` | `/api/v1/auth/logout` | Logout and revoke token |

### 👤 Users

| Method | Endpoint | Description |
|--------|----------|-------------|
| `POST` | `/api/v1/users` | Register new user |
| `GET` | `/api/v1/users` | Get all users |
| `GET` | `/api/v1/users/{id}` | Get user by ID |
| `PATCH` | `/api/v1/users/me` | Update profile |

### 🧑‍⚖️ Roles

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/v1/roles` | Get all roles |
| `POST` | `/api/v1/roles` | Create role |
| `POST` | `/api/v1/roles/{id}/permissions` | Assign permissions to role |

### 🔑 Permissions

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/v1/permissions` | Get all permissions |

---

## 📧 Email Verification

- ✅ Token-based verification
- ✅ OTP-based verification
- ✅ Resend verification supported

---

## 🔁 Password Reset Flow

- ✅ Request reset (OTP or Token)
- ✅ Confirm reset
- ✅ Secure validation flow

---

## 🧠 Design Patterns Used

- ✅ CQRS (Command Query Responsibility Segregation)
- ✅ Repository Pattern
- ✅ Unit of Work
- ✅ Mediator Pattern
- ✅ Options Pattern

---

## 📊 Monitoring

Prometheus scraping enabled via `prometheus.yml`:

```yaml
scrape_configs:
  - job_name: 'my-api'
    scheme: https
    tls_config:
      insecure_skip_verify: true
    static_configs:
      - targets: ['host.docker.internal:7284']
```

---

## 🐛 Status

> This project is under **active development** and continuously improved.

---


## 👨‍💻 Author

Built by **[AbdulHaDi Darwish]** — Focused on building scalable backend systems using .NET.

---

## ⭐ Support

If you find this project useful, give it a ⭐ on GitHub — it helps a lot!
