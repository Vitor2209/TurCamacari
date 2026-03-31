# 🌴 TurCamaçari - Tourism Platform

This project is a tourism platform focused on showcasing beaches, routes, and local attractions in Camaçari, Brazil.

## ⚠️ Disclaimer

The **frontend and overall design were not developed by me**.
My contribution to this project was focused on:

👉 Building and integrating the **backend (API)**
👉 Connecting the frontend with a real database
👉 Implementing authentication and data handling

---

## 🚀 My Contribution (Backend)

I developed a complete backend system using:

* Node.js + Express
* Prisma ORM
* PostgreSQL (Neon)

### Features implemented:

* 🔐 User registration (`/auth/register`)
* 🔑 User login with JWT (`/auth/login`)
* 📩 Contact form API (`/contact`)
* 🔒 Password hashing (bcrypt)
* 🧠 Database modeling with Prisma
* 🔗 Full integration with ASP.NET frontend

---

## 🧱 Tech Stack

### Frontend

* ASP.NET Core (Razor Pages / MVC)
* Bootstrap

### Backend (Developed by me)

* Node.js
* Express
* Prisma
* PostgreSQL

### Authentication

* JWT (JSON Web Token)
* Bcrypt

---

## ⚙️ How to Run the Project

### 1. Backend

```bash
cd backend
npm install
```

Create a `.env` file:

```env
DATABASE_URL=your_database_url_here
JWT_SECRET=your_secret_here
```

Run:

```bash
node server.js
```

Backend runs on:

```text
http://localhost:3000
```

---

### 2. Frontend

```bash
dotnet run
```

Then open:

```text
http://localhost:5261
```

---

## 🔗 API Endpoints

| Method | Endpoint       | Description          |
| ------ | -------------- | -------------------- |
| POST   | /auth/register | Create user          |
| POST   | /auth/login    | Login user           |
| POST   | /contact       | Send contact message |

---

## 🧪 Features

* User authentication system
* Contact form with database persistence
* Full frontend-backend integration
* Real database connection (PostgreSQL)

---

## 📌 Notes

* Both frontend and backend must run simultaneously
* The frontend communicates with the backend via HTTP requests
* Database connection is required (Neon or local PostgreSQL)

---

## 👨‍💻 Author (Backend)

Backend developed and integrated by:

**Vitor Dutra Melo**

---

## 📈 Future Improvements

* Protected routes (authentication middleware)
* User dashboard
* Admin panel
* File uploads
* Deployment (Render / Vercel)

---

## 💡 Final Note

This project demonstrates my ability to:

* Build and structure a backend API
* Integrate with an existing frontend
* Work with real-world authentication and databases
* Debug and solve integration issues

---
