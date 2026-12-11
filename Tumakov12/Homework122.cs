using System;

namespace Tumakov12
{
    internal static class Homework122
    {
        public static void Run()
        {
            BookCollection collection = new BookCollection(
                new Book("Война и мир", "Толстой", "Азбука"),
                new Book("Мастер и Маргарита", "Булгаков", "Эксмо"),
                new Book("Преступление и наказание", "Достоевский", "АСТ"),
                new Book("Евгений Онегин", "Пушкин", "Просвещение"),
                new Book("Анна Каренина", "Толстой", "Эксмо"));

            Console.WriteLine("Исходный порядок:");
            collection.Print();
            Console.WriteLine();

            BookComparison byTitle = BookCollection.CompareByTitle;
            collection.Sort(byTitle);
            Console.WriteLine("Сортировка по названию:");
            collection.Print();
            Console.WriteLine();

            BookComparison byAuthor = BookCollection.CompareByAuthor;
            collection.Sort(byAuthor);
            Console.WriteLine("Сортировка по автору:");
            collection.Print();
            Console.WriteLine();

            BookComparison byPublisher = BookCollection.CompareByPublisher;
            collection.Sort(byPublisher);
            Console.WriteLine("Сортировка по издательству:");
            collection.Print();
        }
    }
}