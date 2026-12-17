using Domain.Constants;
using Domain.Entities;
using Domain.Enums;
using Repository.Repositories.IRepositories;
using Service.Helpers.Exceptions;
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
            ValidateTotalPrice(booking.TotalPrice);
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
            if(booking.Status == Status.Active)
            {
                throw new InvalidOperationException("Booking is already active.");
            }
            if(HasActiveBooking(booking.UserId, booking.TourId))
            {
                throw new InvalidOperationException("You already have an active booking for this tour.");
            }
            var tour = _unitOfWork.TourRepository.GetById(booking.TourId);

            if (tour is null || tour.IsDeleted)
            {
                throw new InvalidOperationException("This tour is no longer available.");
            }

            if (tour.StartDate.Date < DateTime.Today)
            {
                throw new InvalidOperationException("Cannot activate a booking for a past tour.");
            }

            int bookedSeats = GetBookedSeatsCount(tour.Id, 0);
            int availableSeats = tour.Capacity - bookedSeats;

            if (booking.SeatCount > availableSeats)
            {
                throw new InvalidOperationException(
                    $"Only {availableSeats} seats are available.");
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
                throw new KeyNotFoundException("Booking not found.");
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

            if (tour.StartDate.Date < DateTime.Today)
            {
                throw new InvalidOperationException(
                    "Cannot change the seat count for a past tour.");
            }

            int bookedSeats = GetBookedSeatsCount(existingBooking.TourId, existingBooking.Id);

            int availableSeats = tour.Capacity - bookedSeats;

            if (booking.SeatCount > availableSeats)
                throw new InvalidOperationException($"You can book a maximum of {availableSeats} seats.");
            //ValidateTotalPrice(booking.TotalPrice);
            //existingBooking.SeatCount = booking.SeatCount;
            //existingBooking.TotalPrice = booking.TotalPrice;
            int seatDifference = booking.SeatCount - existingBooking.SeatCount;

            if (seatDifference == 0)
            {
                return;
            }
            decimal newTotalPrice;
            if (seatDifference > 0)
            {
                newTotalPrice = existingBooking.TotalPrice + seatDifference * tour.Price;
            }
            else
            {
                decimal previousPricePerSeat =
                    existingBooking.TotalPrice / existingBooking.SeatCount;

                newTotalPrice = Math.Round(previousPricePerSeat * booking.SeatCount, 2, MidpointRounding.AwayFromZero);
            }

            ValidateTotalPrice(newTotalPrice);

            existingBooking.SeatCount = booking.SeatCount;
            existingBooking.TotalPrice = newTotalPrice;
            _unitOfWork.BookingRepository.Update(existingBooking);
            _unitOfWork.SaveChange();
        }
        public void MoveBooking(int bookingId, int newTourId, int userId)
        {
            var existingBooking = _unitOfWork.BookingRepository.GetById(bookingId, nameof(Booking.Tour));
            if (existingBooking is null || existingBooking.UserId != userId)
            {
                throw new InvalidOperationException("Booking not found or you do not have permission.");
            }

            if (existingBooking.Status != Status.Active)
            {
                throw new InvalidOperationException("Only active bookings can be moved.");
            }
            if (existingBooking.Tour.StartDate.Date < DateTime.Today)
            {
                throw new InvalidOperationException(
                    "Cannot move a booking from a past tour.");
            }
            if (existingBooking.TourId == newTourId)
            {
                throw new BookingDestinationException("Please choose a different tour.");
            }
            var newTour = _unitOfWork.TourRepository.GetById(newTourId);

            if (newTour is null)
            {
                throw new KeyNotFoundException("Tour not found.");
            }

            if (newTour.IsDeleted || newTour.StartDate.Date < DateTime.Today)
            {
                throw new BookingDestinationException("The selected tour is unavailable.");
            }

            if (HasActiveBooking(userId, newTourId))
            {
                throw new BookingDestinationException("You already have an active booking for this tour.");
            }

            int availableSeats = newTour.Capacity - GetBookedSeatsCount(newTourId, 0);

            if (existingBooking.SeatCount > availableSeats)
            {
                throw new BookingDestinationException($"Only {availableSeats} seats are available on the selected tour.");
            }
            decimal totalPrice = newTour.Price * existingBooking.SeatCount;
            ValidateTotalPrice(totalPrice);
            var newBooking = new Booking
            {
                TourId = newTourId,
                UserId = userId,
                CustomerName = existingBooking.CustomerName,
                SeatCount = existingBooking.SeatCount,
                TotalPrice = totalPrice,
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
        public List<Booking> GetBookingsByTourId(int tourId)
        {
            if (tourId <= 0)
            {
                throw new ArgumentException("Invalid tour ID.", nameof(tourId));
            }
            return _unitOfWork.BookingRepository.GetBookingsByTourId(tourId);
        }
        public List<Booking> FilterBookings(Status status, string choise, params string[] includes)
        {
            if (string.IsNullOrWhiteSpace(choise))
            {
                throw new ArgumentException("Choice cannot be null or empty.", nameof(choise));
            }
            return _unitOfWork.BookingRepository.FilterBookings(status, choise, includes);
        }
        public List<Booking> SearchBookings(string customerName, params string[] includes)
        {
            if (string.IsNullOrWhiteSpace(customerName))
            {
                throw new ArgumentException("Customer name cannot be null or empty.", nameof(customerName));
            }
            return _unitOfWork.BookingRepository.SearchBookings(customerName, includes);
        }
        private static void ValidateTotalPrice(decimal totalPrice)
        {
            if (totalPrice > PriceLimits.MaxAmount)
            {
                throw new InvalidOperationException(
                    "The total booking price exceeds the allowed maximum.");
            }
        }
    }
}
