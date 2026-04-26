# Pondara

A modern, cross-platform health and nutrition tracker built with .NET 8, MAUI, and Blazor.

**Note: This project is a Work in Progress.** I am actively refining the UI/UX and expanding the feature set for both mobile and web platforms.

## 🚀 The Story
I built Pondara because I couldn't find a free, consolidated tool that met my specific needs while losing weight with a GLP-1. Most apps paywall essential metrics or split tracking into multiple different platforms. 

Pondara allows me to track **Calories, Fiber, and Protein** alongside my **Weight** and **Injection History**—all in one place, for free. I use this app personally on my Android device to manage my health journey.

## 🏗️ Architecture
One of the core strengths of this project is its **Clean Architecture** approach. By leveraging a Shared Class Library, I’ve maximized code reusability across different platforms:

*   **Pondara.Shared:** Contains all business logic, Entity Framework Core models, services, and shared Razor components.
*   **Pondara (Mobile):** A .NET MAUI Blazor Hybrid app targeting Android and iOS.
*   **Pondara.Web:** A Blazor Web App (Interactive Server) providing a desktop-friendly dashboard.
*   **SQLite:** Local data storage using EF Core, ensuring data is accessible offline on mobile devices.

## 🛠️ Tech Stack
*   **.NET 8** (C# 12)
*   **MAUI & Blazor Hybrid** (Mobile)
*   **Blazor Web** (Web Frontend)
*   **Entity Framework Core** with SQLite
*   **Blazor Bootstrap** (UI Components)

## 📋 Current Features
- [x] **Daily Nutrition Tracking:** Log food intake with automatic calorie, fiber, and protein calculations.
- [x] **Goal Progress:** Real-time progress bars for nutritional goals.
- [x] **Health Logging:** Dedicated logs for weight and medication/injection history.
- [x] **Cross-Platform:** Shared logic running on both Android and Web.

## 🗺️ Roadmap (Work in Progress)
- [ ] **UI/UX Overhaul:** Moving from "functional" to "beautiful" with custom CSS and enhanced mobile-first layouts.
- [ ] **Onboarding Flow:** Initial setup for new users to calculate and save their personal health goals.
- [ ] **Smart Notifications:** Reminders to log daily meals and weekly weight/injections.
- [ ] **Data Visualization:** Charts to track weight loss and nutritional trends over time.

## 🛠️ Setup
1. Clone the repository.
2. Ensure you have the .NET 8 SDK and MAUI workloads installed.
3. **For Mobile:** Set `Pondara` as the startup project and run on an Android Emulator or physical device.
4. **For Web:** Set `Pondara.Web` as the startup project and run the `https` profile.
5. The SQLite database will be automatically created and migrated on first launch.

---
*Created by Noah — Driven by personal health goals and a passion for clean, functional code.*
