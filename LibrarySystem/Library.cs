using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem
{
    internal class Library
    {
       List<Book> Books=new List<Book>();
        List<Book> BorrowedBooks= new List<Book>();
        static private Library lib=new Library();
      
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
            Book book = Books.FirstOrDefault(x => x.Id == id);
           if (book != null)
            {
                Books.Remove(book);
                Console.WriteLine("The book Removed successfully ");
            }

            else
            {
                Console.WriteLine("The Book is not in the Library.");
            }

        }


        #region RemoveByTitle
        public void Remove(string title)
        {


          // Book book=Books.FirstOrDefault(x => x.Title.ToLower() == title.ToLower());
             Book book = Books.FirstOrDefault(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
            //both the same
            if (book != null)
            {
                Books.Remove(book);
                Console.WriteLine("The book Removed successfully ");
            }


            else
            {


                Console.WriteLine("The Book is not in the Library.");
            }



        }


        #endregion




        public  void Display()
        {

            if (!Books.Any())
            {
                Console.WriteLine("Library is empty.");
                return;
            }
          


            var availableBooks = Books.Where(b => !b.IsBorrowed).ToList();
            if (availableBooks.Count == 0)
            {
                Console.WriteLine("All books are currently borrowed.");
                return;
            }

            foreach (var book in availableBooks)
            {
                Console.WriteLine($"ID: {book.Id} | Title: {book.Title} | Author: {book.Author}");
            }

            
        }


        public Book LendingBooks()
        {

            if (!Books.Any(b => !b.IsBorrowed))
            {
                Console.WriteLine("Sorry, no books available for borrowing right now.");
                return null;
            }

            lib.Display();

                Console.WriteLine("Please enter the ID of the book you want to borrowe");

                int.TryParse(Console.ReadLine(), out int id);

                Book book = lib.Search(id);
                if (book != null && !book.IsBorrowed)
                {
                    BorrowedBooks.Add(book);

                    book.IsBorrowed= true;
                   
                    return book;
                }
                else
                {
                    Console.WriteLine("Invalid ID ! ");
                    return null;
                }
            
           

            
        }
        public bool ReturnBook(Book book)
        {
            if (book == null || !BorrowedBooks.Remove(book))
            {
                Console.WriteLine("This book was not borrowed from the Library.");
                return false;
            }

            book.IsBorrowed = false;
            Console.WriteLine("The book returned successfully ");
            return true;
        }

        public Book Search(int id) {

            return Books.FirstOrDefault(b => b.Id == id);
        }

         public Book Search(string title) {

            return Books.FirstOrDefault(x => x.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
        }



    }
}
