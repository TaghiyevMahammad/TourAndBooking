namespace Domain.Models
{
    public class Booking : BaseEntity
    {
        public int TourId { get; set; }
        public Tour Tour { get; set; } = null!;
        public string CustomerName { get; set; } = null!;
        public int SeatCount { get; set; }
        public BookingStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
