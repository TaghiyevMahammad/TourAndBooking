using Domain.Models;

namespace Service.Services.IServices
{
    public interface IBookingService
    {
        void Create(int tourId, string customerName, int seatCount);
        void Update(int id, int tourId, string customerName, int seatCount);
        void Delete(int id);
        Booking GetById(int id);
        List<Booking> GetAll();
        List<Booking> GetBookingsByTour(int tourId);
        List<Booking> SearchBookings(string customerName);
        List<Booking> FilterBookings(BookingStatus? status, DateTime? createdFrom, DateTime? createdTo, bool ascending);
        void CancelBooking(int bookingId);
        void ValidateCustomerName(string customerName, int tourId, int excludeBookingId = 0);
        void ValidateSeatCount(int tourId, int seatCount, int excludeBookingId = 0);
    }
}
