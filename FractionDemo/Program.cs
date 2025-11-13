using FractionLibrary;
using System;

namespace FractionDemo
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("--- Lab 2 Demonstration (Proper Fraction) ---");

            Console.WriteLine("\n--- Constructors and ToString() Demonstration ---");
            ProperFraction f1 = new ProperFraction(1, 1, 2);
            ProperFraction f2 = new ProperFraction(0, 6, 4);
            ProperFraction f3 = new ProperFraction(2, 0, 1);

            Console.WriteLine($"f1 = {f1}");
            Console.WriteLine($"f2 (created as 6/4) = {f2}");
            Console.WriteLine($"f3 = {f3}");

            Console.WriteLine("\n--- Arithmetic ---");
            ProperFraction sum = f1 + f3;
            Console.WriteLine($"{f1} + {f3} = {sum}");

            ProperFraction diff = f1 - f3;
            Console.WriteLine($"{f1} - {f3} = {diff}");

            ProperFraction mult = f1 * f3;
            Console.WriteLine($"{f1} * {f3} = {mult}");

            ProperFraction div = f1 / f3;
            Console.WriteLine($"{f1} / {f3} = {div}");

            Console.WriteLine("\n--- Operations with integer ---");
            ProperFraction fPlusInt = f1 + 5;
            Console.WriteLine($"{f1} + 5 = {fPlusInt}");

            ProperFraction intMultF = 3 * f1;
            Console.WriteLine($"3 * {f1} = {intMultF}");

            Console.WriteLine("\n--- Comparisons ---");
            Console.WriteLine($"f1 ({f1}) == f2 ({f2}) : {f1 == f2}");
            Console.WriteLine($"f1 ({f1}) != f3 ({f3}) : {f1 != f3}");
            Console.WriteLine($"f1 ({f1}) > f3 ({f3})  : {f1 > f3}");
            Console.WriteLine($"f1 ({f1}) <= f3 ({f3}) : {f1 <= f3}");

            Console.WriteLine("\n--- true / false (is fraction zero?) ---");
            ProperFraction zero = new ProperFraction();
            if (f1)
            {
                Console.WriteLine($"Fraction f1 ({f1}) is interpreted as 'true'");
            }
            if (zero)
            {
            }
            else
            {
                Console.WriteLine($"Fraction zero ({zero}) is interpreted as 'false'");
            }
            {
                Console.WriteLine($"Fraction zero ({zero}) is interpreted as 'false'");
            }

            Console.WriteLine("\n--- Type Casting ---");
            ProperFraction fromInt = 5;
            Console.WriteLine($"ProperFraction fromInt = 5; (implicit) -> fromInt = {fromInt}");

            double d = (double)f1;
            Console.WriteLine($"double d = (double)f1; (explicit) -> d = {d}");

            int i = (int)f1;
            Console.WriteLine($"int i = (int)f1; (explicit) -> i = {i}");

            Console.WriteLine("\n--- Normalization and Error Handling ---");
            ProperFraction fNegative = new ProperFraction(-2, 1, 3);
            Console.WriteLine($"fNegative (created as -2 1/3) = {fNegative}");

            try
            {
                Console.Write("Attempting to create fraction with 0 denominator: ");
                ProperFraction fError = new ProperFraction(1, 1, 0);
                Console.WriteLine(fError);
            }
            catch (Exception e)
            {
                Console.WriteLine($"CAUGHT: {e.Message}");
            }

            try
            {
                Console.Write($"Attempting to divide {f1} by 0: ");
                ProperFraction fDivZero = f1 / zero;
                Console.WriteLine(fDivZero);
            }
            catch (Exception e)
            {
                Console.WriteLine($"CAUGHT: {e.Message}");
            }
        }
    }
}