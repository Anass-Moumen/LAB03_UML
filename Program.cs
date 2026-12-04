namespace Lab3Uml
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== Lab 3 - Book Class Demo =====\n");

            Book book1 = new Book("The Pragmatic Programmer", "Andrew Hunt", 352, 49.99);
            Book book2 = new Book("Clean Code", "Robert C. Martin", 464, 39.50);

            Book book3 = new Book();
            book3.Title = "C# in Depth";
            book3.Author = "Jon Skeet";
            book3.Pages = 528;
            book3.Price = -10;
            book3.Price = 44.00;

            book1.DisplayInfo();
            book2.DisplayInfo();
            book3.DisplayInfo();

            Console.WriteLine("\n--- Borrowing ---");
            bool success = book1.Borrow("Thibault");
            Console.WriteLine($"Borrow successful? {success}");

            book1.Borrow("Alice");
            book1.Return();
            book1.Return();

            Console.WriteLine("\n--- Discount ---");
            double newPrice = book2.ApplyDiscount(20);
            Console.WriteLine($"New price of \"{book2.Title}\" after 20% off: {newPrice:C2}");

            Console.WriteLine("\n--- Reading time ---");
            Console.WriteLine($"{book3.Title}: {book3.ReadingTimeInMinutes()} min (30 pages/hour)");
            Console.WriteLine($"{book3.Title}: {book3.ReadingTimeInMinutes(60)} min (60 pages/hour)");

            Console.WriteLine("\n--- All books (ToString override) ---");
            Book[] library = { book1, book2, book3 };
            foreach (Book book in library)
            {
                Console.WriteLine(book);
            }

            Console.WriteLine($"\nTotal books created: {Book.GetBookCount()}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
