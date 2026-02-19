using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem
{
    internal class Librarian:User
    {
        public int EmployeeNumber;
        Library lib = Library.GetObject();
        public void Add()
        {
            Console.WriteLine("Please Enter the Book Info ");
            Console.WriteLine("Title : ");string title=Console.ReadLine();
            Console.WriteLine("Author : ");string author=Console.ReadLine();
            Console.WriteLine("Price : "); double.TryParse(Console.ReadLine(), out double price);
            Console.WriteLine("Year : ");int.TryParse(Console.ReadLine(), out int year);

            
            Book book = new Book()
            {
                Title = title,
                Author = author,
                Price = price,
                Year = year

            };
            
            lib.Add(book);
        }

        public void Remove()
        {
            Console.WriteLine("You want to remove by ID or Title ?\n1- ID\n2- Title");
            
            int.TryParse(Console.ReadLine(), out int option);
            if (option == 1)
            {
                Console.WriteLine("Please enter the ID of the Book to remove:");
               
                int.TryParse(Console.ReadLine(), out int id);
               lib.Remove(id);
            }
            else if (option == 2)
            {
                Console.WriteLine("Please enter the Title of the Book to remove:");
                string title=Console.ReadLine();
               
                lib.Remove(title);
            }
            else
            {
                Console.WriteLine("Invalid option");
            }
           
        }
    }
}
