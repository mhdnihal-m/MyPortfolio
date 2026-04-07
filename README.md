# MyPortfolio - .NET Web API Backend

This is the backend service for my personal portfolio website, built with a focus on **Clean Architecture** and **SOLID principles**.

## 🚀 Tech Stack
* **Framework:** .NET 8.0 / 9.0
* **Database:** PostgreSQL (Hosted on Render)
* **ORM:** Entity Framework Core
* **Tools:** Swagger UI, AutoMapper

## 🏗️ Architecture
The project follows **Clean Architecture** to ensure separation of concerns:
* **Domain:** Core entities and business logic.
* **Application:** Interfaces, DTOs, and Service logic.
* **Infrastructure:** Database context and Repository implementations.
* **API:** Controllers and Middleware configuration.

## 🛠️ Setup Instructions
1. Clone the repository.
2. Update `appsettings.json` with your PostgreSQL connection string.
3. Run `dotnet ef database update` to apply migrations.
4. Press `F5` in Visual Studio to run the project and view **Swagger**.

## 🌐 API Endpoints
* `GET /api/Portfolio` - Fetch all projects.
* `POST /api/Portfolio/add-project` - Add a new project (Admin only).
* `POST /api/Contact` - Submit contact form messages.