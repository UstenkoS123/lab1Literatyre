using System;
using System.Collections.Generic;

namespace Literature
{
    public class BookCollection
    {
        private LibraryCollection<Book> books = new LibraryCollection<Book>();
        public IReadOnlyCollection<Book> Books
        {
            get
            {
                return books;
            }
        }

        public void Add(Book book)
        {
            books.Add(book);
        }

        public Book? FindById(int id)
        {
            foreach (Book book in books)
            {
                if (book.Id == id)
                {
                    return book;
                }
            }

            return null;
        }

        public List<Book> GetAll()
        {
            List<Book> result = new List<Book>();

            foreach (Book book in books)
            {
                result.Add(book);
            }

            return result;
        }

        public int Count()
        {
            return books.Count;
        }

        // Сортировка книг
        public void Sort(Func<Book, Book, int> comparison)
        {
            books.Sort(comparison);
        }

        // Выполнение действия для каждой книги
        public void ForEach(Action<Book> action)
        {
            books.ForEach(action);
        }

        // Сравнение двух книг
        public bool CompareBooks(Book first, Book second, Func<Book, Book, bool> condition)
        {
            return books.Compare(first, second, condition);
        }
    }
}