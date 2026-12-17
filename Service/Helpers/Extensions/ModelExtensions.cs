using Domain.Models;

namespace Service.Helpers.Extensions
{
    public static class ModelExtensions
    {
        public static string ToInfo(this Tour tour)
        {
            return $"Id: {tour.Id} | Ad: {tour.Name} | İstiqamət: {tour.Destination} | Başlama tarixi: {tour.StartDate:dd.MM.yyyy} | Qiymət: {tour.Price:0.00} AZN | Tutum: {tour.Capacity}";
        }

        public static string ToInfo(this Booking booking)
        {
            return $"Id: {booking.Id} | Tur: {booking.Tour.Name} | Müştəri: {booking.CustomerName} | Yer sayı: {booking.SeatCount} | Status: {booking.Status} | Yaradılma tarixi: {booking.CreatedAt:dd.MM.yyyy HH:mm}";
        }

        public static string ToInfo(this MostBookedTour tour)
        {
            return $"Tur: {tour.TourName} | Tutulmuş yer: {tour.BookedSeats}";
        }
    }
}
