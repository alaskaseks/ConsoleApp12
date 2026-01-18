namespace ConsoleApp12
{
    internal class Program
    {
        class Book
        {
            public string Name { get; set; }
            public string Author { get; set; }
            public string Genre { get; set; }
            public int Year { get; set; }

            public void Print()
            {
                Console.WriteLine($"Name: {Name}, Author: {Author}, Genre: {Genre}, Рік: {Year}");
            }
        }
        static List<Book> books = new List<Book>();
        static void Main(string[] args)
        {

            while (true)
            {
                Console.WriteLine("1. Add a book");
                Console.WriteLine("2. Delete book (by index)");
                Console.WriteLine("3. change information about the book");
                Console.WriteLine("4. Search for books");
                Console.WriteLine("5. Insert book at the beginning");
                Console.WriteLine("6. Insert book at the end");
                Console.WriteLine("7. insert a book into position");
                Console.WriteLine("8. Delete book from beginning");
                Console.WriteLine("9. Delete book from end");
                Console.WriteLine("10. Remove book from position");
                Console.WriteLine("11. Show all books");
                Console.WriteLine("0. Exit");

                Console.Write("Your choise: ");
                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1": AddBook(); break;
                        case "2": RemoveByIndex(); break;
                        case "3": EditBook(); break;
                        case "4": InsertFirst(); break;
                        case "5": InsertEnd(); break;
                        case "6": InsertPos(); break;
                        case "7": RemoveFirst(); break;
                        case "8": RemoveLast(); break;
                        case "9": RemovePos(); break;
                        case "10": ShowAll(); break;
                        case "0": return;
                        default: Console.WriteLine("Wrong choise"); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("error");
                }
            }
        }

        static Book CreateBook()
        {
            Console.Write("Name: ");
            string title = Console.ReadLine();

            Console.Write("Authoe: ");
            string author = Console.ReadLine();

            Console.Write("Genre: ");
            string genre = Console.ReadLine();

            Console.Write("Year: ");
            int year = int.Parse(Console.ReadLine());

            return new Book { Name = title, Author = author, Genre = genre, Year = year };
        }

        static void AddBook()
        {
            books.Add(CreateBook());
            Console.WriteLine("Book was add");
        }

        static void InsertFirst()
        {
            books.Insert(0, CreateBook());
            Console.WriteLine("Book inserted at the beginning");
        }

        static void InsertEnd()
        {
            AddBook();
        }

        static void InsertPos()
        {
            Console.Write("Possition: ");
            int index = int.Parse(Console.ReadLine());
            books.Insert(index, CreateBook());
            Console.WriteLine("Book inserted");
        }

        static void RemoveFirst()
        {
            if (books.Count == 0) throw new Exception("The list is empty");
            books.RemoveAt(0);
            Console.WriteLine("the book has been deleted");
        }

        static void RemoveLast()
        {
            if (books.Count == 0) throw new Exception("The list is empty");
            books.RemoveAt(books.Count - 1);
            Console.WriteLine("the book has been deleted");
        }

        static void RemovePos()
        {
            Console.Write("Possition: ");
            int index = Convert.ToInt32(Console.ReadLine);
            books.RemoveAt(index);
            Console.WriteLine("Книгу the book has been deleted");
        }

        static void RemoveByIndex()
        {
            RemovePos();
        }

        static void EditBook()
        {
            Console.Write("Book index: ");
            int index = int.Parse(Console.ReadLine());

            if (index < 0 || index >= books.Count)
                throw new Exception("Wrong index");

            books[index] = CreateBook();
            Console.WriteLine("Book updated");
        }

        static void ShowAll()
        {
            if (books.Count == 0)
            {
                Console.WriteLine("The list is empty");
                return;
            }

            for (int i = 0; i < books.Count; i++)
            {
                Console.Write($"{i}: ");
                books[i].Print();
            }
        }
    }
}
