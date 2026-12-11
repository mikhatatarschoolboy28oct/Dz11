namespace Tasks
{
    public class Person
    {
        private readonly string reaction;

        public string Name { get; }
        public string Hobby { get; }

        public Person(string name, string hobby, string reaction)
        {
            Name = name;
            Hobby = hobby;
            this.reaction = reaction;
        }

        public void Follow(EventTracker tracker)
        {
            tracker.EventHappened += OnEventHappened;
        }

        private void OnEventHappened(object? sender, HobbyEventArgs e)
        {
            if (!string.Equals(e.Hobby, Hobby, StringComparison.OrdinalIgnoreCase))
                return;

            e.Reactions++;
            Console.WriteLine($"{Name} ({Hobby}): {string.Format(reaction, e.Title)}");
        }
    }
}