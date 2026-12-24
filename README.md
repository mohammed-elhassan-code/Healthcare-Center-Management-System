# ClinicFlow - Healthcare Scheduling & Billing System

A clean, modular **.NET 11 Backend API** for managing health centers, clinics, doctors, patient appointments, and automated billing.

## Architecture & Tech Stack
- **Framework:** .NET 11 Web API
- **Architecture:** Clean Architecture & DDD Principles
- **Patterns:** CQRS with MediatR
- **Database:** PostgreSQL 17 + Entity Framework Core (UTC DateTime handling)
- **Security:** ASP.NET Core Identity + JWT Bearer Authentication (Role-based: `Admin`, `Receptionist`, `Doctor`)
- **API Documentation:** OpenAPI + Scalar UI
- **DevOps:** Docker, Docker Compose & GitHub Actions CI

## Quick Start with Docker

1. Clone the repository:
   ```bash
   git clone https://github.com/mohammed-elhassan-code/Healthcare-Center-Management-System
   cd Healthcare-Center-Management-System
