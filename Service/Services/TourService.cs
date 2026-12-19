using Domain.Models;
using Repository.Repositories;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Extensions;
using Service.Services.IServices;

namespace Service.Services
{
    public class TourService : ITourService
    {
        private const int MaxTextLength = 100;
        private const decimal MaxPrice = 99999999.99m;

        private readonly ITourRepository _tourRepository;
        private readonly IBookingRepository _bookingRepository;

        public TourService()
        {
            _tourRepository = new TourRepository();
            _bookingRepository = new BookingRepository();
        }

        public void Create(string name, string destination, DateTime startDate, decimal price, int capacity)
        {
            ValidateName(name);
            ValidateDestination(destination);
            ValidateStartDate(startDate);
            ValidatePrice(price);
            ValidateCapacity(capacity);

            Tour tour = new Tour();
            tour.Name = name.Trim();
            tour.Destination = destination.Trim();
            tour.StartDate = startDate;
            tour.Price = price;
            tour.Capacity = capacity;

            _tourRepository.Create(tour);
        }

        public void Update(int id, string name, string destination, DateTime startDate, decimal price, int capacity)
        {
            Tour tour = GetById(id);

            ValidateName(name);
            ValidateDestination(destination, id);
            ValidateStartDate(startDate, tour.StartDate);
            ValidatePrice(price);
            ValidateCapacity(capacity, id);

            tour.Name = name.Trim();
            tour.Destination = destination.Trim();
            tour.StartDate = startDate;
            tour.Price = price;
            tour.Capacity = capacity;

            _tourRepository.Update(tour);
        }

        public void Delete(int id)
        {
            Tour tour = GetById(id);

            if (_bookingRepository.GetByTour(id).Count > 0)
            {
                throw new TourHasBookingsException(Messages.TourHasBookings);
            }

            _tourRepository.Delete(tour);
        }

        public Tour GetById(int id)
        {
            Tour? tour = _tourRepository.GetById(id);

            if (tour == null)
            {
                throw new NotFoundException(Messages.TourNotFound);
            }

            return tour;
        }

        public List<Tour> GetAll()
        {
            return _tourRepository.GetAll();
        }

        public List<Tour> SearchTours(string keyword)
        {
            if (keyword.IsEmpty())
            {
                return GetAll();
            }

            return _tourRepository.Search(keyword.Trim());
        }

        public List<Tour> FilterTours(string? destination, decimal? minPrice, decimal? maxPrice, DateTime? startFrom, DateTime? startTo, bool ascending)
        {
            if (minPrice > maxPrice)
            {
                throw new InvalidValueException(Messages.WrongPriceRange);
            }

            if (startFrom > startTo)
            {
                throw new InvalidValueException(Messages.WrongDateRange);
            }

            return _tourRepository.Filter(destination?.Trim(), minPrice, maxPrice, startFrom, startTo, ascending);
        }

        public int GetAvailableSeats(int tourId)
        {
            Tour tour = GetById(tourId);

            return tour.Capacity - _bookingRepository.GetActiveSeatCount(tourId);
        }

        public List<MostBookedTour> GetMostBookedTours(int topCount)
        {
            if (topCount <= 0)
            {
                throw new InvalidValueException(Messages.TopCountMustBePositive);
            }

            return _tourRepository.GetMostBooked(topCount);
        }

        public void ValidateName(string name)
        {
            if (name.IsEmpty())
            {
                throw new EmptyValueException(Messages.EmptyName);
            }

            if (!name.HasLetter())
            {
                throw new InvalidValueException(Messages.NameMustHaveLetter);
            }

            if (name.Trim().Length > MaxTextLength)
            {
                throw new InvalidValueException(Messages.NameTooLong);
            }
        }

        public void ValidateDestination(string destination, int tourId = 0)
        {
            if (destination.IsEmpty())
            {
                throw new EmptyValueException(Messages.EmptyDestination);
            }

            if (!destination.HasLetter())
            {
                throw new InvalidValueException(Messages.DestinationMustHaveLetter);
            }

            foreach (char symbol in destination)
            {
                if (char.IsDigit(symbol))
                {
                    throw new InvalidValueException(Messages.DestinationHasDigit);
                }

                if (!char.IsLetter(symbol) && symbol != ' ' && symbol != '-' && symbol != '\'')
                {
                    throw new InvalidValueException(Messages.DestinationInvalidSymbol);
                }
            }

            if (destination.Trim().Length > MaxTextLength)
            {
                throw new InvalidValueException(Messages.DestinationTooLong);
            }

            if (tourId == 0)
            {
                return;
            }

            Tour tour = GetById(tourId);

            bool isChanged = destination.Trim().ToLower() != tour.Destination.ToLower();

            if (isChanged && _bookingRepository.GetActiveSeatCount(tourId) > 0)
            {
                throw new InvalidValueException(Messages.DestinationCannotChange);
            }
        }

        public void ValidateStartDate(DateTime startDate, DateTime? oldStartDate = null)
        {
            if (startDate == oldStartDate)
            {
                return;
            }

            if (startDate.Date < DateTime.Today)
            {
                throw new InvalidValueException(Messages.StartDateInPast);
            }
        }

        public void ValidatePrice(decimal price)
        {
            if (price <= 0)
            {
                throw new InvalidValueException(Messages.PriceMustBePositive);
            }

            if (price > MaxPrice)
            {
                throw new InvalidValueException(Messages.PriceTooBig);
            }
        }

        public void ValidateCapacity(int capacity, int tourId = 0)
        {
            if (capacity <= 0)
            {
                throw new InvalidValueException(Messages.CapacityMustBePositive);
            }

            if (tourId == 0)
            {
                return;
            }

            int bookedSeats = _bookingRepository.GetActiveSeatCount(tourId);

            if (capacity < bookedSeats)
            {
                throw new InvalidValueException(Messages.CapacityTooSmall + bookedSeats);
            }
        }
    }
}
