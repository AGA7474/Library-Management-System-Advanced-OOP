# 📚 Advanced Library Management System

A refined C# Console Application designed to manage library operations with a focus on clean code, advanced logic, and efficient data handling. This project demonstrates the evolution from basic coding to professional software engineering.

## 🚀 Key Technical Features
* **Singleton Design Pattern**: Implemented in the `Library` class to ensure a unified data store across different user sessions.
* **LINQ Integration**: Used for high-performance searching, filtering available books, and managing inventory with single-line queries.
* **State Management**: Persists user data and library state throughout the application lifecycle by optimizing object instantiation in the main loop.
* **Advanced OOP**: 
    * **Inheritance**: Base `User` class extended by `Librarian` and `LibraryUser`.
    * **Encapsulation**: Secured `StaticID` and book properties to maintain data integrity.
    * **Polymorphism**: Method overloading for flexible book searching and removal (By ID or Title).

## 🛠️ Functional Highlights
* **Dual-Role System**: Distinct interfaces and operations for Librarians and Regular Users.
* **Smart Borrowing Logic**: Real-time availability tracking using the `IsBorrowed` flag.
* **Robust Input Handling**: Implemented `int.TryParse` across the system to ensure a crash-free user experience.

## 📂 Project Structure
* `Book.cs`: The core data model with private encapsulation.
* `Library.cs`: The engine of the system, handling LINQ-based operations.
* `Librarian.cs`: Handles administrative tasks like adding/removing books.
* `LibraryUser.cs`: Manages personal borrowing lists and card info.

## 🔧 Installation & Usage
1. Clone the repository.
2. Open the solution in **Visual Studio**.
3. Run the project (F5).
4. Toggle between Librarian and User roles to explore full functionality.

---
**Refactored and Improved with ❤️ by a C# Developer.**