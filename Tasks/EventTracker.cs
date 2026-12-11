namespace Tasks
{
    public class EventTracker
    {
        public event EventHandler<HobbyEventArgs>? EventHappened;

        public int Announce(string hobby, string title)
        {
            var args = new HobbyEventArgs(hobby, title);
            EventHappened?.Invoke(this, args);
            return args.Reactions;
        }
    }
}