using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem
{
    internal class User
    {
        public void Display()
        {
            Library lib = Library.GetObject();
            lib.Display();
        }
    }
}
