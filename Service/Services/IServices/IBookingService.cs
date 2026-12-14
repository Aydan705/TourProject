using Domain.Entities;

namespace Service.Services.IServices
{
    public interface IBookingService
    {
         void AddBooking(Booking booking);
        void UpdateBooking(int? id, Booking booking);
        //void DeleteBooking(int? id);
        void CancelBooking(int? id);
        void ActivateBooking(int? id);
        List<Booking> GetAllBookings(params string[] includes);
        Booking? GetBookingById(int? id, params string[] includes);
        //List<Booking> GetAllBookingsWith();
        List<Booking> GetBookingsByUserId(User currentUser, params string[] includes);
        int GetBookedSeatsCount(int tourId, int bookingId);
        bool HasActiveBooking(int userId, int tourId);
    }
}
