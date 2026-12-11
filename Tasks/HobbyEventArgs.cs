namespace Tasks
{
    public class HobbyEventArgs : EventArgs
    {
        public string Hobby { get; }
        public string Title { get; }
        public int Reactions { get; set; }

        public HobbyEventArgs(string hobby, string title)
        {
            Hobby = hobby;
            Title = title;
        }
    }
}