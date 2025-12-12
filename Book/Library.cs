using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Book
{
    internal class Library
    {
        private Dictionary<string, bool> library = new Dictionary<string, bool>();
        private Dictionary<string,string> Takes_books = new Dictionary<string, string>();


        public Library(Dictionary<string,bool> input_lib) 
        {
            this.library = input_lib;
        }
        public void Take(string book_name, string reader)
        {
            if (library.ContainsKey(book_name) && library[book_name] == false && !Takes_books.ContainsKey(book_name))
            {
                Console.WriteLine($"Взята книга {book_name} {reader}");
                library[book_name] = true;
                Takes_books.Add(book_name, reader);
            }
            else if (library[book_name] == true)
            {
                throw new BookAlready($"ERROR:Книга {book_name} уже взята {Takes_books[book_name]}. ");
            }
           
        }
        public void Return(string book_name)
        {
            Console.WriteLine($"{Takes_books[book_name]} возвращяет книгу.");
            Takes_books.Remove(book_name);
            library[book_name] = false;

        }
    }
}
