using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem
{
    internal class Book
    {
        private static int StaticID { get; set; }
        public int Id { get; private set; }
        public string Title { get; set; }
        public string Author { get; set; }

        public double Price { get; set; }
        public  int Year { get; set; }

        // Asked of the library, which keeps the only record of what is on loan.
        public bool IsBorrowed
        {
            get { return Library.GetObject().IsOnLoan(this); }
        }

        public Book()
        {
            Id = ++StaticID;
        }

    }
}
