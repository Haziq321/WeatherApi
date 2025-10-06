# WeatherApp (ASP.NET Core MVC, .NET 8)

WeatherApp displays **current weather**, **5-day forecast**, and a **multi-city dashboard** using the **OpenWeather** API.  
Built with **Visual Studio 2022** and **ASP.NET Core MVC (.NET 8)**.

---

## Table of Contents
- [Features](#features)
- [Screenshots](#screenshots)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
- [Configuration (User Secrets)](#configuration-user-secrets)
- [How It Works](#how-it-works)
- [Error Handling (How to Demo)](#error-handling-how-to-demo)
- [Security Notes](#security-notes)
- [Assignment Mapping](#assignment-mapping)
- [Troubleshooting](#troubleshooting)
- [License](#license)

---

## Features
- **Home page** – brief introduction to the app.
- **About Us** – team members and project background.
- **Dashboard** – multi-city cards, auto refresh every 60s, partial rendering via AJAX.
- **Details** – input-based single-city search page.
- **No DB required** – cities are stored client-side in `localStorage`.
- **Typed HttpClient** via `IHttpClientFactory`.
- **Secure API key management** via **User Secrets** (no secrets in repo).

---


