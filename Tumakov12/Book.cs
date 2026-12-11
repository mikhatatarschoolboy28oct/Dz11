namespace Tumakov12
{
    public class Book
    {
        public string Title { get; }
        public string Author { get; }
        public string Publisher { get; }

        public Book(string title, string author, string publisher)
        {
            Title = title;
            Author = author;
            Publisher = publisher;
        }

        public override string ToString() => $"{Title} | {Author} | {Publisher}";
    }
}
