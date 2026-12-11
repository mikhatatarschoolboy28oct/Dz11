using System;

namespace Tumakov12
{
    internal static class Homework121
    {
        public static void Run()
        {
            ComplexNumber a = new ComplexNumber(3, 4);
            ComplexNumber b = new ComplexNumber(1, -2);
            ComplexNumber c = new ComplexNumber(3, 4);

            Console.WriteLine($"a = {a}");
            Console.WriteLine($"b = {b}");
            Console.WriteLine($"c = {c}");
            Console.WriteLine();

            Console.WriteLine($"a + b = {a + b}");
            Console.WriteLine($"a - b = {a - b}");
            Console.WriteLine($"a * b = {a * b}");
            Console.WriteLine();

            Console.WriteLine($"a == b: {a == b}");
            Console.WriteLine($"a != b: {a != b}");
            Console.WriteLine($"a == c: {a == c}");
            Console.WriteLine($"a.Equals(c): {a.Equals(c)}");
        }
    }
}