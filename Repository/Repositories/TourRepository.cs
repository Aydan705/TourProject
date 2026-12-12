using Domain.Entities;
using Repository.Data;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class TourRepository : BaseRepository<Tour> , ITourRepository
    {
        private readonly AppDbContext _context;
        public TourRepository(AppDbContext context)  : base(context)
        {
            _context = context;
        }

    }
}
