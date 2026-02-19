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
