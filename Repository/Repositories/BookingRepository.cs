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

        public Booking? GetByTourId(int tourId)
        {
            return _context.Bookings.FirstOrDefault(b => b.TourId == tourId);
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
        public bool HasActiveBooking(int userId, int tourId)
        {
            return _context.Bookings.Any(b => b.UserId == userId && b.TourId == tourId && b.Status == Status.Active);
        }

    }
}
