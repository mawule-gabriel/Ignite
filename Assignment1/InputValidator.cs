using System;

namespace Assignment1
{
    public static class InputValidator
    {
        public static string ReadNonEmptyString(string prompt)
        {
            string input = "";

            while (string.IsNullOrWhiteSpace(input))
            {
                Console.Write(prompt);
                input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    Console.WriteLine("Name cannot be empty. Try again.\n");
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
    }
}
