using System;

namespace FractionLibrary
{
    public class ProperFraction
    {
        // 1. Fields (Private data)
        private int integerPart;
        private int numerator;
        private int denominator;

        // 2. Properties (Public access)
        public int IntegerPart
        {
            get { return integerPart; }
            private set { integerPart = value; }
        }

        public int Numerator
        {
            get { return numerator; }
            private set { numerator = value; }
        }

        public int Denominator
        {
            get { return denominator; }
            private set
            {
                if (value == 0)
                {
                    throw new ArgumentException("Denominator cannot be zero.");
                }
                denominator = value;
            }
        }

        // 3. Constructors
        public ProperFraction()
        {
            IntegerPart = 0;
            Numerator = 0;
            Denominator = 1;
        }

        public ProperFraction(int integer, int num, int den)
        {
            integerPart = integer;
            numerator = num;
            Denominator = den;

            Normalize();
        }

        public ProperFraction(ProperFraction other)
        {
            IntegerPart = other.IntegerPart;
            Numerator = other.Numerator;
            Denominator = other.Denominator;
        }

        // 4. Overloaded Operators (Arithmetic)
        public static ProperFraction operator +(ProperFraction a, ProperFraction b)
        {
            var (numA, denA) = a.ToImproper();
            var (numB, denB) = b.ToImproper();

            int newNum = (numA * denB) + (numB * denA);
            int newDen = denA * denB;

            return FromImproper(newNum, newDen);
        }

        public static ProperFraction operator -(ProperFraction a, ProperFraction b)
        {
            var (numA, denA) = a.ToImproper();
            var (numB, denB) = b.ToImproper();

            int newNum = (numA * denB) - (numB * denA);
            int newDen = denA * denB;

            return FromImproper(newNum, newDen);
        }

        public static ProperFraction operator *(ProperFraction a, ProperFraction b)
        {
            var (numA, denA) = a.ToImproper();
            var (numB, denB) = b.ToImproper();

            int newNum = numA * numB;
            int newDen = denA * denB;

            return FromImproper(newNum, newDen);
        }

        public static ProperFraction operator /(ProperFraction a, ProperFraction b)
        {
            var (numA, denA) = a.ToImproper();
            var (numB, denB) = b.ToImproper();

            if (numB == 0)
            {
                throw new DivideByZeroException("Cannot divide by a zero fraction.");
            }

            int newNum = numA * denB;
            int newDen = denA * numB;

            return FromImproper(newNum, newDen);
        }

        public static ProperFraction operator +(ProperFraction a, int b)
        {
            return new ProperFraction(a.IntegerPart + b, a.Numerator, a.Denominator);
        }

        public static ProperFraction operator +(int b, ProperFraction a)
        {
            return a + b;
        }

        public static ProperFraction operator *(ProperFraction a, int b)
        {
            var (numA, denA) = a.ToImproper();
            return FromImproper(numA * b, denA);
        }

        public static ProperFraction operator *(int b, ProperFraction a)
        {
            return a * b;
        }

        // 5. Overloaded Operators (Comparison)
        public static bool operator ==(ProperFraction a, ProperFraction b)
        {
            if (ReferenceEquals(a, null))
            {
                return ReferenceEquals(b, null);
            }
            return a.Equals(b);
        }

        public static bool operator !=(ProperFraction a, ProperFraction b)
        {
            return !(a == b);
        }

        public static bool operator >(ProperFraction a, ProperFraction b)
        {
            return a.ToDouble() > b.ToDouble();
        }

        public static bool operator <(ProperFraction a, ProperFraction b)
        {
            return a.ToDouble() < b.ToDouble();
        }
        public static bool operator >=(ProperFraction a, ProperFraction b)
        {
            return a.ToDouble() >= b.ToDouble();
        }
        public static bool operator <=(ProperFraction a, ProperFraction b)
        {
            return a.ToDouble() <= b.ToDouble();
        }

        // 6. Overloaded Operators
        public static bool operator true(ProperFraction a)
        {
            return a.IntegerPart != 0 || a.Numerator != 0;
        }

        public static bool operator false(ProperFraction a)
        {
            return a.IntegerPart == 0 && a.Numerator == 0;
        }

        public static implicit operator ProperFraction(int value)
        {
            return new ProperFraction(value, 0, 1);
        }

        public static explicit operator int(ProperFraction f)
        {
            return f.IntegerPart;
        }

        public static explicit operator double(ProperFraction f)
        {
            return f.ToDouble();
        }

        // 7. Public Methods (Overrides & Parse)
        public override bool Equals(object? obj)
        {
            if (obj == null || !(obj is ProperFraction))
            {
                return false;
            }

            ProperFraction other = (ProperFraction)obj;
            return this.IntegerPart == other.IntegerPart &&
                   this.Numerator == other.Numerator &&
                   this.Denominator == other.Denominator;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(IntegerPart, Numerator, Denominator);
        }

        public override string ToString()
        {
            if (IntegerPart == 0 && Numerator == 0)
            {
                return "0";
            }
            if (IntegerPart == 0)
            {
                return $"{Numerator}/{Denominator}";
            }
            if (Numerator == 0)
            {
                return $"{IntegerPart}";
            }
            return $"{IntegerPart} {Numerator}/{Denominator}";
        }

        public static ProperFraction Parse(string s)
        {
            try
            {
                if (s.Contains(' '))
                {
                    string[] parts = s.Split(' ');
                    int integer = int.Parse(parts[0]);
                    string[] fracParts = parts[1].Split('/');
                    int num = int.Parse(fracParts[0]);
                    int den = int.Parse(fracParts[1]);
                    return new ProperFraction(integer, num, den);
                }
                else if (s.Contains('/'))
                {
                    string[] fracParts = s.Split('/');
                    int num = int.Parse(fracParts[0]);
                    int den = int.Parse(fracParts[1]);
                    return new ProperFraction(0, num, den);
                }
                else
                {
                    int integer = int.Parse(s);
                    return new ProperFraction(integer, 0, 1);
                }
            }
            catch (Exception ex)
            {
                throw new FormatException("Invalid fraction format.", ex);
            }
        }

        // 8. Private Helper Methods
        private (int num, int den) ToImproper()
        {
            int num;
            if (integerPart < 0)
            {
                num = (integerPart * denominator) - numerator;
            }
            else
            {
                num = (integerPart * denominator) + numerator;
            }
            return (num, denominator);
        }

        private static ProperFraction FromImproper(int num, int den)
        {
            return new ProperFraction(0, num, den);
        }

        private static int GCD(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        private void Normalize()
        {
            if (integerPart < 0)
            {
                numerator = (integerPart * denominator) - numerator;
            }
            else
            {
                numerator = (integerPart * denominator) + numerator;
            }
            integerPart = 0;

            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }

            int gcd = GCD(numerator, denominator);
            if (gcd > 1)
            {
                numerator /= gcd;
                denominator /= gcd;
            }

            integerPart = numerator / denominator;
            numerator = numerator % denominator;

            if (integerPart < 0 && numerator < 0)
            {
                numerator = Math.Abs(numerator);
            }
        }

        private double ToDouble()
        {
            var (num, den) = ToImproper();
            return (double)num / den;
        }
    }
}