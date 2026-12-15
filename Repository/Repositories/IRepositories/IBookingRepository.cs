using Domain.Entities;

namespace Repository.Repositories.IRepositories
{
    public interface IBookingRepository
    {
        Booking? GetByTourId(int tourId);
        int GetBookedSeatsCount(int tourId, int bookingId);
        List<Booking> GetBookingsByUserId(User currentUser, params string[] includes);
        void CancelBooking(int? id);
        void ActivateBooking(int? id);
        bool HasActiveBooking(int userId, int tourId);
    }
}
