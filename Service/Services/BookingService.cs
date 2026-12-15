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

            if (HasActiveBooking(booking.UserId, booking.TourId))
            {
                throw new InvalidOperationException("You already have an active booking for this tour.");
            }
            int bookedSeats = GetBookedSeatsCount(booking.TourId, booking.Id);

            int availableSeats = tour.Capacity - bookedSeats;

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
            if(booking.Status == Status.Cancelled)
            {
                throw new InvalidOperationException("Booking is already cancelled.");
            }
            booking.Status = Status.Cancelled;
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
            if(HasActiveBooking(booking.UserId, booking.TourId))
            {
                throw new InvalidOperationException("You already have an active booking for this tour.");
            }
            if(booking.Status == Status.Active)
            {
                throw new InvalidOperationException("Booking is already active.");
            }
            booking.Status = Status.Active;
            _unitOfWork.SaveChange();
        }
        public List<Booking> GetAllBookings(params string[] includes)
        {
            return _unitOfWork.BookingRepository.GetAll(includes);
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
            if (id is null)
                throw new ArgumentNullException(nameof(id));

            if (booking is null)
            {
                throw new ArgumentNullException(nameof(booking));
            }

            var existingBooking = _unitOfWork.BookingRepository.GetById(id.Value);

            if (existingBooking is null)
                throw new ArgumentException("Booking not found.", nameof(id));

            if (existingBooking.Status == Status.Cancelled)
                throw new InvalidOperationException("Cannot update a cancelled booking.");

            if (booking.SeatCount <= 0)
                throw new ArgumentException("Invalid seat count.");

            var tour = _unitOfWork.TourRepository.GetById(existingBooking.TourId);

            if (tour is null)
                throw new ArgumentException("Tour not found.");

            int bookedSeats = GetBookedSeatsCount(existingBooking.TourId, existingBooking.Id);

            int availableSeats = tour.Capacity - bookedSeats;

            if (booking.SeatCount > availableSeats)
                throw new InvalidOperationException(
                    $"You can book a maximum of {availableSeats} seats.");

            existingBooking.SeatCount = booking.SeatCount;
            existingBooking.TotalPrice = booking.TotalPrice;
            _unitOfWork.BookingRepository.Update(existingBooking);
            _unitOfWork.SaveChange();
        }
        public void MoveBooking(int bookingId, int newTourId, int userId)
        {
            var existingBooking = _unitOfWork.BookingRepository.GetById(bookingId);

            if (existingBooking is null || existingBooking.UserId != userId)
            {
                throw new InvalidOperationException(
                    "Booking not found or you do not have permission.");
            }

            if (existingBooking.Status != Status.Active)
            {
                throw new InvalidOperationException("Only active bookings can be moved.");
            }

            if (existingBooking.TourId == newTourId)
            {
                throw new InvalidOperationException("Please choose a different tour.");
            }

            var newTour = _unitOfWork.TourRepository.GetById(newTourId);

            if (newTour is null || newTour.IsDeleted || newTour.StartDate <= DateTime.Now)
            {
                throw new InvalidOperationException("The selected tour is unavailable.");
            }

            if (HasActiveBooking(userId, newTourId))
            {
                throw new InvalidOperationException(
                    "You already have an active booking for this tour.");
            }

            int availableSeats = newTour.Capacity - GetBookedSeatsCount(newTourId, 0);

            if (existingBooking.SeatCount > availableSeats)
            {
                throw new InvalidOperationException(
                    $"Only {availableSeats} seats are available on the selected tour.");
            }

            var newBooking = new Booking
            {
                TourId = newTourId,
                UserId = userId,
                CustomerName = existingBooking.CustomerName,
                SeatCount = existingBooking.SeatCount,
                TotalPrice = newTour.Price * existingBooking.SeatCount,
                Status = Status.Active
            };

            existingBooking.Status = Status.Cancelled;
            _unitOfWork.BookingRepository.Add(newBooking);
            _unitOfWork.SaveChange();
        }
        public int GetBookedSeatsCount(int tourId, int bookingId)
        {
            return _unitOfWork.BookingRepository.GetBookedSeatsCount(tourId, bookingId);
        }
        public bool HasActiveBooking(int userId, int tourId)
        {
            if(userId <= 0)
            {
                throw new ArgumentException("Invalid user ID.", nameof(userId));
            }
            if(tourId <= 0)
            {
                throw new ArgumentException("Invalid tour ID.", nameof(tourId));
            }
            return _unitOfWork.BookingRepository.HasActiveBooking(userId, tourId);
        }
        public List<Booking> GetBookingsByUserId(User currentUser, params string[] includes)
        {
            if(currentUser is null)
            {
                throw new ArgumentNullException(nameof(currentUser));
            }

            return _unitOfWork.BookingRepository.GetBookingsByUserId(currentUser, includes);
        }

    }
}
