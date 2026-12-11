using BankLibrary;

namespace Tumakov12
{
    internal static class Exercise121
    {
        public static void Run()
        {
            BankAccount a = Creator.CreateAccount(1000, AccountType.Savings);
            BankAccount b = Creator.CreateAccount(1000, AccountType.Savings);
            BankAccount c = Creator.CreateAccount(2000, AccountType.Current);
            BankAccount d = a;

            Console.WriteLine(a);
            Console.WriteLine(b);
            Console.WriteLine(c);

            Console.WriteLine($"a == b: {a == b}");
            Console.WriteLine($"a != b: {a != b}");
            Console.WriteLine($"a == c: {a == c}");
            Console.WriteLine($"a != c: {a != c}");
            Console.WriteLine($"a == d: {a == d}");

            Console.WriteLine($"a.Equals(b): {a.Equals(b)}");
            Console.WriteLine($"a.Equals(c): {a.Equals(c)}");
            Console.WriteLine($"a.Equals(null): {a.Equals(null)}");

            Console.WriteLine($"Хеш a: {a.GetHashCode()}");
            Console.WriteLine($"Хеш b: {b.GetHashCode()}");
            Console.WriteLine($"Хеши a и b равны: {a.GetHashCode() == b.GetHashCode()}");
        }
    }
}