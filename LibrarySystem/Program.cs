namespace LibrarySystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Librarian librarian = new Librarian();
            LibraryUser user = new LibraryUser();
            Console.WriteLine("\t\t\t\t\tWelcome to the library system  \n\n\n");

            while (true)
            {
                Console.WriteLine("You are : \n1- librarian \n2- regular user");

                string? roleInput = Console.ReadLine();
                if (roleInput == null) return;

                if (!int.TryParse(roleInput, out int userType) || (userType != 1 && userType != 2))
                {
                    Console.WriteLine("Invalid choice\n");
                    continue;
                }

                while (true)
                {

                    if (userType == 1)
                    {

                        Console.WriteLine("Please select the operation you want to do in the Library:\n");

                        Console.WriteLine("1. Add Book");
                        Console.WriteLine("2. Remove Book");
                        Console.WriteLine("3. Display Books");
                        Console.WriteLine("4. Back");
                        Console.WriteLine("5. Exit\n");

                        string? input = Console.ReadLine();
                        if (input == null) return;

                        if (!int.TryParse(input, out int operation))
                        {
                            Console.WriteLine("Invalid operation.");
                            continue;
                        }

                        if (operation == 1) librarian.Add();
                        else if (operation == 2) librarian.Remove();
                        else if (operation == 3) librarian.Display();
                        else if (operation == 4) break;
                        else if (operation == 5) return;
                        else Console.WriteLine("Invalid operation.");

                    }
                    else
                    {

                        Console.WriteLine("Please select the operation you want to do in the Library:\n");

                        Console.WriteLine("1. Display Books");
                        Console.WriteLine("2. Borrow Book");
                        Console.WriteLine("3. Return Book");
                        Console.WriteLine("4. Display Borrowed Books");
                        Console.WriteLine("5. Back");
                        Console.WriteLine("6. Exit\n");

                        string? input = Console.ReadLine();
                        if (input == null) return;

                        if (!int.TryParse(input, out int operation))
                        {
                            Console.WriteLine("Invalid operation.");
                            continue;
                        }

                        if (operation == 1) user.Display();
                        else if (operation == 2) user.BorrowBook();
                        else if (operation == 3) user.ReturnBook();
                        else if (operation == 4) user.DisplayBorrowedBooks();
                        else if (operation == 5) break;
                        else if (operation == 6) return;
                        else Console.WriteLine("Invalid operation.");

                    }

                }

            }

        }
    }
}
