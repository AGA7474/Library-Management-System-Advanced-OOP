# Library Management System (Advanced OOP) — Ahmed Gamal

A C# console application that manages a small library: two roles (librarian and library user), one shared book store, borrowing, and searching with LINQ. I built it to practise the parts of OOP that only show up once more than one class needs the same data.

- Portfolio: https://aga7474.github.io/
- LinkedIn: https://www.linkedin.com/in/ahmed-swe

## What it does

- **Librarian**: add a book (title, author, price, year), remove a book by ID or by title, list the books that are available.
- **Library user**: list available books, borrow a book by ID, see their borrowed books and the count.
- **One shared store**: `Library` is a singleton (private constructor plus `GetObject()`), so both menus work on the same book list.
- **LINQ** for the lookups: `FirstOrDefault` by ID, `FirstOrDefault` with `StringComparison.OrdinalIgnoreCase` by title, `Any`/`Where` for availability.
- **Encapsulated IDs**: `Book.Id` has a private setter and is assigned from a static counter in the constructor, so IDs cannot be set from outside.
- **Crash-resistant input**: `int.TryParse` / `double.TryParse` on every numeric prompt.

## Tech

- C# / .NET 8 (`net8.0`), console application
- No external packages

## Project structure

```
LibrarySystem/
  Program.cs       menus and the role loop
  User.cs          base class (Name, Display)
  Librarian.cs     Add, Remove
  LibraryUser.cs   BorrowBook, DisplayBorrowedBooks
  Library.cs       singleton, the book lists, LINQ operations
  Book.cs          data model with a static ID counter
  LibraryCard.cs   card number
```

## How to run

Requirements: the .NET 8 SDK.

```bash
git clone https://github.com/AGA7474/Library-Management-System-Advanced-OOP.git
cd Library-Management-System-Advanced-OOP
dotnet run --project LibrarySystem
```

Or open `LibrarySystem.sln` in Visual Studio and press F5.

The menu asks for a role (1 = librarian, 2 = regular user) and then for an operation number.

## Current limitations

Being straight about these, because they are the interesting part of the project:

- There is no return-book operation, so once a book is borrowed `IsBorrowed` stays true until the app restarts.
- The book list lives in memory for the life of the process; nothing is saved to disk.
- `Display()` prints only books that are not borrowed, so a library where everything is on loan looks empty.
- Typing a non-number at the role prompt leaves the role unset and the menu repeats; the numeric prompts inside each menu do check their parse result.
