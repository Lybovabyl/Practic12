using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace пр12._4
{
    class Book 
    {
        private readonly string isbn;
        private string title;
        private string author;
        public Book (string isbn, string title, string author)
        {
            this.isbn = isbn;
            this.title = title;
            this.author = author;
        }
        public void ShowInfo()
        {
            Console.WriteLine($"ISBN {isbn}");
            Console.WriteLine($"Название: {title}");
            Console.WriteLine($"Автор: {author}");
        }

        static void Main(string[] args)
        {
            Book book = new Book("978-5-6046290-3-1","Выйди из шкафа", " Ольга Птицева");
            book.ShowInfo();
            Console.ReadKey();
        }
    }
}
