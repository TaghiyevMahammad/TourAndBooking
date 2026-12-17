namespace Service.Helpers.Extensions
{
    public static class StringExtensions
    {
        public static bool IsEmpty(this string text)
        {
            return string.IsNullOrWhiteSpace(text);
        }

        public static bool HasLetter(this string text)
        {
            foreach (char symbol in text)
            {
                if (char.IsLetter(symbol))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
