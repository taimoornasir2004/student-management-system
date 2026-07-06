# Student Management System

A desktop application built in C# using Windows Forms for managing students, courses, and enrollments, with a centralized dashboard for navigation and SQL Server stored procedures for data operations.

## 🎮 Features

### 🏠 Dashboard
- Central navigation hub with quick access to Student, Course, and Enrollment modules

### 🎓 Student Module
- Add new student records (Student ID, Name, Age)
- View all students with automatic enrollment date tracking

### 📚 Course Module
- Add new course records (Course ID, Course Name, Credits)
- View all available courses in a data grid

### 📝 Enrollment Module
- Enroll students into courses via dropdown selection (Student ID, Course ID)
- Set enrollment date via date picker
- View complete enrollment history with linked student names and course names (via SQL joins)

## 🛠️ Tech Stack

- **Language:** C#
- **Framework:** .NET (Windows Forms)
- **Database:** Microsoft SQL Server (with stored procedures for data operations)
- **IDE:** Visual Studio

## 🗄️ Database Design

- **Student** — StudentID (PK), Name, Age, EnrollmentDate
- **Course** — CourseID (PK), CourseName, Credits
- **Enrollment** — EnrollmentID (PK), StudentID (FK), CourseID (FK), EnrollmentDate

Uses stored procedures (`InsertStudent`, `InsertCourse`, `InsertEnrollment`, `GetEnrollmentDetails`, `GetStudentIDs`, `GetCourseIDs`) for database interactions.

## ⚙️ How to Run

1. Clone the repository
2. Set up a SQL Server database named `relationaldbms` with `Student`, `Course`, and `Enrollment` tables, along with the required stored procedures (`InsertStudent`, `InsertCourse`, `InsertEnrollment`, `GetEnrollmentDetails`, `GetStudentIDs`, `GetCourseIDs`)
3. Update the connection string in the project config to match your SQL Server instance
4. Open the `.sln` file in Visual Studio
5. Build and run the project (F5)

## 🎓 About

Developed as a C# Windows Forms project to practice relational database design, stored procedures, and multi-form data operations across linked entities, University of Engineering and Technology (UET), Lahore — Faisalabad Campus.
