using Domain.Entities;
using Domain.Enums;

namespace Repository.Repositories.IRepositories
{
    public interface IBookingRepository
    {
        List<Booking> GetBookingsByTourId(int tourId);
        int GetBookedSeatsCount(int tourId, int bookingId);
        List<Booking> GetBookingsByUserId(User currentUser, params string[] includes);
        List<Booking> FilterBookings(Status status, string choise, params string[] includes);
        List<Booking> SearchBookings(string customerName, params string[] includes);
        bool HasActiveBooking(int userId, int tourId);
    }
}
