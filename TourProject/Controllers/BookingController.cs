using Domain.Entities;
using Repository.Data;
using Repository.Repositories;
using Repository.Repositories.IRepositories;
using Service.Services;
using Service.Services.IServices;

namespace TourProject.Controllers
{
    public class BookingController
    {
        private readonly IBookingService _bookingService;
        private readonly ITourService _tourService;
        private readonly IUserService _userService;
        public BookingController()
        {
            IUnitOfWork unitOfWork = new UnitOfWork(new AppDbContext());
            _bookingService = new BookingService(unitOfWork);
            _tourService = new TourService(unitOfWork);
            _userService = new UserService(unitOfWork);
        }
        public void CreateBooking(User currentUser)
        {
            try
            {
                
                int tourId;
                while (true)
                {
                    Console.Write("Enter Tour ID: ");
                    if (int.TryParse(Console.ReadLine(), out int id))
                    {
                        if(id <= 0)
                        {
                            Console.WriteLine("Tour ID must be a positive integer. Please try again.");
                            continue;
                        }
                        var tour = _tourService.GetTourById(id);
                        if(tour == null)
                        {
                            Console.WriteLine("Tour not found. Please try again.");
                            continue;
                        }
                        if (tour.StartDate < DateTime.Now)
                        {
                            Console.WriteLine("Cannot book a tour that has already started. Please try again.");
                            continue;
                        }
                        if (tour.CreatedByUserId != currentUser.Id)
                        {
                            Console.WriteLine("You do not have permission to book this tour. Please try again.");
                            continue;
                        }
                        if (tour.IsDeleted)
                        {
                            Console.WriteLine("This tour has been deleted. Select another tour.");
                            continue;
                        }
                        tourId = id;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter a valid integer for Tour ID.");
                    }
                }
                if(_bookingService.HasActiveBooking(currentUser.Id, tourId))
                {
                    Console.WriteLine("You already have an active booking for this tour.");
                    return;
                }
                int seatCount;
                while (true)
                {
                    Console.Write("Enter Seat Count: ");
                    if (int.TryParse(Console.ReadLine(), out int count))
                    {
                        if (count <= 0)
                        {
                            Console.WriteLine("Seat count must be a positive integer. Please try again.");
                            continue;
                        }
                        if(_tourService.GetTourById(tourId).Capacity < count)
                        {
                            Console.WriteLine($"Not enough seats available. The tour has only {_tourService.GetTourById(tourId).Capacity} seats left. Please try again.");
                            continue;
                        }
                        seatCount = count;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter a valid integer for Seat Count.");
                    }
                }
                //Tour? tour = _tourService.GetTourById(TourId);
                //booking.TourId = (int)TourId;
                Booking booking = new Booking
                {
                    TourId = tourId,
                    UserId = currentUser.Id,
                    CustomerName = currentUser.FullName,
                    TotalPrice = _tourService.GetTourById(tourId).Price * seatCount,
                    SeatCount = seatCount
                };

                _bookingService.AddBooking(booking);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating booking: {ex.Message}");
            }
        }
        public void CancelBooking(User currentUser)
        {
            try
            {
                Console.Write("Enter Booking ID to cancel: ");
                if (int.TryParse(Console.ReadLine(), out int bookingId))
                {
                    if (_bookingService.GetBookingById(bookingId)?.UserId != currentUser.Id)
                    {
                        Console.WriteLine("Booking not found or you do not have permission to cancel this booking.");
                        return;
                    }
                    _bookingService.CancelBooking(bookingId);
                    Console.WriteLine("Booking cancelled successfully.");
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid integer for Booking ID.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error cancelling booking: {ex.Message}");
            }
        }
        public void ActivateBooking(User currentUser)
        {
            try
            {
                Console.Write("Enter Booking ID to activate: ");
                if (int.TryParse(Console.ReadLine(), out int bookingId))
                {
                    var booking = _bookingService.GetBookingById(bookingId);
                    if (booking is null)
                    {
                        Console.WriteLine("Booking not.");
                        return;
                    }
                    if(booking.UserId != currentUser.Id)
                    {
                        Console.WriteLine("You do not have permission to activate this booking.");
                        return;
                    }

                    var tour = _tourService.GetTourById(booking.TourId);

                    if (tour is null || tour.IsDeleted)
                    {
                        Console.WriteLine("This tour is no longer available.");
                        return;
                    }
                    int bookedSeats = _bookingService.GetBookedSeatsCount(tour.Id, 0);
                    int availableSeats = tour.Capacity - bookedSeats;

                    if (booking.SeatCount > availableSeats)
                    {
                        Console.WriteLine($"Only {availableSeats} seats are available.");
                        return;
                    }


                    _bookingService.ActivateBooking(bookingId);
                    Console.WriteLine("Booking activated successfully.");

                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid integer for Booking ID.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error activating booking: {ex.Message}");
            }
        }
        public void ListAllBookings(User currentUser)
        {
            try
            {

                var bookings = _bookingService.GetAllBookings("Tour", "User");
                
                if (bookings.Count == 0)
                {
                    Console.WriteLine("No bookings found.");
                    return;
                }
                foreach (var booking in bookings)
                {
                    Console.WriteLine("All your bookings:");
                    if(booking.UserId == currentUser.Id)
                    {
                        Console.WriteLine($"Booking ID: {booking.Id}, Tour ID: {booking.TourId}, Customer Name: {booking.CustomerName}, Seat Count: {booking.SeatCount}, Status: {booking.Status}, Tour Name: {booking.Tour.Name}");
                    }
                    //Console.WriteLine($"Booking ID: {booking.Id}, Tour ID: {booking.TourId}, User ID: {booking.UserId}, Customer Name: {booking.CustomerName}, Seat Count: {booking.SeatCount}, Status: {booking.Status}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error listing bookings: {ex.Message}");
            }
        }
        public void GetBookingById(User currentUser)
        {
            try
            {
                Console.Write("Enter Booking ID to view: ");
                if (int.TryParse(Console.ReadLine(), out int bookingId))
                {
                    var booking = _bookingService.GetBookingById(bookingId, "Tour", "User");
                    if (booking != null && booking.UserId == currentUser.Id)
                    {
                        Console.WriteLine($"Booking ID: {booking.Id}, Tour ID: {booking.TourId}, Customer Name: {booking.CustomerName}, Seat Count: {booking.SeatCount}, Status: {booking.Status}, Tour Name: {booking.Tour.Name}");
                    }
                    else
                    {
                        Console.WriteLine("Booking not found or you do not have permission to view this booking.");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid integer for Booking ID.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving booking: {ex.Message}");
            }
        }
        public void UpdateBooking(User currentUser)
        {
            try
            {
                int id;
                Booking? existingBooking;
                while (true)
                {
                    Console.Write("Enter Booking ID to update: ");
                    if (int.TryParse(Console.ReadLine(), out int bookingId))
                    {
                        existingBooking = _bookingService.GetBookingById(bookingId);
                        if (existingBooking == null || existingBooking.UserId != currentUser.Id)
                        {
                            Console.WriteLine("Booking not found or you do not have permission to update this booking.");
                            continue;
                        }
                        id = bookingId;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter a valid integer for Booking ID.");
                    }
                }
                int newSeatCount;
                decimal newTotalPrice;
                while (true)
                {
                    Console.Write("Enter new Seat Count: ");
                    string? input;
                    input = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(input))
                    {
                        Console.WriteLine("No changes made.");
                        return;
                    }
                    if (int.TryParse(input, out int seatCount))
                    {
                        if (seatCount <= 0)
                        {
                            Console.WriteLine("Seat count must be a positive integer. Please try again.");
                            continue;
                        }
                        //var existingBooking = _bookingService.GetBookingById(id);
                        var tour = _tourService.GetTourById(existingBooking.TourId);
                        if (tour.Capacity < seatCount)
                        {
                            Console.WriteLine($"Not enough seats available. The tour has only {tour.Capacity} seats left. Please try again.");
                            continue;
                        }
                        newSeatCount = seatCount;
                        newTotalPrice = tour.Price * newSeatCount;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter a valid integer for Seat Count.");
                    }
                }
                //existingBooking.SeatCount = newSeatCount;
                _bookingService.UpdateBooking(id, new Booking { SeatCount = newSeatCount, TotalPrice = newTotalPrice });
                Console.WriteLine("Booking updated successfully.");
                
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating booking: {ex.Message}");
            }
        }

        public void GetBookingsByUserId(User currentUser)
        {
            try
            {
                int id;
                while(true)
                {
                    Console.Write("Enter User ID to view bookings: ");
                    if (int.TryParse(Console.ReadLine(), out int userId))
                    {
                        if (userId <= 0)
                        {
                            Console.WriteLine("User ID must be a positive integer. Please try again.");
                            continue;
                        }
                        if (userId != currentUser.Id)
                        {
                            Console.WriteLine("You do not have permission to view bookings for this user.");
                            return;
                        }
                        id = userId;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter a valid integer for User ID.");
                    }
                }
                User user = _userService.GetUserById(id);
                var bookings = _bookingService.GetBookingsByUserId(user, "Tour", "User");



                //var bookings = _bookingService.GetBookingsByUserId(currentUser, "Tour", "User");
                //if (bookings.Count == 0)
                //{
                //    Console.WriteLine("No bookings found for the current user.");
                //    return;
                //}
                Console.WriteLine("Bookings for the current user:");
                foreach (var booking in bookings)
                {
                    Console.WriteLine($"Booking ID: {booking.Id}, Tour ID: {booking.TourId}, Customer Name: {booking.CustomerName}, Seat Count: {booking.SeatCount}, Status: {booking.Status}, Tour Name: {booking.Tour.Name}, Price: {booking.TotalPrice}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving bookings for the current user: {ex.Message}");
            }
        }



    }
}
