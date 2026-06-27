# PlanMyTrip
### Full-Stack Travel Planning and Itinerary Management Web Application

PlanMyTrip is a web application built to centralize travel organization, allowing users to plan itineraries, manage flight details, and track trip expenses within a single platform. The application replaces scattered spreadsheets and notes with a structured dashboard tailored for individual trip management.

This project was engineered and developed individually as a core software development assignment.

---

## Tech Stack

* **Frontend:** ASP.NET Core Razor Pages, HTML, CSS, JavaScript, Bootstrap
* **Backend:** .NET (C#) using a decoupled 4-layer architecture
* **Data Access & ORM:** ADO.NET (Microsoft.Data.SqlClient), Repository Pattern
* **Database:** Microsoft SQL Server
* **Testing:** xUnit (using Test Doubles / Fake Repositories)

---

## Architecture

The application is structured using a traditional 4-layer architecture to isolate core business rules from database access and the user interface:

1. **Presentation Layer:** Handles user interaction, rendering views for authentication, trip dashboards, and expense logs through C# Razor Pages and Bootstrap.
2. **Business Layer:** Orchestrates the system's application logic and workflows through dedicated services, including AuthService, TripService, and ExpenseService.
3. **Domain Layer:** Defines the core data models (User, Trip, Expense, Activity) and shared interfaces utilized across all architectural boundaries.
4. **Data Access Layer (DAL):** Manages data persistence and secure SQL Server interaction using ADO.NET and data repositories.

---

## Key Features

* **User Authentication:** Secure user registration and login management.
* **Trip Dashboard:** Centralized view to create, view, edit, or delete personal travel plans.
* **Itinerary & Activity Management:** Detailed day-by-day activity tracking and destination scheduling.
* **Flight Tracking:** Integrated flight registration and management associated with specific trips.
* **Expense Tracking:** Expense logging by category (Food, Hotel, Transport) with automated cost calculation and summary visualizations.

---

## Quality Assurance & Testing

The project implements a thorough backend validation strategy focused on the Business Logic Layer (BLL). Using xUnit, a suite of 20 automated unit tests was developed to verify both normal operations and edge cases across critical services:

* **AuthService Tests:** Validates registration workflows, duplicate email prevention, and case-sensitive login constraints.
* **TripService Tests:** Ensures consistent handling of trip data and validation rules.
* **ExpenseService Tests:** Verifies proper cost accumulation, category filtering, and exception handling for missing data dependencies.

Dependencies were isolated using custom Test Doubles (Fake Repositories) to simulate Data Access Layer actions, ensuring fast and reliable test execution independent of a live database environment.

---

## Project Management & Version Control

Development followed an iterative lifecycle process, prioritizing core functional requirements through MoSCoW methodology. Version control was structured entirely around GitLab, utilizing a branch-per-feature strategy and merge requests to maintain an organized codebase and track progress methodically across development iterations.
