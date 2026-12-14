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
            //if (tour.Capacity is null)
            //    throw new InvalidOperationException("Capacity is not set.");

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
            if(HasActiveBooking(booking.UserId, booking.TourId))
            {
                throw new InvalidOperationException("You already have an active booking for this tour.");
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

        //public void UpdateBooking(int? id, Booking booking)
        //{
        //    if(id is null)
        //    {
        //        throw new ArgumentNullException(nameof(id));
        //    }
        //    var tour = _unitOfWork.TourRepository.GetById(booking.TourId);

        //    if (tour is null)
        //        throw new ArgumentException("Tour not found.");
        //    if(booking.Status == Status.Cancelled)
        //    {
        //        throw new InvalidOperationException("Cannot update a cancelled booking.");
        //    }
        //    //if (tour.Capacity is null)
        //    //    throw new InvalidOperationException("Capacity is not set.");

        //    int bookedSeats = GetBookedSeatsCount(booking.TourId);

        //    int availableSeats = tour.Capacity - bookedSeats;
        //    var existingBooking = _unitOfWork.BookingRepository.GetById((int)id);
        //    if (existingBooking is null)
        //    {
        //        throw new ArgumentException("Booking not found", nameof(id));
        //    }
        //    availableSeats += existingBooking.SeatCount;
        //    if (booking.SeatCount <= 0)
        //        throw new ArgumentException("Invalid seat count.");

        //    if (booking.SeatCount > availableSeats)
        //        throw new InvalidOperationException(
        //            $"Only {availableSeats} seats are available.");
        

        //    _unitOfWork.BookingRepository.Update(booking);
        //    _unitOfWork.SaveChange();
        //}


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

            int availableSeats = tour.Capacity - bookedSeats
                                 + existingBooking.SeatCount;

            if (booking.SeatCount > availableSeats)
                throw new InvalidOperationException(
                    $"You can book a maximum of {availableSeats} seats.");

            existingBooking.SeatCount = booking.SeatCount;
            _unitOfWork.BookingRepository.Update(existingBooking);
            _unitOfWork.SaveChange();
        }

        public int GetBookedSeatsCount(int tourId, int bookingId)//tutulmus yerler sayisi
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
    }
}
