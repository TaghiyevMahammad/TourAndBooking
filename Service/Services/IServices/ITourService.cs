using Domain.Models;

namespace Service.Services.IServices
{
    public interface ITourService
    {
        void Create(string name, string destination, DateTime startDate, decimal price, int capacity);
        void Update(int id, string name, string destination, DateTime startDate, decimal price, int capacity);
        void Delete(int id);
        Tour GetById(int id);
        List<Tour> GetAll();
        List<Tour> SearchTours(string keyword);
        List<Tour> FilterTours(string? destination, decimal? minPrice, decimal? maxPrice, DateTime? startFrom, DateTime? startTo, bool ascending);
        int GetAvailableSeats(int tourId);
        List<MostBookedTour> GetMostBookedTours(int topCount);
        void ValidateName(string name);
        void ValidateDestination(string destination, int tourId = 0);
        void ValidateStartDate(DateTime startDate, DateTime? oldStartDate = null);
        void ValidatePrice(decimal price);
        void ValidateCapacity(int capacity, int tourId = 0);
    }
}
