using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem
{
    internal class LibraryUser:User
    {
        public LibraryCard Card;
        public List<Book>UserBorrowedBooks=new List<Book>();
        Library lib = Library.GetObject();
        public void BorrowBook()
        {

           Book book= lib.LendingBooks();
            if (book != null)
            {
                UserBorrowedBooks.Add(book);
                Console.WriteLine("Now your Borrowed Books is\n");
                DisplayBorrowedBooks();
            }
        }
        public void ReturnBook()
        {
            if (UserBorrowedBooks.Count == 0)
            {
                Console.WriteLine("You not borrowed any books yet!");
                return;
            }

            DisplayBorrowedBooks();
            Console.WriteLine("Please enter the ID of the book you want to return");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID ! ");
                return;
            }

            Book book = UserBorrowedBooks.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                Console.WriteLine("You did not borrow a book with this ID.");
                return;
            }

            if (lib.ReturnBook(book))
            {
                UserBorrowedBooks.Remove(book);
            }
        }
        public void DisplayBorrowedBooks()
        {
            if(UserBorrowedBooks.Count>0)
            {
                Console.WriteLine("Your Borrowed Books is \n");
                Console.WriteLine($"count : {UserBorrowedBooks.Count}");
                foreach (Book b in UserBorrowedBooks)
                {
                    Console.WriteLine($"Title : {b.Title}\tPrice : {b.Price}");
                }
            }
            else
            {
                Console.WriteLine("You not borrowed any books yet!");
            }
        }
    }
}
