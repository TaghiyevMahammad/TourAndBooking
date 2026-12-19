using System.Text;
using Domain.Models;
using Service.Helpers.Constants;
using Service.Helpers.Enums;
using Service.Helpers.Exceptions;
using TourAndBooking.Helpers;

namespace TourAndBooking.Controllers
{
    public class MenuController
    {
        private readonly UserController _userController;
        private readonly TourController _tourController;
        private readonly BookingController _bookingController;
        private User? _currentUser;

        public MenuController()
        {
            _userController = new UserController();
            _tourController = new TourController();
            _bookingController = new BookingController();
        }

        public void Start()
        {
            Console.OutputEncoding = Encoding.UTF8;

            if (!Console.IsInputRedirected)
            {
                Console.InputEncoding = Encoding.Unicode;
            }

            while (true)
            {
                if (_currentUser == null)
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
                            Run(() => _userController.Register());
                            break;
                        case StartMenuOption.Login:
                            Run(() => _currentUser = _userController.Login());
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
                            _currentUser = null;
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
        }

        private void ShowTourMenu()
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
                        Run(() => _tourController.Create());
                        break;
                    case TourMenuOption.GetAll:
                        Run(() => _tourController.GetAll());
                        break;
                    case TourMenuOption.GetById:
                        Run(() => _tourController.GetById());
                        break;
                    case TourMenuOption.Update:
                        Run(() => _tourController.Update());
                        break;
                    case TourMenuOption.Delete:
                        Run(() => _tourController.Delete());
                        break;
                    case TourMenuOption.Search:
                        Run(() => _tourController.SearchTours());
                        break;
                    case TourMenuOption.Filter:
                        Run(() => _tourController.FilterTours());
                        break;
                    case TourMenuOption.AvailableSeats:
                        Run(() => _tourController.GetAvailableSeats());
                        break;
                    case TourMenuOption.MostBooked:
                        Run(() => _tourController.GetMostBookedTours());
                        break;
                    default:
                        ConsolePrinter.Error(Messages.WrongChoice);
                        break;
                }
            }
        }

        private void ShowBookingMenu()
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
                        Run(() => _bookingController.Create());
                        break;
                    case BookingMenuOption.GetAll:
                        Run(() => _bookingController.GetAll());
                        break;
                    case BookingMenuOption.GetById:
                        Run(() => _bookingController.GetById());
                        break;
                    case BookingMenuOption.Update:
                        Run(() => _bookingController.Update());
                        break;
                    case BookingMenuOption.Delete:
                        Run(() => _bookingController.Delete());
                        break;
                    case BookingMenuOption.GetByTour:
                        Run(() => _bookingController.GetBookingsByTour());
                        break;
                    case BookingMenuOption.Search:
                        Run(() => _bookingController.SearchBookings());
                        break;
                    case BookingMenuOption.Filter:
                        Run(() => _bookingController.FilterBookings());
                        break;
                    case BookingMenuOption.Cancel:
                        Run(() => _bookingController.CancelBooking());
                        break;
                    default:
                        ConsolePrinter.Error(Messages.WrongChoice);
                        break;
                }
            }
        }

        private void Run(Action action)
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
    }
}
