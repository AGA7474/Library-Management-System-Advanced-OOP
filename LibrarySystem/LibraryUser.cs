using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem
{
    internal class LibraryUser:User
    {
        Library lib = Library.GetObject();

        public List<Book> UserBorrowedBooks
        {
            get { return lib.BorrowedBy(this); }
        }

        public void BorrowBook()
        {

           Book? book= lib.LendingBooks(this);
            if (book != null)
            {
                Console.WriteLine("Now your Borrowed Books is\n");
                DisplayBorrowedBooks();
            }
        }

        public void ReturnBook()
        {
            List<Book> borrowed = UserBorrowedBooks;

            if (borrowed.Count == 0)
            {
                Console.WriteLine("You have not borrowed any books yet!");
                return;
            }

            Console.WriteLine("Your Borrowed Books is \n");
            foreach (Book b in borrowed)
            {
                Console.WriteLine($"ID : {b.Id}\tTitle : {b.Title}\tPrice : {b.Price}");
            }

            Console.WriteLine("\nPlease enter the ID of the book you want to return : ");

            string? input = Console.ReadLine();
            if (input == null) return;

            int id = 0;
            while (!int.TryParse(input, out id) || id <= 0)
            {
                Console.WriteLine("Please enter a valid ID : ");
                input = Console.ReadLine();
                if (input == null) return;
            }

            lib.Return(id, this);
        }

        public void DisplayBorrowedBooks()
        {
            List<Book> borrowed = UserBorrowedBooks;

            if(borrowed.Count>0)
            {
                Console.WriteLine("Your Borrowed Books is \n");
                Console.WriteLine($"count : {borrowed.Count}");
                foreach (Book b in borrowed)
                {
                    Console.WriteLine($"ID : {b.Id}\tTitle : {b.Title}\tPrice : {b.Price}");
                }
            }
            else
            {
                Console.WriteLine("You have not borrowed any books yet!");
            }
        }
    }
}
