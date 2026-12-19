using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class BookingRepository : BaseRepository<Booking>, IBookingRepository
    {
        public override Booking? GetById(int id)
        {
            using AppDbContext context = new AppDbContext();

            return context.Bookings.Include(b => b.Tour).FirstOrDefault(b => b.Id == id);
        }

        public override List<Booking> GetAll()
        {
            using AppDbContext context = new AppDbContext();

            return context.Bookings.Include(b => b.Tour).ToList();
        }

        public List<Booking> GetByTour(int tourId)
        {
            using AppDbContext context = new AppDbContext();

            return context.Bookings.Include(b => b.Tour).Where(b => b.TourId == tourId).ToList();
        }

        public List<Booking> SearchByCustomerName(string customerName)
        {
            using AppDbContext context = new AppDbContext();

            return context.Bookings.Include(b => b.Tour).Where(b => b.CustomerName.Contains(customerName)).ToList();
        }

        public List<Booking> Filter(BookingStatus? status, DateTime? createdFrom, DateTime? createdTo, bool ascending)
        {
            using AppDbContext context = new AppDbContext();

            IQueryable<Booking> query = context.Bookings.Include(b => b.Tour);

            if (status != null)
            {
                BookingStatus statusValue = status.Value;
                query = query.Where(b => b.Status == statusValue);
            }

            if (createdFrom != null)
            {
                DateTime from = createdFrom.Value.Date;
                query = query.Where(b => b.CreatedAt >= from);
            }

            if (createdTo != null)
            {
                DateTime nextDay = createdTo.Value.Date.AddDays(1);
                query = query.Where(b => b.CreatedAt < nextDay);
            }

            if (ascending)
            {
                query = query.OrderBy(b => b.SeatCount);
            }
            else
            {
                query = query.OrderByDescending(b => b.SeatCount);
            }

            return query.ToList();
        }

        public int GetActiveSeatCount(int tourId, int excludeBookingId = 0)
        {
            using AppDbContext context = new AppDbContext();

            return context.Bookings
                .Where(b => b.TourId == tourId && b.Status == BookingStatus.Active && b.Id != excludeBookingId)
                .Sum(b => b.SeatCount);
        }

        public bool HasActiveBooking(int tourId, string customerName, int excludeBookingId = 0)
        {
            using AppDbContext context = new AppDbContext();

            return context.Bookings.Any(b => b.TourId == tourId
                && b.Status == BookingStatus.Active
                && b.CustomerName == customerName
                && b.Id != excludeBookingId);
        }
    }
}
