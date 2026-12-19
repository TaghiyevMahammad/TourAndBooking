using System.Text;
using Domain.Models;
using Service.Helpers.Constants;
using Service.Helpers.Enums;
using Service.Helpers.Exceptions;
using TourAndBooking.Controllers;
using TourAndBooking.Helpers;

Console.OutputEncoding = Encoding.UTF8;

if (!Console.IsInputRedirected)
{
    Console.InputEncoding = Encoding.Unicode;
}

UserController userController = new UserController();
TourController tourController = new TourController();
BookingController bookingController = new BookingController();

User? currentUser = null;

while (true)
{
    if (currentUser == null)
    {
        ConsolePrinter.Menu(Messages.StartMenu);
        int? choice = ConsoleInput.ReadMenuChoice();

        if (choice == null)
        {
            continue;
        }

        Console.WriteLine();

        switch ((StartMenuOption)choice)
        {
            case StartMenuOption.Exit:
                ConsolePrinter.Success(Messages.Goodbye);
                return;
            case StartMenuOption.Register:
                Run(() => userController.Register());
                break;
            case StartMenuOption.Login:
                Run(() => currentUser = userController.Login());
                break;
            default:
                ConsolePrinter.Error(Messages.WrongChoice);
                break;
        }
    }
    else
    {
        ConsolePrinter.Menu(Messages.MainMenu);
        int? choice = ConsoleInput.ReadMenuChoice();

        if (choice == null)
        {
            continue;
        }

        switch ((MainMenuOption)choice)
        {
            case MainMenuOption.Logout:
                currentUser = null;
                ConsolePrinter.Success(Messages.LoggedOut);
                break;
            case MainMenuOption.Tours:
                ShowTourMenu();
                break;
            case MainMenuOption.Bookings:
                ShowBookingMenu();
                break;
            default:
                ConsolePrinter.Error(Messages.WrongChoice);
                break;
        }
    }
}

void ShowTourMenu()
{
    while (true)
    {
        ConsolePrinter.Menu(Messages.TourMenu);
        int? choice = ConsoleInput.ReadMenuChoice();

        if (choice == null)
        {
            continue;
        }

        if ((TourMenuOption)choice == TourMenuOption.Back)
        {
            return;
        }

        Console.WriteLine();

        switch ((TourMenuOption)choice)
        {
            case TourMenuOption.Create:
                Run(() => tourController.Create());
                break;
            case TourMenuOption.GetAll:
                Run(() => tourController.GetAll());
                break;
            case TourMenuOption.GetById:
                Run(() => tourController.GetById());
                break;
            case TourMenuOption.Update:
                Run(() => tourController.Update());
                break;
            case TourMenuOption.Delete:
                Run(() => tourController.Delete());
                break;
            case TourMenuOption.Search:
                Run(() => tourController.SearchTours());
                break;
            case TourMenuOption.Filter:
                Run(() => tourController.FilterTours());
                break;
            case TourMenuOption.AvailableSeats:
                Run(() => tourController.GetAvailableSeats());
                break;
            case TourMenuOption.MostBooked:
                Run(() => tourController.GetMostBookedTours());
                break;
            default:
                ConsolePrinter.Error(Messages.WrongChoice);
                break;
        }
    }
}

void ShowBookingMenu()
{
    while (true)
    {
        ConsolePrinter.Menu(Messages.BookingMenu);
        int? choice = ConsoleInput.ReadMenuChoice();

        if (choice == null)
        {
            continue;
        }

        if ((BookingMenuOption)choice == BookingMenuOption.Back)
        {
            return;
        }

        Console.WriteLine();

        switch ((BookingMenuOption)choice)
        {
            case BookingMenuOption.Create:
                Run(() => bookingController.Create());
                break;
            case BookingMenuOption.GetAll:
                Run(() => bookingController.GetAll());
                break;
            case BookingMenuOption.GetById:
                Run(() => bookingController.GetById());
                break;
            case BookingMenuOption.Update:
                Run(() => bookingController.Update());
                break;
            case BookingMenuOption.Delete:
                Run(() => bookingController.Delete());
                break;
            case BookingMenuOption.GetByTour:
                Run(() => bookingController.GetBookingsByTour());
                break;
            case BookingMenuOption.Search:
                Run(() => bookingController.SearchBookings());
                break;
            case BookingMenuOption.Filter:
                Run(() => bookingController.FilterBookings());
                break;
            case BookingMenuOption.Cancel:
                Run(() => bookingController.CancelBooking());
                break;
            default:
                ConsolePrinter.Error(Messages.WrongChoice);
                break;
        }
    }
}

void Run(Action action)
{
    try
    {
        action();
    }
    catch (NotFoundException ex)
    {
        ConsolePrinter.Error(ex.Message);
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
    catch (TourHasBookingsException ex)
    {
        ConsolePrinter.Error(ex.Message);
    }
    catch (NotEnoughSeatsException ex)
    {
        ConsolePrinter.Error(ex.Message);
    }
    catch (Exception ex)
    {
        ConsolePrinter.Error(Messages.UnexpectedError + ex.GetBaseException().Message);
    }

    ConsolePrinter.Pause(Messages.PressAnyKey);
}
