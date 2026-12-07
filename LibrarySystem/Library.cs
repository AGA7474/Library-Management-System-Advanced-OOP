using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem
{
    internal class Library
    {
        List<Book> Books = new List<Book>();

        // The one record of who holds what: book ID -> the user who borrowed it.
        // Book.IsBorrowed and LibraryUser.UserBorrowedBooks both read from here.
        Dictionary<int, LibraryUser> Loans = new Dictionary<int, LibraryUser>();

        static private Library lib = new Library();

        private Library() {


        }

        public static Library GetObject()
        {
            return lib;
        }
        public void Add(Book book)
        {
                Books.Add(book);
                Console.WriteLine("The Book Added successfully ");

        }
        public void Remove(int id) {


            if (id <= 0)
            {
                Console.WriteLine("Invalid ID");
                return;
            }
            Book? book = Books.FirstOrDefault(x => x.Id == id);
            if (book == null)
            {
                Console.WriteLine("The Book is not in the Library.");
                return;
            }

            if (book.IsBorrowed)
            {
                Console.WriteLine($"\"{book.Title}\" is on loan and cannot be removed.");
                return;
            }

            Books.Remove(book);
            Console.WriteLine("The book Removed successfully ");

        }


        #region RemoveByTitle
        public void Remove(string title)
        {

            List<Book> matches = Books.Where(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase)).ToList();

            if (matches.Count == 0)
            {
                Console.WriteLine("The Book is not in the Library.");
                return;
            }

            List<Book> removable = matches.Where(b => !b.IsBorrowed).ToList();

            if (removable.Count == 0)
            {
                Console.WriteLine($"All copies of \"{title}\" are on loan and cannot be removed.");
                return;
            }

            foreach (Book book in removable)
            {
                Books.Remove(book);
            }

            if (removable.Count == 1)
            {
                Console.WriteLine($"\"{title}\" removed successfully ");
            }
            else
            {
                Console.WriteLine($"{removable.Count} copies of \"{title}\" removed successfully ");
            }

            if (removable.Count < matches.Count)
            {
                Console.WriteLine($"{matches.Count - removable.Count} copy(s) are on loan and were kept.");
            }

        }


        #endregion




        public  void Display()
        {

            var availableBooks = Books.Where(b => !b.IsBorrowed).ToList();

            if (availableBooks.Count == 0)
            {
                Console.WriteLine(Books.Any() ? "All books are currently borrowed." : "Library is empty.");
                return;
            }

            foreach (var book in availableBooks)
            {
                Console.WriteLine($"ID: {book.Id} | Title: {book.Title} | Author: {book.Author}");
            }


        }


        public Book? LendingBooks(LibraryUser borrower)
        {

            if (!Books.Any(b => !b.IsBorrowed))
            {
                Console.WriteLine("Sorry, no books available for borrowing right now.");
                return null;
            }

            lib.Display();

                Console.WriteLine("Please enter the ID of the book you want to borrow : ");

                string? input = Console.ReadLine();
                if (input == null) return null;

                int id = 0;
                while (!int.TryParse(input, out id) || id <= 0)
                {
                    Console.WriteLine("Please enter a valid ID : ");
                    input = Console.ReadLine();
                    if (input == null) return null;
                }

                Book? book = lib.Search(id);
                if (book == null)
                {
                    Console.WriteLine("There is no book with that ID in the Library.");
                    return null;
                }

                if (book.IsBorrowed)
                {
                    Console.WriteLine($"\"{book.Title}\" is not available, it is already borrowed.");
                    return null;
                }

                Loans.Add(book.Id, borrower);
                return book;

        }


        public bool Return(int id, LibraryUser borrower)
        {
            Book? book = Search(id);

            if (book == null)
            {
                Console.WriteLine("There is no book with that ID in the Library.");
                return false;
            }

            if (!book.IsBorrowed)
            {
                Console.WriteLine($"\"{book.Title}\" is not on loan.");
                return false;
            }

            LibraryUser? holder;
            if (!Loans.TryGetValue(id, out holder) || holder != borrower)
            {
                Console.WriteLine($"\"{book.Title}\" was borrowed by another user, you can only return a book you borrowed.");
                return false;
            }

            Loans.Remove(id);
            Console.WriteLine($"\"{book.Title}\" returned successfully ");
            return true;
        }


        public bool IsOnLoan(Book book)
        {
            return Loans.ContainsKey(book.Id);
        }


        public List<Book> BorrowedBy(LibraryUser borrower)
        {
            return Books.Where(b => Loans.TryGetValue(b.Id, out LibraryUser? holder) && holder == borrower).ToList();
        }


        public Book? Search(int id) {

            return Books.FirstOrDefault(b => b.Id == id);
        }



    }
}
