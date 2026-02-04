# 🎓 Student Management System

A web-based **Student Management System** developed using **ASP.NET Core MVC** to efficiently manage academic records through **role-based access control** and modern web technologies.

This project was developed as a **Semester Project** for the **Web Technologies** course.

---

## 📌 Project Overview

The Student Management System is designed to streamline academic data management by separating responsibilities between **Admin** and **Student** roles using **policy-based authentication and authorization**.

The system emphasizes:
- Clean separation of concerns
- Asynchronous data handling
- Real-time updates
- Modular and responsive UI

---

## 👥 User Roles & Features

### 🔹 Admin Role

The **Admin** has full control over academic data and system management.

**Key functionalities:**
- ✅ Add, update, and delete student records (CRUD operations)
- 📊 Analytics dashboard showing **students per department**
  - Interactive graphs using **Chart.js**
  - Data fetched asynchronously via **AJAX**
- 📚 Assign courses to students
  - Filtered by department and batch year
  - Courses dynamically fetched from the database using AJAX
- 📂 Upload student marks via **CSV files**
  - CSV parsing and validation
  - Secure storage of marks in the database
  - Reduces manual data entry and improves efficiency

---

### 🔹 Student Role

The **Student** role focuses on information access and real-time updates.

**Key functionalities:**
- 📖 View enrolled courses
  - Rendered using **ViewComponents**
  - Updated in real time via **SignalR**
- 🎯 View completed courses and grades
  - Custom grade calculation logic
  - Data displayed using **partial views**
- ⚡ Real-time dashboard updates without page reloads

---

## 🛠 Technical Highlights

- **ASP.NET Core MVC**
- **Entity Framework Core & Dapper** with async programming
- **Policy-Based Authentication & Authorization**
- **AJAX** for asynchronous operations
- **Chart.js** for data visualization
- **SignalR** for real-time updates
- **CSV File Upload & Parsing**
- **Partial Views & ViewComponents** for modular UI
- **IIS Local Deployment**

---

## 🧱 System Architecture

- MVC-based layered architecture
- Role-based authorization using policies
- Asynchronous server-client communication
- Real-time event-driven updates using SignalR
- Modular UI components for maintainability

---

## 🎓 Academic Details

- **Course:** Web Technologies  
- **Project Type:** Semester Project  
- **Student:** Ahmad Bilal  

---

## ✅ Conclusion

This project demonstrates the application of **modern web development practices**, including real-time communication, asynchronous data handling, clean architecture, and effective data visualization.

The system improves academic data management, reduces administrative workload, and enhances the student experience through **real-time, personalized dashboards**.

---

## 📬 Contact

- **Email:** ahbilal220@gmail.com
- **Location:** Lahore, Pakistan
