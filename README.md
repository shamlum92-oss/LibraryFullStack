# LibraryFullStack

A full-stack library management application built with an **ASP.NET Core (.NET 10) Minimal API** backend and a **Blazor WebAssembly** frontend.

## Architecture

- **`LibraryApi`** (`http://localhost:5129`) — ASP.NET Core Minimal API serving REST endpoints (`GET /api/books`, `GET /api/books/{id}`, `POST /api/books`, `DELETE /api/books/{id}`) with CORS configured for browser clients.
- **`LibraryClient`** (`http://localhost:5117`) — Blazor WebAssembly single-page application communicating with `LibraryApi` via `HttpClient` and a typed `BookApiService`.

## Features

- View the catalog of library books (`Title`, `Author`, `ISBN`, `Published Year`, `Availability`)
- Add new books with client-side data annotation validation
- Delete books with live UI updates

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/)

## Getting Started

1. **Clone the repository:**
   ```bash
   git clone [https://github.com/shamlum92-oss/LibraryFullStack.git](https://github.com/shamlum92-oss/LibraryFullStack.git)
   cd LibraryFullStack
