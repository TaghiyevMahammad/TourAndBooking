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
            Validate(name, destination, price, capacity);

            if (startDate.Date < DateTime.Today)
            {
                throw new InvalidValueException(Messages.StartDateInPast);
            }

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

            Validate(name, destination, price, capacity);

            if (startDate != tour.StartDate && startDate.Date < DateTime.Today)
            {
                throw new InvalidValueException(Messages.StartDateInPast);
            }

            int bookedSeats = _bookingRepository.GetActiveSeatCount(id);

            if (capacity < bookedSeats)
            {
                throw new InvalidValueException(Messages.CapacityTooSmall + bookedSeats);
            }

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

        private void Validate(string name, string destination, decimal price, int capacity)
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

            if (destination.IsEmpty())
            {
                throw new EmptyValueException(Messages.EmptyDestination);
            }

            if (!destination.HasLetter())
            {
                throw new InvalidValueException(Messages.DestinationMustHaveLetter);
            }

            if (destination.Trim().Length > MaxTextLength)
            {
                throw new InvalidValueException(Messages.DestinationTooLong);
            }

            if (price <= 0)
            {
                throw new InvalidValueException(Messages.PriceMustBePositive);
            }

            if (price > MaxPrice)
            {
                throw new InvalidValueException(Messages.PriceTooBig);
            }

            if (capacity <= 0)
            {
                throw new InvalidValueException(Messages.CapacityMustBePositive);
            }
        }
    }
}
