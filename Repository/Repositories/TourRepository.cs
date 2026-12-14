using Domain.Entities;
using Microsoft.EntityFrameworkCore;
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

        public bool ExistsTour(Tour tour)
        {
            return _context.Tours.Any(t => t.Id != tour.Id
            && t.Name == tour.Name 
            && t.Destination == tour.Destination 
            && t.StartDate.Date == tour.StartDate.Date 
            && t.Price == tour.Price 
            && t.Capacity == tour.Capacity);
        }
        public void SoftDeleteTour(Tour tour)
        {
            tour.IsDeleted = true;
            _context.Tours.Update(tour);
            _context.SaveChanges();
        }
        public List<Tour> GetToursByCreatorId(int creatorId, params string[] includes)
        {
            IQueryable<Tour> query = _context.Tours.Where(t => t.CreatedByUserId == creatorId && !t.IsDeleted);
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
            return query.ToList();
        }
        public List<Tour> GetActiveTours(params string[] includes)
        {
            IQueryable<Tour> query = _context.Tours.Where(t => !t.IsDeleted);

            foreach (var include in includes)
            {
                query = query.Include(include);
            }
            return query.ToList();
        }
    }
}
    