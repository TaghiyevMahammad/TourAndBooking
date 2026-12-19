using Domain.Models;
using Repository.Repositories;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Extensions;
using Service.Services.IServices;

namespace Service.Services
{
    public class BookingService : IBookingService
    {
        private const int MaxTextLength = 100;

        private readonly IBookingRepository _bookingRepository;
        private readonly ITourService _tourService;

        public BookingService()
        {
            _bookingRepository = new BookingRepository();
            _tourService = new TourService();
        }

        public void Create(int tourId, string customerName, int seatCount)
        {
            _tourService.GetById(tourId);
            ValidateCustomerName(customerName, tourId);
            ValidateSeatCount(tourId, seatCount);

            Booking booking = new Booking();
            booking.TourId = tourId;
            booking.CustomerName = customerName.Trim();
            booking.SeatCount = seatCount;
            booking.Status = BookingStatus.Active;
            booking.CreatedAt = DateTime.Now;

            _bookingRepository.Create(booking);
        }

        public void Update(int id, int tourId, string customerName, int seatCount)
        {
            Booking booking = GetById(id);

            if (booking.Status == BookingStatus.Cancelled)
            {
                throw new InvalidValueException(Messages.CancelledBookingCannotChange);
            }

            _tourService.GetById(tourId);
            ValidateCustomerName(customerName, tourId, id);
            ValidateSeatCount(tourId, seatCount, id);

            booking.TourId = tourId;
            booking.CustomerName = customerName.Trim();
            booking.SeatCount = seatCount;

            _bookingRepository.Update(booking);
        }

        public void Delete(int id)
        {
            Booking booking = GetById(id);

            _bookingRepository.Delete(booking);
        }

        public Booking GetById(int id)
        {
            Booking? booking = _bookingRepository.GetById(id);

            if (booking == null)
            {
                throw new NotFoundException(Messages.BookingNotFound);
            }

            return booking;
        }

        public List<Booking> GetAll()
        {
            return _bookingRepository.GetAll();
        }

        public List<Booking> GetBookingsByTour(int tourId)
        {
            _tourService.GetById(tourId);

            return _bookingRepository.GetByTour(tourId);
        }

        public List<Booking> SearchBookings(string customerName)
        {
            if (customerName.IsEmpty())
            {
                return GetAll();
            }

            return _bookingRepository.SearchByCustomerName(customerName.Trim());
        }

        public List<Booking> FilterBookings(BookingStatus? status, DateTime? createdFrom, DateTime? createdTo, bool ascending)
        {
            if (createdFrom > createdTo)
            {
                throw new InvalidValueException(Messages.WrongDateRange);
            }

            return _bookingRepository.Filter(status, createdFrom, createdTo, ascending);
        }

        public void CancelBooking(int bookingId)
        {
            Booking booking = GetById(bookingId);

            if (booking.Status == BookingStatus.Cancelled)
            {
                throw new InvalidValueException(Messages.BookingAlreadyCancelled);
            }

            booking.Status = BookingStatus.Cancelled;

            _bookingRepository.Update(booking);
        }

        public void ValidateCustomerName(string customerName, int tourId, int excludeBookingId = 0)
        {
            if (customerName.IsEmpty())
            {
                throw new EmptyValueException(Messages.EmptyCustomerName);
            }

            if (!customerName.HasLetter())
            {
                throw new InvalidValueException(Messages.CustomerNameMustHaveLetter);
            }

            foreach (char symbol in customerName)
            {
                if (char.IsDigit(symbol))
                {
                    throw new InvalidValueException(Messages.CustomerNameHasDigit);
                }

                if (!char.IsLetter(symbol) && symbol != ' ' && symbol != '-' && symbol != '\'')
                {
                    throw new InvalidValueException(Messages.CustomerNameInvalidSymbol);
                }
            }

            if (customerName.Trim().Length > MaxTextLength)
            {
                throw new InvalidValueException(Messages.CustomerNameTooLong);
            }

            if (_bookingRepository.HasActiveBooking(tourId, customerName.Trim(), excludeBookingId))
            {
                throw new AlreadyExistsException(Messages.DuplicateBooking);
            }
        }

        public void ValidateSeatCount(int tourId, int seatCount, int excludeBookingId = 0)
        {
            if (seatCount <= 0)
            {
                throw new InvalidValueException(Messages.SeatCountMustBePositive);
            }

            Tour tour = _tourService.GetById(tourId);

            int availableSeats = tour.Capacity - _bookingRepository.GetActiveSeatCount(tourId, excludeBookingId);

            if (seatCount > availableSeats)
            {
                throw new NotEnoughSeatsException(Messages.NotEnoughSeats + availableSeats);
            }
        }
    }
}
