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
        public bool IsBorrowed { get; set; }
        public Book()
        {
            Id = ++StaticID;
        }

    }
}
