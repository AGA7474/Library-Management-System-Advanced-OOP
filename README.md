# Library Management System (Advanced OOP) — Ahmed Gamal

A C# console application that manages a small library: two roles (librarian and library user), one shared book store, borrowing, returning, and lookups with LINQ. I built it to practise the parts of OOP that only show up once more than one class needs the same data.

- Portfolio: https://aga7474.github.io/
- LinkedIn: https://www.linkedin.com/in/ahmed-swe

## What it does

- **Librarian**: add a book (title, author, price, year), remove a book by ID or by title, list the books that are available.
- **Library user**: list available books, borrow a book by ID, return a book from their own borrowed list, see their borrowed books with their IDs, prices and the count.
- **One shared store**: `Library` is a singleton (private constructor plus `GetObject()`), so both menus work on the same book list.
- **One record of every loan**: `Library` keeps a `Dictionary<int, LibraryUser>` of book ID to borrower. `Book.IsBorrowed` asks the library and `LibraryUser.UserBorrowedBooks` is a query over that same dictionary, so a book cannot be borrowed, returned and removed into an inconsistent state.
- **LINQ** for the lookups: `FirstOrDefault` by ID, `Where`/`Any` for availability and for the copies of a title, `StringComparison.OrdinalIgnoreCase` when matching a title.
- **Encapsulated IDs**: `Book.Id` has a private setter and is assigned from a static counter in the constructor, so IDs cannot be set from outside.
- **Checked input**: every prompt checks its parse result and re-asks instead of carrying on with a default. `Add` rejects an empty title or author, a price that is not a number or is negative, and a year that is not a number or is outside 1450 to the current year + 1.
- **Refused operations**: a book that is on loan cannot be removed by ID or by title, a book that is already borrowed cannot be borrowed again, and a return is refused when the book is not on loan or was borrowed by another user.
- **Duplicate titles**: removing by title removes every copy that is available, says how many were removed, and says how many were kept because they are on loan.
- **Closed input**: the end of the input (Ctrl+D, or a pipe that runs out) exits the program instead of looping on `Console.ReadLine()` returning `null`.

## Tech

- C# / .NET 8 (`net8.0`), console application
- No external packages

## Project structure

```
LibrarySystem/
  Program.cs       menus and the role loop
  User.cs          base class (Display)
  Librarian.cs     Add, Remove
  LibraryUser.cs   BorrowBook, ReturnBook, DisplayBorrowedBooks
  Library.cs       singleton, the book list and the loan record, LINQ operations
  Book.cs          data model with a static ID counter
```

## How to run

Requirements: the .NET 8 SDK.

```bash
git clone https://github.com/AGA7474/Library-Management-System-Advanced-OOP.git
cd Library-Management-System-Advanced-OOP
dotnet run --project LibrarySystem
```

Or open `LibrarySystem.sln` in Visual Studio and press F5.

The menu asks for a role (1 = librarian, 2 = regular user) and then for an operation number; anything that is not a number is rejected and asked again. The librarian menu is Add Book, Remove Book, Display Books, Back, Exit. The user menu is Display Books, Borrow Book, Return Book, Display Borrowed Books, Back, Exit.

## Current limitations

Being straight about these, because they are the interesting part of the project:

- The book list and the loan record live in memory for the life of the process; nothing is saved to disk.
- The console session has one regular user, so two people cannot borrow in the same run. `Library.Return` still checks the borrower before it accepts a return.
- `Display` lists only the books that are not borrowed. When every book is on loan it says so instead of printing an empty list.
