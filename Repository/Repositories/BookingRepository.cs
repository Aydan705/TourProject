using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class BookingRepository : BaseRepository<Booking>, IBookingRepository
    {
        private readonly AppDbContext _context;
        public BookingRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public List<Booking> GetBookingsByTourId(int tourId)
        {
            return _context.Bookings.Where(b => b.TourId == tourId).ToList();
        }
         
        public int GetBookedSeatsCount(int tourId, int bookingId)
        {
            return _context.Bookings
                .Where(b => b.TourId == tourId && b.Status == Status.Active && b.Id != bookingId)
                .Sum(b => b.SeatCount);
        }
        public List<Booking> GetBookingsByUserId(User currentUser, params string[] includes)
        {
            IQueryable<Booking> query = _context.Bookings
                .Where(b => b.UserId == currentUser.Id);

            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return query.ToList();
        }
        public List<Booking> FilterBookings(Status status, string choise, params string[] includes)//choise is asc or desc
        {
            IQueryable<Booking> query = _context.Bookings
                .Where(b => b.Status == status);
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
            if (choise.ToLower() == "asc")
            {
                query = query.OrderBy(b => b.SeatCount).ThenBy(b => b.Id);
            }
            else if (choise.ToLower() == "desc")
            {
                query = query.OrderByDescending(b => b.SeatCount).ThenBy(b => b.Id);
            }
            return query.ToList();
        }
        public List<Booking> SearchBookings(string customerName, params string[] includes)
        {
            IQueryable<Booking> query = _context.Bookings.Where(b => b.CustomerName.Contains(customerName));
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
            return query.ToList();
        }
        public bool HasActiveBooking(int userId, int tourId)
        {
            return _context.Bookings.Any(b => b.UserId == userId && b.TourId == tourId && b.Status == Status.Active);
        }

    }
}
