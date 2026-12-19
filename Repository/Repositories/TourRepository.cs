using Domain.Models;
using Repository.Data;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class TourRepository : BaseRepository<Tour>, ITourRepository
    {
        public List<Tour> Search(string keyword)
        {
            using AppDbContext context = new AppDbContext();

            return context.Tours
                .Where(t => t.Name.Contains(keyword) || t.Destination.Contains(keyword))
                .ToList();
        }

        public List<Tour> Filter(string? destination, decimal? minPrice, decimal? maxPrice, DateTime? startFrom, DateTime? startTo, bool ascending)
        {
            using AppDbContext context = new AppDbContext();

            IQueryable<Tour> query = context.Tours;

            if (destination != null)
            {
                query = query.Where(t => t.Destination.Contains(destination));
            }

            if (minPrice != null)
            {
                query = query.Where(t => t.Price >= minPrice);
            }

            if (maxPrice != null)
            {
                query = query.Where(t => t.Price <= maxPrice);
            }

            if (startFrom != null)
            {
                DateTime from = startFrom.Value.Date;
                query = query.Where(t => t.StartDate >= from);
            }

            if (startTo != null)
            {
                DateTime nextDay = startTo.Value.Date.AddDays(1);
                query = query.Where(t => t.StartDate < nextDay);
            }

            if (ascending)
            {
                query = query.OrderBy(t => t.Price);
            }
            else
            {
                query = query.OrderByDescending(t => t.Price);
            }

            return query.ToList();
        }

        public List<MostBookedTour> GetMostBooked(int topCount)
        {
            using AppDbContext context = new AppDbContext();

            var results = context.Tours
                .Select(t => new
                {
                    t.Name,
                    BookedSeats = t.Bookings.Where(b => b.Status == BookingStatus.Active).Sum(b => b.SeatCount)
                })
                .Where(r => r.BookedSeats > 0)
                .OrderByDescending(r => r.BookedSeats)
                .Take(topCount)
                .ToList();

            List<MostBookedTour> mostBookedTours = new List<MostBookedTour>();

            foreach (var result in results)
            {
                MostBookedTour mostBookedTour = new MostBookedTour();
                mostBookedTour.TourName = result.Name;
                mostBookedTour.BookedSeats = result.BookedSeats;

                mostBookedTours.Add(mostBookedTour);
            }

            return mostBookedTours;
        }
    }
}
