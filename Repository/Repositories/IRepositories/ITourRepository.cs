using Domain.Models;

namespace Repository.Repositories.IRepositories
{
    public interface ITourRepository : IBaseRepository<Tour>
    {
        List<Tour> Search(string keyword);
        List<Tour> Filter(string? destination, decimal? minPrice, decimal? maxPrice, DateTime? startFrom, DateTime? startTo, bool ascending);
        List<MostBookedTour> GetMostBooked(int topCount);
    }
}
