using System;

namespace Tumakov12
{
    public class Rational : IEquatable<Rational>, IComparable<Rational>
    {
        private readonly int numerator;
        private readonly int denominator;

        public int Numerator => numerator;
        public int Denominator => denominator;

        public Rational(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new DivideByZeroException("Знаменатель не может быть равен нулю.");

            Normalize(numerator, denominator, out this.numerator, out this.denominator);
        }

        public Rational(int value) : this(value, 1) { }

        private static long Gcd(long a, long b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (b != 0)
            {
                long t = a % b;
                a = b;
                b = t;
            }
            return a;
        }

        private static void Normalize(long n, long d, out int rn, out int rd)
        {
            if (d == 0)
                throw new DivideByZeroException("Знаменатель не может быть равен нулю.");
            if (d < 0) { n = -n; d = -d; }
            if (n == 0) { rn = 0; rd = 1; return; }

            long g = Gcd(n, d);
            rn = checked((int)(n / g));
            rd = checked((int)(d / g));
        }

        private static Rational FromLong(long n, long d)
        {
            Normalize(n, d, out int rn, out int rd);
            return new Rational(rn, rd);
        }

        public static bool operator ==(Rational a, Rational b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.numerator == b.numerator && a.denominator == b.denominator;
        }

        public static bool operator !=(Rational a, Rational b) => !(a == b);

        public bool Equals(Rational other) => this == other;

        public override bool Equals(object obj) => obj is Rational r && this == r;

        public override int GetHashCode() => HashCode.Combine(numerator, denominator);

        public int CompareTo(Rational other)
        {
            if (other is null) return 1;
            long left = (long)numerator * other.denominator;
            long right = (long)other.numerator * denominator;
            return left.CompareTo(right);
        }

        public static bool operator <(Rational a, Rational b) => a.CompareTo(b) < 0;
        public static bool operator >(Rational a, Rational b) => a.CompareTo(b) > 0;
        public static bool operator <=(Rational a, Rational b) => a.CompareTo(b) <= 0;
        public static bool operator >=(Rational a, Rational b) => a.CompareTo(b) >= 0;

        public static Rational operator +(Rational a, Rational b) =>
            FromLong((long)a.numerator * b.denominator + (long)b.numerator * a.denominator,
                     (long)a.denominator * b.denominator);

        public static Rational operator -(Rational a, Rational b) =>
            FromLong((long)a.numerator * b.denominator - (long)b.numerator * a.denominator,
                     (long)a.denominator * b.denominator);

        public static Rational operator -(Rational a) => new Rational(-a.numerator, a.denominator);

        public static Rational operator ++(Rational a) => a + new Rational(1);

        public static Rational operator --(Rational a) => a - new Rational(1);

        public static Rational operator *(Rational a, Rational b) =>
            FromLong((long)a.numerator * b.numerator,
                     (long)a.denominator * b.denominator);

        public static Rational operator /(Rational a, Rational b)
        {
            if (b.numerator == 0)
                throw new DivideByZeroException("Деление на нулевую дробь.");
            return FromLong((long)a.numerator * b.denominator,
                            (long)a.denominator * b.numerator);
        }

        public static Rational operator %(Rational a, Rational b)
        {
            if (b.numerator == 0)
                throw new DivideByZeroException("Деление на нулевую дробь.");

            long top = (long)a.numerator * b.denominator;
            long bottom = (long)b.numerator * a.denominator;
            return FromLong(top % bottom, (long)a.denominator * b.denominator);
        }

        public static implicit operator Rational(int value) => new Rational(value, 1);

        public static explicit operator int(Rational r) => r.numerator / r.denominator;

        public static explicit operator float(Rational r) => (float)r.numerator / r.denominator;

        public static explicit operator Rational(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
                throw new ArgumentException("Невозможно преобразовать NaN или бесконечность в дробь.");

            const int scale = 1_000_000;
            long n = checked((long)Math.Round((double)value * scale));
            return FromLong(n, scale);
        }

        public override string ToString() =>
            denominator == 1 ? numerator.ToString() : $"{numerator}/{denominator}";
    }
}
