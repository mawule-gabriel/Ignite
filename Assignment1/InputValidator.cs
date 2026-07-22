using System;

namespace Assignment1
{
    public static class InputValidator
    {
        public static string ReadNonEmptyString(string prompt)
        {
            string input = "";

            bool valid = false;

            while (!valid)
            {
                Console.Write(prompt);
                input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    Console.WriteLine("Name cannot be empty. Try again.\n");
                else if (IsAllDigits(input.Trim()))
                    Console.WriteLine("Name cannot be just numbers. Try again.");
                else
                    valid = true;
            }

            return input;
        }

        public static int ReadIntInRange(string prompt, int min, int max)
        {
            int value = 0;
            bool valid = false;

            while (!valid)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                valid = int.TryParse(input, out value) && value >= min && value <= max;

                if (!valid)
                    Console.WriteLine($"Invalid input. Enter a number between {min} and {max}");
            }

            return value;
        }

        public static int ReadPositiveInt(string prompt)
        {
            int value = 0;
            bool valid = false;

            while (!valid)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                valid = int.TryParse(input, out value) && value > 0;

                if (!valid)
                    Console.WriteLine("Invalid input. Enter a number greater then zero");
            }

            return value;
        }
        private static bool IsAllDigits(string s)
        {
            foreach (char c in s)
            {
                if (!char.IsDigit(c))
                    return false;
            }

            return true;
        }
    }
}
