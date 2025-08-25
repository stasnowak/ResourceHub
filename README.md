# (DEMO) ResourceHub 🧩

A compact REST API for managing "resources" with modern .NET practices. It showcases a clean endpoint-first approach, solid layering, and executable acceptance tests.

## ✨ Features

- ⚡ FastEndpoints for expressive, testable REST endpoints
- 📘 OpenAPI/Swagger UI for interactive API exploration
- 🧱 EF Core with PostgreSQL for persistence
- 🔁 Deterministic testing via brokers for time and GUIDs
- 🔐 Simple cookie-based authentication (demo-friendly)
- 🐳 Optional Docker workflow for quick runs
- 🧪 Acceptance tests to validate behavior end-to-end

## 🧰 Tech Stack

- API: ASP.NET Core + FastEndpoints (+ FastEndpoints.Swagger)
- Auth: Cookie-based authentication (kept simple for the demo)
- Data: EF Core + Npgsql (PostgreSQL)
- Tests: xUnit (acceptance-style tests)