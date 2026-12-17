namespace Service.Helpers.Exceptions
{
    public class NotEnoughSeatsException : Exception
    {
        public NotEnoughSeatsException(string message) : base(message)
        {
        }
    }
}
