using System.Text;

namespace Tasks
{
    public static class Task2
    {
        public static void Run()
        {
            Console.OutputEncoding = Encoding.UTF8;

            var tracker = new EventTracker();

            var people = new List<Person>
            {
                new Person("Анна", "Сериалы", "Ура! {0}! Вечер занят, всем не беспокоить!"),
                new Person("Борис", "Музыка", "{0}? Срочно беру билеты и зову друзей!"),
                new Person("Виктор", "Игры", "{0}! Беру отгул и сажусь играть на всю ночь."),
                new Person("Галина", "Сериалы", "{0}! Только бы без спойлеров, ухожу из соцсетей."),
                new Person("Дмитрий", "Спорт", "{0}! Собираю друзей смотреть матч с пиццей.")
            };

            foreach (Person person in people)
                person.Follow(tracker);

            var events = new List<(string Hobby, string Title)>
            {
                ("Сериалы", "Выход нового сезона любимого сериала"),
                ("Музыка", "Концерт любимой группы в городе"),
                ("Игры", "Релиз долгожданной игры"),
                ("Спорт", "Финал чемпионата по футболу"),
                ("Кино", "Премьера нового фильма в кинотеатрах"),
                ("Книги", "Выход новой книги любимого автора")
            };

            Console.WriteLine("Наблюдатели:");
            foreach (Person person in people)
                Console.WriteLine($"  {person.Name} - {person.Hobby}");
            Console.WriteLine();

            while (true)
            {
                Console.WriteLine("События:");
                for (int i = 0; i < events.Count; i++)
                    Console.WriteLine($"  {i + 1}. {events[i].Title} [{events[i].Hobby}]");
                Console.WriteLine("  0. Выход");
                Console.Write("Выберите событие: ");

                string input = (Console.ReadLine() ?? "").Trim();
                if (!int.TryParse(input, out int choice) || choice < 0 || choice > events.Count)
                {
                    Console.WriteLine("Введите номер из списка.");
                    Console.WriteLine();
                    continue;
                }

                if (choice == 0)
                    break;

                var selected = events[choice - 1];
                Console.WriteLine();
                Console.WriteLine($"Событие: {selected.Title}");

                int reactions = tracker.Announce(selected.Hobby, selected.Title);
                if (reactions == 0)
                    Console.WriteLine("Это событие никого не заинтересовало.");

                Console.WriteLine();
            }
        }
    }
}