// a class to handle getting cli input.

namespace CIS207.Input
{
    internal class GetInput
    {

        public static int AsInt(string prompt)
        {
            while (true)
            {
                Console.Write($"{prompt}: ");
                string input = Console.ReadLine() ?? "";

                if (int.TryParse(input, out int value))
                    return value;

                Console.WriteLine("Invalid number. Please enter a valid integer.");
            }
        }

        public static int AsInt(string prompt, int min, int max)
        {
            while (true)
            {
                int value = AsInt($"{prompt} ({min} - {max})");

                if (value >= min && value <= max)
                    return value;

                Console.WriteLine($"Value must be between {min} and {max}.");
            }
        }


        public static double AsDouble(string prompt)
        {
            while (true)
            {
                Console.Write($"{prompt}: ");
                string input = Console.ReadLine() ?? "";

                if (double.TryParse(input, out double value))
                    return value;

                Console.WriteLine("Invalid number. Please enter a valid decimal value.");
            }
        }

        public static double AsDouble(string prompt, int min, int max)
        {
            while (true)
            {
                double value = AsDouble($"{prompt} ({min} - {max})");

                if (value >= min && value <= max)
                    return value;

                Console.WriteLine($"Value must be between {min} and {max}.");
            }
        }


        public static decimal AsDecimal(string prompt)
        {
            while (true)
            {
                Console.Write($"{prompt}: ");
                string input = Console.ReadLine() ?? "";

                if (decimal.TryParse(input, out decimal value))
                    return value;

                Console.WriteLine("Invalid number. Please enter a valid decimal value.");
            }
        }

        public static decimal AsDecimal(string prompt, int min, int max)
        {
            while (true)
            {
                decimal value = AsDecimal($"{prompt} ({min} - {max})");

                if (value >= min && value <= max)
                    return value;

                Console.WriteLine($"Value must be between {min} and {max}.");
            }
        }


        public static string AsString(string prompt)
        {
            while (true)
            {
                Console.Write($"{prompt}: ");
                string input = Console.ReadLine() ?? "";

                if (!string.IsNullOrWhiteSpace(input))
                    return input;

                Console.WriteLine("Input cannot be empty. Please try again.");
            }
        }
    }
}
