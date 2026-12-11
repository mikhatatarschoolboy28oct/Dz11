namespace Tasks
{
    public class EventRecord
    {
        public string Title { get; }
        public DateTime EventDate { get; }
        public DateTime DrawDate { get; }
        public int PerGroup { get; }
        public List<Student> Participants { get; }

        public EventRecord(string title, DateTime eventDate, DateTime drawDate, int perGroup, List<Student> participants)
        {
            Title = title;
            EventDate = eventDate;
            DrawDate = drawDate;
            PerGroup = perGroup;
            Participants = participants;
        }
    }
}