namespace Domain.Models
{
    public class Tour : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Destination { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public decimal Price { get; set; }
        public int Capacity { get; set; }
        public List<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
