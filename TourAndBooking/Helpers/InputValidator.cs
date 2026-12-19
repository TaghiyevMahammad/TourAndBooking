using Service.Helpers.Exceptions;

namespace TourAndBooking.Helpers
{
    public static class InputValidator
    {
        public static bool IsValid(Action validate)
        {
            try
            {
                validate();
                return true;
            }
            catch (EmptyValueException ex)
            {
                ConsolePrinter.Error(ex.Message);
            }
            catch (InvalidValueException ex)
            {
                ConsolePrinter.Error(ex.Message);
            }
            catch (AlreadyExistsException ex)
            {
                ConsolePrinter.Error(ex.Message);
            }
            catch (NotEnoughSeatsException ex)
            {
                ConsolePrinter.Error(ex.Message);
            }
            catch (NotFoundException ex)
            {
                ConsolePrinter.Error(ex.Message);
            }

            return false;
        }
    }
}
