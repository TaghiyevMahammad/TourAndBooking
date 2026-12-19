namespace TourAndBooking.Helpers
{
    public static class ConsolePrinter
    {
        public static void Success(string message)
        {
            Print(message, ConsoleColor.Green);
        }

        public static void Error(string message)
        {
            Print(message, ConsoleColor.Red);
        }

        public static void Warning(string message)
        {
            Print(message, ConsoleColor.Yellow);
        }

        public static void Info(string message)
        {
            Print(message, ConsoleColor.White);
        }

        public static void Menu(string message)
        {
            Print(message, ConsoleColor.Cyan);
        }

        public static void Pause(string message)
        {
            Console.WriteLine();
            Print(message, ConsoleColor.DarkGray);

            if (Console.IsInputRedirected)
            {
                Console.ReadLine();
                return;
            }

            Console.ReadKey(true);
        }

        private static void Print(string message, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ResetColor();
        }
    }
}
