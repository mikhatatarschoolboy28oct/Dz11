using System;

namespace Tumakov12
{
    internal static class Exercise122
    {
        public static void Run()
        {
            Rational a = new Rational(1, 2);
            Rational b = new Rational(3, 4);
            Rational c = new Rational(2, 4);

            Console.WriteLine($"a = {a}, b = {b}, c = {c} (было 2/4)");
            Console.WriteLine();

            Console.WriteLine($"a == b: {a == b}");
            Console.WriteLine($"a != b: {a != b}");
            Console.WriteLine($"a == c: {a == c}");
            Console.WriteLine($"a.Equals(c): {a.Equals(c)}");
            Console.WriteLine($"a < b: {a < b}");
            Console.WriteLine($"a > b: {a > b}");
            Console.WriteLine($"a <= c: {a <= c}");
            Console.WriteLine($"a >= b: {a >= b}");
            Console.WriteLine();

            Console.WriteLine($"a + b = {a + b}");
            Console.WriteLine($"a - b = {a - b}");
            Console.WriteLine($"a * b = {a * b}");
            Console.WriteLine($"a / b = {a / b}");
            Console.WriteLine($"b % a = {b % a}");
            Console.WriteLine($"7/3 % 1/2 = {new Rational(7, 3) % new Rational(1, 2)}");
            Console.WriteLine();

            Rational x = new Rational(1, 3);
            Console.WriteLine($"x = {x}");
            x++;
            Console.WriteLine($"x++ -> {x}");
            x--;
            x--;
            Console.WriteLine($"x-- x2 -> {x}");
            Console.WriteLine();

            Rational fromInt = 5;
            int toInt = (int)new Rational(7, 2);
            float toFloat = (float)new Rational(1, 4);
            Rational fromFloat = (Rational)0.75f;

            Console.WriteLine($"int 5 -> Rational: {fromInt}");
            Console.WriteLine($"(int)7/2 = {toInt}");
            Console.WriteLine($"(float)1/4 = {toFloat}");
            Console.WriteLine($"(Rational)0.75f = {fromFloat}");
            Console.WriteLine($"a + 1 = {a + 1}");
            Console.WriteLine();

            try
            {
                Rational zero = new Rational(0, 1);
                Console.WriteLine(a / zero);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}
