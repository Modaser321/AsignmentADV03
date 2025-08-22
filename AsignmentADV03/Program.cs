namespace AsignmentADV03
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    class Program
    {
        static void Main(string[] args)
        {
          List<Book> books = new List<Book>
          {
              new Book("123","C", new string[] {"Ali","Omar"} , DateTime.Now, 150),
              new Book("456","K", new string[] {"Sara","Lina"} , DateTime.Now, 200),
          };

            //Console.WriteLine("Using Custom Delegate:");
            //LibraryEngine.ProcessBooks(books, new BookDelegate(BookFunctions.GetTitle));
            //LibraryEngine.ProcessBooks(books, new BookDelegate(BookFunctions.GetAuthors));
            //LibraryEngine.ProcessBooks(books, new BookDelegate(BookFunctions.GetPrice));

            Console.WriteLine("\n=== Using Built-in Delegate ===");
            LibraryEngine.ProcessBooks(books, BookFunctions.GetTitle);
            LibraryEngine.ProcessBooks(books, BookFunctions.GetAuthors);
            LibraryEngine.ProcessBooks(books, BookFunctions.GetPrice);



        }
    }
}