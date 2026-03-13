# 🏥 Hospital Management System

A complete Full Stack Hospital Management System built with **Angular**, **ASP.NET Core Web API (.NET 8)**, and **MySQL**.

## 🎯 Features

- ✅ **JWT Authentication** — Secure login with role-based access
- ✅ **Admin Dashboard** — Real-time analytics with summary cards
- ✅ **Patient Management** — Full CRUD operations
- ✅ **Doctor Management** — With specialization filtering
- ✅ **Appointment Scheduling** — Book, view, and cancel appointments
- ✅ **Medical Records** — Track diagnoses, treatments, and prescriptions
- ✅ **Billing System** — Generate bills, track payments
- ✅ **Dark/Light Mode** — Toggle themes with one click
- ✅ **Swagger API Documentation** — Test all APIs in the browser
- ✅ **Responsive UI** — Works on desktop, tablet, and mobile
- ✅ **CI/CD Pipeline** — GitLab CI/CD configuration included

## 📁 Project Structure

```
hospitalmanagementsystem/
├── database/
│   └── HospitalDB.sql              # MySQL database script
├── backend/
│   └── HospitalManagement.API/
│       ├── Controllers/             # API controllers
│       ├── Models/                  # Entity models
│       ├── DTOs/                    # Data transfer objects
│       ├── Services/                # Business logic
│       ├── Repositories/            # Data access layer
│       ├── Data/                    # DbContext
│       ├── Program.cs               # App configuration
│       └── appsettings.json         # Settings
├── frontend/
│   └── hospital-management-ui/
│       └── src/
│           └── app/
│               ├── components/      # Angular components
│               ├── services/        # API & theme services
│               ├── guards/          # Auth guard
│               ├── interceptors/    # JWT interceptor
│               └── models/          # TypeScript interfaces
├── .gitlab-ci.yml                   # CI/CD pipeline
└── README.md
```

## 🚀 How to Run Locally

### Prerequisites

- **Node.js** 18+ and npm
- **.NET 8 SDK**
- **MySQL Server** (8.0+)
- **Angular CLI** (`npm install -g @angular/cli`)

### Step 1: Setup Database

1. Open MySQL Workbench or command line
2. Run the SQL script:

```sql
source database/HospitalDB.sql
```

This creates the `HospitalDB` database with all tables and seed data.

### Step 2: Configure Backend

1. Navigate to the backend folder:

```bash
cd backend/HospitalManagement.API
```

2. Update `appsettings.json` with your MySQL credentials:

```json
"ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=HospitalDB;User=root;Password=YOUR_PASSWORD;"
}
```

3. Run the backend:

```bash
dotnet run
```

The API will start on `http://localhost:5000`

### Step 3: Access Swagger

Open your browser and go to:

```
http://localhost:5000/swagger
```

You can test all APIs here. Use the **Authorize** button to add JWT tokens.

### Step 4: Run Frontend

1. Navigate to the frontend folder:

```bash
cd frontend/hospital-management-ui
```

2. Install dependencies:

```bash
npm install
```

3. Start the dev server:

```bash
ng serve
```

4. Open browser at `http://localhost:4200`

### Default Login Credentials

| Username | Password    | Role  |
|----------|-------------|-------|
| admin    | Admin@123   | Admin |
| staff1   | Admin@123   | Staff |

## 🔌 API Endpoints

### Authentication
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/login` | Login with credentials |

### Patients
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/patients` | Get all patients |
| GET | `/api/patients/{id}` | Get patient by ID |
| POST | `/api/patients` | Create patient |
| PUT | `/api/patients/{id}` | Update patient |
| DELETE | `/api/patients/{id}` | Delete patient |

### Doctors
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/doctors` | Get all doctors |
| GET | `/api/doctors/{id}` | Get doctor by ID |
| GET | `/api/doctors/specialization/{id}` | Get by specialization |
| GET | `/api/doctors/specializations` | Get all specializations |
| POST | `/api/doctors` | Add doctor |
| PUT | `/api/doctors/{id}` | Update doctor |
| DELETE | `/api/doctors/{id}` | Delete doctor |

### Appointments
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/appointments` | Get all appointments |
| GET | `/api/appointments/doctor/{id}` | By doctor |
| GET | `/api/appointments/patient/{id}` | By patient |
| POST | `/api/appointments` | Book appointment |
| PUT | `/api/appointments/{id}/cancel` | Cancel appointment |

### Medical Records
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/medicalrecords` | Get all records |
| GET | `/api/medicalrecords/patient/{id}` | By patient |
| POST | `/api/medicalrecords` | Add record |

### Billing
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/bills` | Get all bills |
| POST | `/api/bills` | Generate bill |
| PUT | `/api/bills/{id}/status` | Update payment status |

### Dashboard
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/dashboard` | Get summary statistics |

## 🛠️ Tech Stack

| Layer | Technology |
|-------|------------|
| Frontend | Angular 19, TypeScript, CSS |
| Backend | ASP.NET Core 8, C# |
| Database | MySQL 8.0 |
| ORM | Entity Framework Core (Pomelo) |
| Auth | JWT (JSON Web Token) |
| API Docs | Swagger / OpenAPI |
| CI/CD | GitLab CI/CD |

## 🎨 UI Features

- 🌙 **Dark Mode** (default) — Premium dark theme
- ☀️ **Light Mode** — Clean light theme
- 📊 **Dashboard Analytics** — Summary cards with animations
- 📱 **Responsive Design** — Works on all screen sizes
- 🔍 **Search & Filter** — Real-time search on all pages
- 📝 **Modal Forms** — Smooth form interactions
- 🎭 **Micro-animations** — Hover effects, transitions, slides

## 📄 License

This project is for educational purposes.
