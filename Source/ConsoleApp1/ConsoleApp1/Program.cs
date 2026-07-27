using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        Console.WriteLine("Hello");
    //    }
    //}
    using System;

    public struct Book
    {
        // Fields
        public string Title;
        public string Author;
        public int YearPublished;

        // Constructor to initialize fields
        public Book(string title, string author, int yearPublished)
        {
            Title = title;
            Author = author;
            YearPublished = yearPublished;
        }

        // Method to display book details
        public void DisplayDetails()
        {
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Author: {Author}");
            Console.WriteLine($"Year Published: {YearPublished}");
        }
    }

    class Program
    {
        public void Display()
        {
            // Creating an instance of the struct
            Book book1 = new Book("1984", "George Orwell", 1949);

            // Accessing fields and calling method
            Console.WriteLine("Book Details:");
            book1.DisplayDetails();

            // Modifying fields
            book1.YearPublished = 1950;
            Console.WriteLine("\nUpdated Book Details:");
            book1.DisplayDetails();
        }
    }

}
