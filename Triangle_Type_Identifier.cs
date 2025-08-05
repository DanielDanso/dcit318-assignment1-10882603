using System;

namespace TriangleTypeIdentifier
{
    class Program
    {
        static void Main(string[] args)
        {
            bool repeat;
            do
            {
                Console.Clear();
                Console.WriteLine("Enter the three side lengths of a triangle:");

                double a = ReadPositiveDouble("Side 1: ");
                double b = ReadPositiveDouble("Side 2: ");
                double c = ReadPositiveDouble("Side 3: ");

                if (!IsValidTriangle(a, b, c))
                {
                    Console.WriteLine("The given sides do not form a valid triangle.");
                }
                else
                {
                    string type = GetTriangleType(a, b, c);
                    Console.WriteLine($"Triangle type: {type}");
                }

                Console.WriteLine();
                Console.Write("Classify another triangle? (Y/N): ");
                repeat = Console.ReadLine().Trim().ToUpper() == "Y";
            }
            while (repeat);

            Console.WriteLine("DONE DONE!");
        }

        static double ReadPositiveDouble(string prompt)
        {
            double value;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (double.TryParse(input, out value) && value > 0)
                    return value;

                Console.WriteLine("Invalid input. Please enter a positive number.");
            }
        }

        static bool IsValidTriangle(double a, double b, double c)
        {
            return (a + b > c) && (a + c > b) && (b + c > a);
        }

        static string GetTriangleType(double a, double b, double c)
        {
            if (a == b && b == c)
                return "Equilateral";
            else if (a == b || b == c || a == c)
                return "Isosceles";
            else
                return "Scalene";
        }
    }
}
