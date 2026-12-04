namespace Lab3Uml
{
    internal class Book
    {
        private static int bookCount = 0;

        public string Title { get; set; }
        public string Author { get; set; }
        public int Pages { get; set; }
        public bool IsAvailable { get; private set; }

        private double price;
        public double Price
        {
            get { return price; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Price cannot be negative. Price set to 0.");
                    price = 0;
                }
                else
                {
                    price = value;
                }
            }
        }

        public Book()
        {
            Title = "Unknown";
            Author = "Unknown";
            Pages = 0;
            Price = 0;
            IsAvailable = true;
            bookCount++;
        }

        public Book(string title, string author, int pages, double price)
        {
            Title = title;
            Author = author;
            Pages = pages;
            Price = price;
            IsAvailable = true;
            bookCount++;
        }

        public void DisplayInfo()
        {
            Console.WriteLine("----------------------------------");
            Console.WriteLine($"Title     : {Title}");
            Console.WriteLine($"Author    : {Author}");
            Console.WriteLine($"Pages     : {Pages}");
            Console.WriteLine($"Price     : {Price:C2}");
            Console.WriteLine($"Available : {(IsAvailable ? "Yes" : "No")}");
            Console.WriteLine("----------------------------------");
        }

        public bool Borrow(string borrowerName)
        {
            if (IsAvailable)
            {
                IsAvailable = false;
                Console.WriteLine($"{borrowerName} borrowed \"{Title}\".");
                return true;
            }

            Console.WriteLine($"Sorry {borrowerName}, \"{Title}\" is already borrowed.");
            return false;
        }

        public void Return()
        {
            if (!IsAvailable)
            {
                IsAvailable = true;
                Console.WriteLine($"\"{Title}\" has been returned. Thank you!");
            }
            else
            {
                Console.WriteLine($"\"{Title}\" was not borrowed.");
            }
        }

        public double ApplyDiscount(double percentage)
        {
            if (percentage > 0 && percentage <= 100)
            {
                Price = Price - (Price * percentage / 100);
            }
            else
            {
                Console.WriteLine("Invalid discount percentage.");
            }
            return Price;
        }

        public int ReadingTimeInMinutes(int pagesPerHour = 30)
        {
            return Pages * 60 / pagesPerHour;
        }

        public static int GetBookCount()
        {
            return bookCount;
        }

        public override string ToString()
        {
            return $"{Title} by {Author}";
        }
    }
}
