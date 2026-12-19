using Domain.Models;

namespace Repository.Repositories.IRepositories
{
    public interface IBookingRepository : IBaseRepository<Booking>
    {
        List<Booking> GetByTour(int tourId);
        List<Booking> SearchByCustomerName(string customerName);
        List<Booking> Filter(BookingStatus? status, DateTime? createdFrom, DateTime? createdTo, bool ascending);
        int GetActiveSeatCount(int tourId, int excludeBookingId = 0);
        bool HasActiveBooking(int tourId, string customerName, int excludeBookingId = 0);
    }
}
