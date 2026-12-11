using System.Text;

namespace Tasks
{
    public class EventStorage
    {
        private readonly string directory;
        private readonly string journalPath;

        public EventStorage(string directory)
        {
            this.directory = directory;
            journalPath = Path.Combine(directory, "events_log.txt");
        }

        public string JournalPath => journalPath;

        public static List<Student> LoadStudents(string path, out int skipped)
        {
            var students = new List<Student>();
            skipped = 0;

            foreach (string line in File.ReadLines(path, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split(';');
                if (parts.Length != 2 || string.IsNullOrWhiteSpace(parts[0]) || string.IsNullOrWhiteSpace(parts[1]))
                {
                    skipped++;
                    continue;
                }

                var student = new Student(parts[0].Trim(), parts[1].Trim());
                if (!students.Contains(student))
                    students.Add(student);
            }

            return students;
        }

        public List<List<Student>> LoadHistory()
        {
            var history = new List<List<Student>>();
            if (!File.Exists(journalPath))
                return history;

            List<Student>? current = null;
            foreach (string line in File.ReadLines(journalPath, Encoding.UTF8))
            {
                if (line.StartsWith("Мероприятие:"))
                {
                    current = new List<Student>();
                    history.Add(current);
                    continue;
                }

                if (current != null && line.StartsWith("  "))
                {
                    string[] parts = line.Trim().Split(';', 2);
                    if (parts.Length == 2)
                        current.Add(new Student(parts[1].Trim(), parts[0].Trim()));
                }
            }

            return history;
        }

        public string WriteEventFile(EventRecord record)
        {
            string folder = Path.Combine(directory, "Events");
            Directory.CreateDirectory(folder);

            char[] invalid = Path.GetInvalidFileNameChars();
            string safeTitle = string.Concat(record.Title.Select(c => invalid.Contains(c) ? '_' : c));
            string path = Path.Combine(folder, $"{safeTitle}_{record.EventDate:yyyy-MM-dd}.txt");

            File.WriteAllLines(path, BuildHeader(record), Encoding.UTF8);
            File.AppendAllLines(path, record.Participants.Select(p => $"  {p}"), Encoding.UTF8);

            return path;
        }

        public void AppendToJournal(EventRecord record)
        {
            var lines = BuildHeader(record);
            lines.AddRange(record.Participants.Select(p => $"  {p}"));
            lines.Add("---");

            File.AppendAllLines(journalPath, lines, Encoding.UTF8);
        }

        private static List<string> BuildHeader(EventRecord record)
        {
            return new List<string>
            {
                $"Мероприятие: {record.Title}",
                $"Дата мероприятия: {record.EventDate:dd.MM.yyyy}",
                $"Дата розыгрыша: {record.DrawDate:dd.MM.yyyy HH:mm}",
                $"Участников от группы: {record.PerGroup}",
                "Участники:"
            };
        }
    }
}