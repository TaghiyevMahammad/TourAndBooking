using Domain.Models;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Extensions;
using Service.Services;
using Service.Services.IServices;
using TourAndBooking.Helpers;

namespace TourAndBooking.Controllers
{
    public class BookingController
    {
        private readonly IBookingService _bookingService;
        private readonly ITourService _tourService;

        public BookingController()
        {
            _bookingService = new BookingService();
            _tourService = new TourService();
        }

        public void Create()
        {
            if (_tourService.GetAll().Count == 0)
            {
                ConsolePrinter.Warning(Messages.TourCreateFirst);
                return;
            }

            ShowTours();

            int tourId;

            do
            {
                tourId = ConsoleInput.ReadId(Messages.EnterTourId);
            }
            while (!TourExists(tourId));

            if (_tourService.GetAvailableSeats(tourId) == 0)
            {
                ConsolePrinter.Warning(Messages.TourIsFull);
                return;
            }

            string customerName;

            do
            {
                customerName = ConsoleInput.ReadText(Messages.EnterCustomerName, Messages.EmptyCustomerName);
            }
            while (!InputValidator.IsValid(() => _bookingService.ValidateCustomerName(customerName, tourId)));

            int seatCount;

            do
            {
                seatCount = ConsoleInput.ReadPositiveNumber(Messages.EnterSeatCount);
            }
            while (!InputValidator.IsValid(() => _bookingService.ValidateSeatCount(tourId, seatCount)));

            _bookingService.Create(tourId, customerName, seatCount);

            ConsolePrinter.Success(Messages.BookingCreated);
        }

        public void GetAll()
        {
            ShowList(_bookingService.GetAll(), Messages.BookingListEmpty);
        }

        public void GetById()
        {
            int id = ConsoleInput.ReadId(Messages.EnterBookingId);

            Booking booking = _bookingService.GetById(id);

            ConsolePrinter.Info(booking.ToInfo());
        }

        public void Update()
        {
            if (_bookingService.GetAll().Count == 0)
            {
                ConsolePrinter.Warning(Messages.BookingListEmpty);
                return;
            }

            GetAll();

            int id = ConsoleInput.ReadId(Messages.EnterBookingId);
            Booking booking = _bookingService.GetById(id);

            if (booking.Status == BookingStatus.Cancelled)
            {
                ConsolePrinter.Warning(Messages.CancelledBookingCannotChange);
                return;
            }

            ConsolePrinter.Info(Messages.SelectedItem);
            ConsolePrinter.Info(booking.ToInfo());
            ConsolePrinter.Warning(Messages.UpdateHint);

            ShowTours();

            int? tourId;

            while (true)
            {
                tourId = ConsoleInput.ReadOptionalId(Messages.EnterTourId);

                if (tourId == null)
                {
                    break;
                }

                int newTourId = tourId.Value;

                if (TourExists(newTourId)
                    && InputValidator.IsValid(() => _bookingService.ValidateCustomerName(booking.CustomerName, newTourId, id))
                    && InputValidator.IsValid(() => _bookingService.ValidateSeatCount(newTourId, 1, id)))
                {
                    break;
                }
            }

            int finalTourId = tourId ?? booking.TourId;

            string? customerName;

            do
            {
                customerName = ConsoleInput.ReadOptionalText(Messages.EnterCustomerName);
            }
            while (customerName != null && !InputValidator.IsValid(() => _bookingService.ValidateCustomerName(customerName, finalTourId, id)));

            int? seatCount;

            while (true)
            {
                seatCount = ConsoleInput.ReadOptionalPositiveNumber(Messages.EnterSeatCount);

                if (seatCount == null && tourId == null)
                {
                    break;
                }

                int seatsToCheck = seatCount ?? booking.SeatCount;

                if (InputValidator.IsValid(() => _bookingService.ValidateSeatCount(finalTourId, seatsToCheck, id)))
                {
                    break;
                }
            }

            if (tourId == null && customerName == null && seatCount == null)
            {
                ConsolePrinter.Warning(Messages.NothingChanged);
                return;
            }

            _bookingService.Update(
                id,
                tourId ?? booking.TourId,
                customerName ?? booking.CustomerName,
                seatCount ?? booking.SeatCount);

            ConsolePrinter.Success(Messages.BookingUpdated);
        }

