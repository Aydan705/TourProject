using Domain.Entities;
using Domain.Enums;
using Repository.Repositories.IRepositories;
using Service.Services.IServices;

namespace Service.Services
{
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _unitOfWork;
        public BookingService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public void AddBooking(Booking booking)
        {
            var tour = _unitOfWork.TourRepository.GetById(booking.TourId);

            if (tour is null)
                throw new ArgumentException("Tour not found.");

            if (tour.Capacity is null)
                throw new InvalidOperationException("Capacity is not set.");

            int bookedSeats = GetBookedSeatsCount(booking.TourId);

            int availableSeats = tour.Capacity.Value - bookedSeats;

            if (booking.SeatCount <= 0)
                throw new ArgumentException("Invalid seat count.");

            if (booking.SeatCount > availableSeats)
                throw new InvalidOperationException(
                    $"Only {availableSeats} seats are available.");

            _unitOfWork.BookingRepository.Add(booking);
            _unitOfWork.SaveChange();
        }
        public void CancelBooking(int? id)
        {
            if (id is null)
            {
                throw new ArgumentNullException(nameof(id));
            }
            var booking = _unitOfWork.BookingRepository.GetById((int)id);
            if (booking is null)
            {
                throw new ArgumentException("Booking not found", nameof(id));
            }
            _unitOfWork.BookingRepository.CancelBooking(id);
            _unitOfWork.SaveChange();
        }
        public void ActivateBooking(int? id)
        {
            if (id is null)
            {
                throw new ArgumentNullException(nameof(id));
            }
            var booking = _unitOfWork.BookingRepository.GetById((int)id);
            if (booking is null)
            {
                throw new ArgumentException("Booking not found", nameof(id));
            }
            _unitOfWork.BookingRepository.ActivateBooking(id);
            _unitOfWork.SaveChange();
        }
        public List<Booking> GetAllBookings(params string[] includes)
        {
            return _unitOfWork.BookingRepository.GetAll(includes);
        }

        public List<Booking> GetAllBookingsWith()
        {
            return _unitOfWork.BookingRepository.GetAllWith();
        }

        public Booking? GetBookingById(int? id, params string[] includes)
        {
            if(id is null)
            {
                throw new ArgumentNullException(nameof(id));
            }
            var booking = _unitOfWork.BookingRepository.GetById((int)id, includes);
            if (booking is null)
            {
                throw new ArgumentException("Booking not found", nameof(id));
            }
            return booking;
        }

        public void UpdateBooking(int? id, Booking booking)
        {
            var tour = _unitOfWork.TourRepository.GetById(booking.TourId);

            if (tour is null)
                throw new ArgumentException("Tour not found.");

            if (tour.Capacity is null)
                throw new InvalidOperationException("Capacity is not set.");

            int bookedSeats = GetBookedSeatsCount(booking.TourId);

            int availableSeats = tour.Capacity.Value - bookedSeats;

            if (booking.SeatCount <= 0)
                throw new ArgumentException("Invalid seat count.");

            if (booking.SeatCount > availableSeats)
                throw new InvalidOperationException(
                    $"Only {availableSeats} seats are available.");
            if (id is null)
            {
                throw new ArgumentNullException(nameof(id));
            }
            var existingBooking = _unitOfWork.BookingRepository.GetById((int)id);
            if (existingBooking is null)
            {
                throw new ArgumentException("Booking not found", nameof(id));
            }
            _unitOfWork.BookingRepository.Update(booking);
            _unitOfWork.SaveChange();
        }
        public int GetBookedSeatsCount(int tourId)//tutulmus yerler sayisi
        {
            return _unitOfWork.BookingRepository.GetBookedSeatsCount(tourId);
        }
    }
}
