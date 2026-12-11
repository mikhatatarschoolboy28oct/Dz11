namespace Tasks
{
    public record Student(string Name, string Group)
    {
        public override string ToString() => $"{Group}; {Name}";
    }
}