        public void Delete()
        {
            if (_bookingService.GetAll().Count == 0)
            {
                ConsolePrinter.Warning(Messages.BookingListEmpty);
                return;
            }

            GetAll();

            int id = ConsoleInput.ReadId(Messages.EnterBookingId);
            Booking booking = _bookingService.GetById(id);

            ConsolePrinter.Info(Messages.SelectedItem);
            ConsolePrinter.Info(booking.ToInfo());

            if (!ConsoleInput.ReadYesNo(Messages.DeleteBookingQuestion))
            {
                ConsolePrinter.Warning(Messages.OperationCancelled);
                return;
            }

            _bookingService.Delete(id);

            ConsolePrinter.Success(Messages.BookingDeleted);
        }

        public void GetBookingsByTour()
        {
            if (_tourService.GetAll().Count == 0)
            {
                ConsolePrinter.Warning(Messages.TourListEmpty);
                return;
            }

            ShowTours();

            int tourId = ConsoleInput.ReadId(Messages.EnterTourId);

            ShowList(_bookingService.GetBookingsByTour(tourId), Messages.NothingFound);
        }

        public void SearchBookings()
        {
            string customerName = ConsoleInput.ReadText(Messages.EnterSearchCustomer, Messages.EmptySearchText);

            ShowList(_bookingService.SearchBookings(customerName), Messages.NothingFound);
        }

        public void FilterBookings()
        {
            BookingStatus? status = ConsoleInput.ReadOptionalStatus();
            DateTime? createdFrom = ConsoleInput.ReadOptionalDate(Messages.EnterCreatedFrom);
            DateTime? createdTo = ConsoleInput.ReadOptionalDate(Messages.EnterCreatedTo);
            bool ascending = ConsoleInput.ReadSortOrder();

            ShowList(_bookingService.FilterBookings(status, createdFrom, createdTo, ascending), Messages.NothingFound);
        }

        public void CancelBooking()
        {
            List<Booking> activeBookings = _bookingService.FilterBookings(BookingStatus.Active, null, null, true);

            if (activeBookings.Count == 0)
            {
                ConsolePrinter.Warning(Messages.NoActiveBookings);
                return;
            }

            ShowList(activeBookings, Messages.NoActiveBookings);

            int id = ConsoleInput.ReadId(Messages.EnterBookingId);
            Booking booking = _bookingService.GetById(id);

            ConsolePrinter.Info(Messages.SelectedItem);
            ConsolePrinter.Info(booking.ToInfo());

            if (booking.Status == BookingStatus.Cancelled)
            {
                ConsolePrinter.Warning(Messages.BookingAlreadyCancelled);
                return;
            }

            if (!ConsoleInput.ReadYesNo(Messages.CancelBookingQuestion))
            {
                ConsolePrinter.Warning(Messages.OperationCancelled);
                return;
            }

            _bookingService.CancelBooking(id);

            ConsolePrinter.Success(Messages.BookingCancelled + _tourService.GetAvailableSeats(booking.TourId));
        }

        private bool TourExists(int id)
        {
            try
            {
                _tourService.GetById(id);
                return true;
            }
            catch (NotFoundException ex)
            {
                ConsolePrinter.Error(ex.Message);
                return false;
            }
        }

        private void ShowTours()
        {
            foreach (Tour tour in _tourService.GetAll())
            {
                ConsolePrinter.Info(tour.ToInfo() + " | " + Messages.AvailableSeats + _tourService.GetAvailableSeats(tour.Id));
            }
        }

        private void ShowList(List<Booking> bookings, string emptyMessage)
        {
            if (bookings.Count == 0)
            {
                ConsolePrinter.Warning(emptyMessage);
                return;
            }

            foreach (Booking booking in bookings)
            {
                ConsolePrinter.Info(booking.ToInfo());
            }
        }
    }
}
