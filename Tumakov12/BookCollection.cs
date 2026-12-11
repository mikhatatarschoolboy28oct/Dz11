using System;

namespace Tumakov12
{
    public delegate int BookComparison(Book first, Book second);

    public class BookCollection
    {
        private readonly Book[] books;

        public BookCollection(params Book[] books)
        {
            this.books = (Book[])books.Clone();
        }

        public int Count => books.Length;

        public void Sort(BookComparison comparison)
        {
            if (comparison == null)
                throw new ArgumentNullException(nameof(comparison));

            for (int i = 0; i < books.Length - 1; i++)
            {
                for (int j = 0; j < books.Length - 1 - i; j++)
                {
                    if (comparison(books[j], books[j + 1]) > 0)
                    {
                        Book temp = books[j];
                        books[j] = books[j + 1];
                        books[j + 1] = temp;
                    }
                }
            }
        }

        public static int CompareByTitle(Book first, Book second) =>
            string.Compare(first.Title, second.Title, StringComparison.CurrentCultureIgnoreCase);

        public static int CompareByAuthor(Book first, Book second) =>
            string.Compare(first.Author, second.Author, StringComparison.CurrentCultureIgnoreCase);

        public static int CompareByPublisher(Book first, Book second) =>
            string.Compare(first.Publisher, second.Publisher, StringComparison.CurrentCultureIgnoreCase);

        public void Print()
        {
            foreach (Book book in books)
                Console.WriteLine(book);
        }
    }
}