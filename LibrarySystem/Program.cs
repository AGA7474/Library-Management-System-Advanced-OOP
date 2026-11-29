namespace LibrarySystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Library lib = Library.GetObject();
            Librarian librarian = new Librarian();
            LibraryUser user = new LibraryUser();
            Console.WriteLine("\t\t\t\t\tWelcome to the library system  \n\n\n");

            while (true)
            {
                Console.WriteLine("You are : \n1- librarian \n2- regular user");


                if (!int.TryParse(Console.ReadLine(), out int userType) || (userType != 1 && userType != 2))
                {
                    Console.WriteLine("Invalid choice\n");
                    continue;
                }
                int operation = 0;
               
                while (true)
                {


                    if (userType == 1)
                    {
                        
                        Console.WriteLine("Please select the operation you want to in the Library:\n");

                        Console.WriteLine("1. Add Book");
                        Console.WriteLine("2. Remove Book");
                        Console.WriteLine("3. Display Books");
                        Console.WriteLine("4. Back");
                        Console.WriteLine("5. Exit\n");
                        

                        int.TryParse(Console.ReadLine(), out  operation);


                        if (operation == 1) librarian.Add();
                        else if (operation == 2) librarian.Remove();
                        else if (operation == 3) librarian.Display();
                        else if (operation == 4) break;
                        else if (operation == 5) return;
                        else Console.WriteLine("Invalid operation.");
                               

                    }
                    else if (userType == 2)
                    {

                        
                        Console.WriteLine("Please select the operation you want to in the Library:\n");

                        Console.WriteLine("1. Display Books");
                        Console.WriteLine("2. Borrowe Book");
                        Console.WriteLine("3. DisplayBorrowedBooks");
                        Console.WriteLine("4. Return Book");
                        Console.WriteLine("5. Back");
                        Console.WriteLine("6. Exit\n");
                        int.TryParse(Console.ReadLine(), out operation);

                        if (operation == 1) user.Display();
                        else if (operation == 2) user.BorrowBook();
                        else if (operation == 3) user.DisplayBorrowedBooks();
                        else if (operation == 4) user.ReturnBook();
                        else if (operation == 5) break;
                        else if (operation == 6) return;
                        else Console.WriteLine("Invalid operation.");


                    }

                    else
                    {
                        Console.WriteLine("Invalid choice ");

                    }


                }


            }

        }
    }
}
