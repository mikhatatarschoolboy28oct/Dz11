using System.Globalization;
using System.Text;

namespace Tasks
{
    public static class Task1
    {
        public static void Run()
        {
            Console.OutputEncoding = Encoding.UTF8;

            string input = ReadLine("Файл со студентами (Enter - students.txt): ");
            string studentsPath = Path.GetFullPath(input.Length == 0 ? "students.txt" : input);

            if (!File.Exists(studentsPath))
            {
                Console.WriteLine($"Файл не найден: {studentsPath}");
                return;
            }

            List<Student> students = EventStorage.LoadStudents(studentsPath, out int skipped);
            if (skipped > 0)
                Console.WriteLine($"Пропущено некорректных строк: {skipped}");

            var groups = students.GroupBy(s => s.Group).OrderBy(g => g.Key).ToList();
            if (groups.Count < 2)
            {
                Console.WriteLine("Розыгрыш возможен только при наличии как минимум двух групп.");
                return;
            }

            Console.WriteLine("Группы:");
            foreach (var group in groups)
                Console.WriteLine($"  {group.Key}: {group.Count()} чел.");
            Console.WriteLine();

            string title = ReadNonEmpty("Название мероприятия: ");
            DateTime eventDate = ReadDate("Дата мероприятия (дд.мм.гггг): ");
            int perGroup = ReadPositiveInt("Сколько человек нужно от каждой группы: ");

            Console.WriteLine("Желающие участвовать (через запятую, формат: Фамилия Имя или Фамилия Имя (Группа)).");
            string volunteersInput = ReadLine("Enter - если желающих нет: ");
            List<Student> volunteers = ResolveVolunteers(volunteersInput, students);

            foreach (var group in groups)
            {
                int volunteerCount = volunteers.Count(v => v.Group == group.Key);
                if (volunteerCount > perGroup)
                    Console.WriteLine($"Группа {group.Key}: желающих больше, чем мест ({volunteerCount} из {perGroup}), лишние не вошли.");
                if (group.Count() < perGroup)
                    Console.WriteLine($"Группа {group.Key}: студентов меньше, чем нужно, будут выбраны все.");
            }

            var storage = new EventStorage(Path.GetDirectoryName(studentsPath)!);
            List<List<Student>> history = storage.LoadHistory();

            List<Student> participants = Lottery.Draw(students, perGroup, volunteers, history, new Random());

            var record = new EventRecord(title, eventDate, DateTime.Now, perGroup, participants);
            string eventFile = storage.WriteEventFile(record);
            storage.AppendToJournal(record);

            Console.WriteLine();
            Console.WriteLine($"Мероприятие «{title}» на {eventDate:dd.MM.yyyy}");
            foreach (var group in participants.GroupBy(p => p.Group).OrderBy(g => g.Key))
            {
                Console.WriteLine($"{group.Key}:");
                foreach (Student student in group)
                {
                    string mark = volunteers.Contains(student) ? " (по желанию)" : "";
                    Console.WriteLine($"  {student.Name}{mark}");
                }
            }

            Console.WriteLine();
            Console.WriteLine($"Файл мероприятия: {eventFile}");
            Console.WriteLine($"Журнал мероприятий: {storage.JournalPath}");
        }

        private static List<Student> ResolveVolunteers(string input, List<Student> students)
        {
            var result = new List<Student>();

            foreach (string entry in input.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                string name = entry;
                string? group = null;

                int open = entry.LastIndexOf('(');
                if (open > 0 && entry.EndsWith(')'))
                {
                    name = entry[..open].Trim();
                    group = entry[(open + 1)..^1].Trim();
                }

                List<Student> matches = students
                    .Where(s => string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase)
                        && (group == null || string.Equals(s.Group, group, StringComparison.OrdinalIgnoreCase)))
                    .ToList();

                if (matches.Count == 0)
                    Console.WriteLine($"Студент не найден: {entry}");
                else if (matches.Count > 1)
                    Console.WriteLine($"Несколько студентов с именем {entry}, укажите группу в скобках.");
                else if (!result.Contains(matches[0]))
                    result.Add(matches[0]);
            }

            return result;
        }

        private static string ReadLine(string prompt)
        {
            Console.Write(prompt);
            return (Console.ReadLine() ?? "").Trim();
        }

        private static string ReadNonEmpty(string prompt)
        {
            while (true)
            {
                string value = ReadLine(prompt);
                if (value.Length > 0)
                    return value;
                Console.WriteLine("Значение не может быть пустым.");
            }
        }

        private static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                string value = ReadLine(prompt);
                if (DateTime.TryParseExact(value, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                    return date;
                Console.WriteLine("Неверный формат даты, пример: 30.11.2022");
            }
        }

        private static int ReadPositiveInt(string prompt)
        {
            while (true)
            {
                string value = ReadLine(prompt);
                if (int.TryParse(value, out int number) && number > 0)
                    return number;
                Console.WriteLine("Введите целое число больше нуля.");
            }
        }
    }
}