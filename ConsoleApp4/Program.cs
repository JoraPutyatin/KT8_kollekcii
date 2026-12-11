using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>
            {
                new Book(1, "Война и мир", "Лев Толсой"),
                new Book(2, "Преступление и наказание", "Фёдор Достоевский"),
                new Book(3, "Мастер и Маргарита", "Михаил Булгаков"),
                new Book(4, "Гарри Поттер", "Джоан Роулинг")
            };


            Dictionary<int, string> bookReaders = new Dictionary<int, string>();

            Console.WriteLine("Введите ID книги:");
            int bookId = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Введите имя читателя:");
            string readerName = Console.ReadLine();

            if (bookReaders.ContainsKey(bookId))
            {
                Console.WriteLine("Эта книга уже выдана читателю: " + bookReaders[bookId]);
            }
            else
            {
                bookReaders.Add(bookId, readerName);
                Console.WriteLine("Книга успешно выдана.");
            }

            HashSet<string> uniqueReaders = new HashSet<string>();
            foreach (var reader in bookReaders.Values)
            {
                uniqueReaders.Add(reader);
            }

            Console.WriteLine("\nСписок всех книг:");
            foreach (Book book in books)
            {
                Console.WriteLine($"ID: {book.Id}, Название: {book.Title}, Автор: {book.Author}");
            }

            Console.WriteLine("\nВыданные книги:");
            foreach (var pair in bookReaders)
            {
                Console.WriteLine($"ID книги: {pair.Key}, Читатель: {pair.Value}");
            }

            Console.WriteLine("\nУникальные читатели:");
            foreach (string reader in uniqueReaders)
            {
                Console.WriteLine(reader);
            }

            Console.ReadLine();


        }

    }
    class Book
    {
        private int id;
        private string title;
        private string author;



        public int Id
        {
            get { return id; }
            set { id = value; }
        }


        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        public string Author
        {
            get { return author; }
            set { author = value; }
        }



        public Book(int id, string title, string author)
        {
            this.id = id;
            this.title = title;
            this.author = author;
        }
    }
}