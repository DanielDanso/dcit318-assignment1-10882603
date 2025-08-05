using System;

namespace TicketPriceCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            bool repeat;
            do
            {
                Console.Clear();
                Console.Write("Enter your age: ");
                string input = Console.ReadLine();

                if (!int.TryParse(input, out int age) || age < 0)
                {
                    Console.WriteLine("Invalid input. Please enter a non-negative integer for age.");
                }
                else
                {
                    decimal price = GetTicketPrice(age);
                    Console.WriteLine($"Age: {age}  →  Ticket Price: GHC {price:F2}");
                }

                Console.WriteLine();
                Console.Write("Calculate another ticket price? (Y/N): ");
                string answer = Console.ReadLine().Trim().ToUpper();
                repeat = (answer == "Y");
            }
            while (repeat);

            Console.WriteLine("Thank you—Have fun!");
        }

        static decimal GetTicketPrice(int age)
        {
            const decimal fullPrice = 10m;
            const decimal discountPrice = 7m;

            if (age <= 12 || age >= 65)
                return discountPrice;
            else
                return fullPrice;
        }
    }
}
