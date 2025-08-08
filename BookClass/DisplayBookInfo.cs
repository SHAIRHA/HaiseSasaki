using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookClass
{
    class DisplayBookInfo
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("--- Book 1: Default Constructor---");
            Book book1 = new Book();
            book1.DisplayBookInfo();

            Console.WriteLine("\n--- Book 2: Basic Constructor---");
            Book book2 = new Book("The Hobbit", "J.R.R. Tolkien");
            book2.DisplayBookInfo();

            Console.WriteLine("--- Book 3: Default Constructor---");
            Book book3 = new Book("The Hobbit", "J.R.R. Tolkien", 1937);
            book3.DisplayBookInfo();

            Console.WriteLine("--- Book 4: Complete Constructor---");
            Book book4 = new Book("The Hobbit", "J.R.R. Tolkien", 1937, "Fantasy");
            book4.DisplayBookInfo();
        }
    }
}
