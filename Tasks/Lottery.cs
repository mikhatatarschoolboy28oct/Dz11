namespace Tasks
{
    public static class Lottery
    {
        public const int RecentEvents = 3;
        public const int LazyWeight = 3;

        public static List<Student> Draw(
            List<Student> students,
            int perGroup,
            List<Student> volunteers,
            List<List<Student>> history,
            Random random)
        {
            HashSet<Student> recent = history
                .TakeLast(RecentEvents)
                .SelectMany(e => e)
                .ToHashSet();

            var result = new List<Student>();

            foreach (var group in students.GroupBy(s => s.Group).OrderBy(g => g.Key))
            {
                List<Student> chosen = volunteers
                    .Where(v => v.Group == group.Key)
                    .Take(perGroup)
                    .ToList();

                List<Student> pool = group.Where(s => !chosen.Contains(s)).ToList();

                while (chosen.Count < perGroup && pool.Count > 0)
                {
                    Student pick = PickWeighted(pool, recent, random);
                    chosen.Add(pick);
                    pool.Remove(pick);
                }

                result.AddRange(chosen);
            }

            return result;
        }

        private static int Weight(Student student, HashSet<Student> recent) =>
            recent.Contains(student) ? 1 : LazyWeight;

        private static Student PickWeighted(List<Student> pool, HashSet<Student> recent, Random random)
        {
            int total = pool.Sum(s => Weight(s, recent));
            int roll = random.Next(total);

            foreach (Student student in pool)
            {
                roll -= Weight(student, recent);
                if (roll < 0)
                    return student;
            }

            return pool[^1];
        }
    }
}