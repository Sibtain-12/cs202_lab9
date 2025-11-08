using System;
using System.Collections.Generic;

namespace LoopsAndFunctions
{
    class LoopDemo
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("For loop (1..10):");
            for (int i = 1; i <= 10; i++)
                Console.Write(i + (i < 10 ? " " : "\n"));

            Console.WriteLine("Foreach loop (1..10):");
            int[] numbers = new int[10];
            for (int i = 0; i < 10; i++) numbers[i] = i + 1;
            foreach (int n in numbers)
                Console.Write(n + (n < 10 ? " " : "\n"));

            string line;
            do
            {
                Console.Write("Enter a non-negative integer for factorial or 'exit': ");
                line = Console.ReadLine();
                if (line == null) break;
                if (!line.Equals("exit", StringComparison.OrdinalIgnoreCase))
                {
                    if (int.TryParse(line, out int v) && v >= 0)
                        Console.WriteLine($"factorial({v}) = {Factorial(v)}");
                    else
                        Console.WriteLine("Please enter a valid non-negative integer.");
                }
            } while (!line.Equals("exit", StringComparison.OrdinalIgnoreCase));
        }

        // static as recommended when invoked from Main without instantiation
        public static long Factorial(int n)
        {
            long res = 1;
            for (int i = 2; i <= n; i++) res *= i;
            return res;
        }
    }
}
