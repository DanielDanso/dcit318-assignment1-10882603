using System;

namespace GradeCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            bool repeat;
            do
            {
                Console.Clear();
                Console.Write("Enter a numeric grade (0–100): ");
                string input = Console.ReadLine();

                if (!int.TryParse(input, out int grade) || grade < 0 || grade > 100)
                {
                    Console.WriteLine("Invalid input. Please enter an integer between 0 and 100.");
                }
                else
                {
                    string letter = GetLetterGrade(grade);
                    Console.WriteLine($"Numeric Grade: {grade}  →  Letter Grade: {letter}");
                }

                Console.WriteLine();
                Console.Write("Calculate another grade? (Y/N): ");
                string answer = Console.ReadLine().Trim().ToUpper();
                repeat = (answer == "Y");
            }
            while (repeat);

            Console.WriteLine("DAN DAN DAN!");
        }

        static string GetLetterGrade(int grade)
        {
            if (grade >= 90) return "A";
            else if (grade >= 80) return "B";
            else if (grade >= 70) return "C";
            else if (grade >= 60) return "D";
            else return "F";
        }
    }
}
