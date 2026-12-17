using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Repositories.IRepositories;
using static Microsoft.EntityFrameworkCore.EF;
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
        public List<Tour> SearchTours(string keyword)
        {
            return _context.Tours
                .Where(t => !t.IsDeleted && (t.Name.Contains(keyword) || t.Destination.Contains(keyword)))
                .ToList();
        }
        public List<Tour> FilterTours(string? choice, string? tourName, params string[] includes)//choise is asc or desc for sorting by price, tourName is for filtering by name
        {
            IQueryable<Tour> query = _context.Tours.Where(t => !t.IsDeleted);
            
            if (string.Equals(choice?.Trim(), "desc", StringComparison.OrdinalIgnoreCase))
            {
                query = query.OrderByDescending(t => t.Price);
            }
            else
            {
                query = query.OrderBy(t => t.Price);
            }
            
            if (!string.IsNullOrEmpty(tourName))
            {
                string keyword = tourName.Trim();
                query = query.Where(t => t.Name.Contains(keyword));
            }
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
            return query.ToList();
        }
        public int GetAvailableSeats(int tourId)
        {
            var tour = _context.Tours.FirstOrDefault(t => t.Id == tourId && !t.IsDeleted);
            if (tour == null)
            {
                throw new ArgumentException("Tour not found", nameof(tourId));
            }
            int bookedSeats = _context.Bookings.Where(b => b.TourId == tourId && b.Status == Status.Active)
                                                .Sum(b => b.SeatCount);

            return tour.Capacity - bookedSeats;
        }
        public List<Tour> GetMostBookedTours(int topCount, params string[] includes)
        {
            
            IQueryable<Tour> query = _context.Tours.Where(t => !t.IsDeleted);
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
            return query.OrderByDescending(t => t.Bookings
            .Where(b => b.Status == Status.Active)
            .Sum(b => (int?)b.SeatCount) ?? 0).ThenBy(t => t.Id) 
            .Take(topCount)
            .ToList();


        }
        public List<Tour> GetMostBookedToursWithPercent(int topCount, params string[] includes)
        {
            IQueryable<Tour> query = _context.Tours.Where(t => !t.IsDeleted);

            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return query
                .OrderByDescending(t => t.Capacity > 0
                    ? (t.Bookings
                        .Where(b => b.Status == Status.Active)
                        .Sum(b => (int?)b.SeatCount) ?? 0) * 100m / t.Capacity
                    : 0m)
                .Take(topCount)
                .ToList();
        }
    }
}