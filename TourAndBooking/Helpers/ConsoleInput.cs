using System.Globalization;
using System.Text;
using Domain.Models;
using Service.Helpers.Constants;
using Service.Helpers.Extensions;

namespace TourAndBooking.Helpers
{
    public static class ConsoleInput
    {
        private const string DateFormat = "dd.MM.yyyy";
        private const int MinYear = 2000;
        private const int MaxYear = 2100;

        public static string ReadLine()
        {
            string? input = Console.ReadLine();

            if (input == null)
            {
                ConsolePrinter.Success(Messages.Goodbye);
                Environment.Exit(0);
            }

            return input;
        }

        public static int? ReadMenuChoice()
        {
            Console.Write(Messages.ChooseOption);
            string input = ReadLine().Trim();

            if (!int.TryParse(input, NumberStyles.None, CultureInfo.InvariantCulture, out int choice))
            {
                ConsolePrinter.Error(Messages.WrongChoice);
                return null;
            }

            return choice;
        }

        public static string ReadText(string message, string errorMessage)
        {
            while (true)
            {
                Console.Write(message);
                string input = ReadLine();

                if (input.IsEmpty())
                {
                    ConsolePrinter.Error(errorMessage);
                    continue;
                }

                return input;
            }
        }

        public static string? ReadOptionalText(string message)
        {
            Console.Write(message);
            string input = ReadLine();

            if (input.IsEmpty())
            {
                return null;
            }

            return input;
        }

        public static string ReadPassword(string message)
        {
            Console.Write(message);

            if (Console.IsInputRedirected)
            {
                return ReadLine();
            }

            StringBuilder password = new StringBuilder();

            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return password.ToString();
                }

                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password.Remove(password.Length - 1, 1);
                        Console.Write("\b \b");
                    }

                    continue;
                }

                if (!char.IsControl(key.KeyChar))
                {
                    password.Append(key.KeyChar);
                    Console.Write("*");
                }
            }
        }

        public static int ReadId(string message)
        {
            while (true)
            {
                int? id = ReadOptionalId(message);

                if (id != null)
                {
                    return id.Value;
                }

                ConsolePrinter.Error(Messages.WrongIdFormat);
            }
        }

        public static int? ReadOptionalId(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = ReadLine();

                if (input.IsEmpty())
                {
                    return null;
                }

                if (IsPositiveNumber(input, out int id))
                {
                    return id;
                }

                ConsolePrinter.Error(Messages.WrongIdFormat);
            }
        }

        public static int ReadPositiveNumber(string message)
        {
            while (true)
            {
                int? number = ReadOptionalPositiveNumber(message);

                if (number != null)
                {
                    return number.Value;
                }

                ConsolePrinter.Error(Messages.WrongPositiveNumber);
            }
        }

        public static int? ReadOptionalPositiveNumber(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = ReadLine();

                if (input.IsEmpty())
                {
                    return null;
                }

                if (IsPositiveNumber(input, out int number))
                {
                    return number;
                }

                ConsolePrinter.Error(Messages.WrongPositiveNumber);
            }
        }

        public static decimal ReadPrice(string message)
        {
            while (true)
            {
                decimal? price = ReadOptionalPrice(message);

                if (price != null)
                {
                    return price.Value;
                }

                ConsolePrinter.Error(Messages.WrongPriceFormat);
            }
        }

        public static decimal? ReadOptionalPrice(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = ReadLine();

                if (input.IsEmpty())
                {
                    return null;
                }

                if (IsValidPrice(input, out decimal price))
                {
                    return price;
                }

                ConsolePrinter.Error(Messages.WrongPriceFormat);
            }
        }

        public static DateTime ReadDate(string message)
        {
            while (true)
            {
                DateTime? date = ReadOptionalDate(message);

                if (date != null)
                {
                    return date.Value;
                }

                ConsolePrinter.Error(Messages.WrongDateFormat);
            }
        }

        public static DateTime? ReadOptionalDate(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = ReadLine();

                if (input.IsEmpty())
                {
                    return null;
                }

                if (DateTime.TryParseExact(input.Trim(), DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date)
                    && date.Year >= MinYear
                    && date.Year <= MaxYear)
                {
                    return date;
                }

                ConsolePrinter.Error(Messages.WrongDateFormat);
            }
        }

        public static bool ReadSortOrder()
        {
            while (true)
            {
                Console.Write(Messages.EnterSortOrder);
                string input = ReadLine().Trim();

                if (input == "1")
                {
                    return true;
                }

                if (input == "2")
                {
                    return false;
                }

                ConsolePrinter.Error(Messages.WrongSortOrder);
            }
        }

        public static BookingStatus? ReadOptionalStatus()
        {
            while (true)
            {
                Console.Write(Messages.EnterStatus);
                string input = ReadLine().Trim();

                if (input == "")
                {
                    return null;
                }

                if (input == "1")
                {
                    return BookingStatus.Active;
                }

                if (input == "2")
                {
                    return BookingStatus.Cancelled;
                }

                ConsolePrinter.Error(Messages.WrongStatus);
            }
        }

        public static bool ReadYesNo(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = ReadLine().Trim().ToLower();

                if (input == "b" || input == "bəli" || input == "beli")
                {
                    return true;
                }

                if (input == "x" || input == "xeyr")
                {
                    return false;
                }

                ConsolePrinter.Error(Messages.WrongYesNo);
            }
        }

        private static bool IsPositiveNumber(string input, out int number)
        {
            if (!int.TryParse(input.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out number))
            {
                return false;
            }

            return number > 0;
        }

        private static bool IsValidPrice(string input, out decimal price)
        {
            input = input.Trim().Replace(',', '.');

            if (!decimal.TryParse(input, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out price))
            {
                return false;
            }

            if (price <= 0)
            {
                return false;
            }

            return decimal.Round(price, 2) == price;
        }
    }
}
