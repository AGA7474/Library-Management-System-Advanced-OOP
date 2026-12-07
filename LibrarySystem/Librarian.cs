using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem
{
    internal class Librarian:User
    {
        Library lib = Library.GetObject();
        public void Add()
        {
            Console.WriteLine("Please Enter the Book Info ");

            Console.WriteLine("Title : ");
            string? title = Console.ReadLine();
            while (title != null && string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Title cannot be empty. Please enter the Title : ");
                title = Console.ReadLine();
            }
            if (title == null) return;

            Console.WriteLine("Author : ");
            string? author = Console.ReadLine();
            while (author != null && string.IsNullOrWhiteSpace(author))
            {
                Console.WriteLine("Author cannot be empty. Please enter the Author : ");
                author = Console.ReadLine();
            }
            if (author == null) return;

            Console.WriteLine("Price : ");
            string? input = Console.ReadLine();
            if (input == null) return;

            double price = 0;
            while (!double.TryParse(input, out price) || price < 0)
            {
                Console.WriteLine("Please enter a valid price (a number, 0 or more) : ");
                input = Console.ReadLine();
                if (input == null) return;
            }

            Console.WriteLine("Year : ");
            input = Console.ReadLine();
            if (input == null) return;

            int year = 0;
            int latestYear = DateTime.Now.Year + 1;
            while (!int.TryParse(input, out year) || year < 1450 || year > latestYear)
            {
                Console.WriteLine($"Please enter a valid year (between 1450 and {latestYear}) : ");
                input = Console.ReadLine();
                if (input == null) return;
            }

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

            string? input = Console.ReadLine();
            if (input == null) return;

            int option = 0;
            while (!int.TryParse(input, out option) || (option != 1 && option != 2))
            {
                Console.WriteLine("Invalid option. Please enter 1 for ID or 2 for Title : ");
                input = Console.ReadLine();
                if (input == null) return;
            }

            if (option == 1)
            {
                Console.WriteLine("Please enter the ID of the Book to remove:");

                input = Console.ReadLine();
                if (input == null) return;

                int id = 0;
                while (!int.TryParse(input, out id) || id <= 0)
                {
                    Console.WriteLine("Please enter a valid ID : ");
                    input = Console.ReadLine();
                    if (input == null) return;
                }

                lib.Remove(id);
            }
            else
            {
                Console.WriteLine("Please enter the Title of the Book to remove:");

                string? title = Console.ReadLine();
                if (title == null) return;

                while (string.IsNullOrWhiteSpace(title))
                {
                    Console.WriteLine("Title cannot be empty. Please enter the Title : ");
                    title = Console.ReadLine();
                    if (title == null) return;
                }

                lib.Remove(title);
            }

        }
    }
}
