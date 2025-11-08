using System;

namespace BasicOps
{
    class Calculator
    {
        public static void Main(string[] args)
        {
            Console.Write("Enter first number: ");
            if (!double.TryParse(Console.ReadLine(), out double x))
            {
                Console.WriteLine("Invalid input for first number.");
                return;
            }

            Console.Write("Enter second number: ");
            if (!double.TryParse(Console.ReadLine(), out double y))
            {
                Console.WriteLine("Invalid input for second number.");
                return;
            }

            double add = x + y;
            double sub = x - y;
            double mul = x * y;
            string div = y != 0 ? (x / y).ToString() : "Division by zero not allowed";

            Console.WriteLine($"Addition: {add}");
            Console.WriteLine($"Subtraction: {sub}");
            Console.WriteLine($"Multiplication: {mul}");
            Console.WriteLine($"Division: {div}");

            if (((long)Math.Round(add)) % 2 == 0)
                Console.WriteLine("Sum (rounded) is even.");
            else
                Console.WriteLine("Sum (rounded) is odd.");
        }
    }
}
