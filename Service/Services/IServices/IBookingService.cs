using Domain.Entities;
using Domain.Enums;

namespace Service.Services.IServices
{
    public interface IBookingService
    {
        void AddBooking(Booking booking);
        void UpdateBooking(int? id, Booking booking);
        void MoveBooking(int bookingId, int newTourId, int userId);
        void CancelBooking(int? id);
        void ActivateBooking(int? id);
        List<Booking> GetAllBookings(params string[] includes);
        Booking? GetBookingById(int? id, params string[] includes);
        List<Booking> GetBookingsByUserId(User currentUser, params string[] includes);
        List<Booking> GetBookingsByTourId(int tourId);
        int GetBookedSeatsCount(int tourId, int bookingId);
        List<Booking> FilterBookings(Status status, string choise, params string[] includes);
        List<Booking> SearchBookings(string customerName, params string[] includes);
        bool HasActiveBooking(int userId, int tourId);
    }
}
