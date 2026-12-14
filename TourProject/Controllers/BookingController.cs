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
        public BookingController()
        {
            IUnitOfWork unitOfWork = new UnitOfWork(new AppDbContext());
            _bookingService = new BookingService(unitOfWork);
            _tourService = new TourService(unitOfWork);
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
                        if(_tourService.GetTourById(id) == null)
                        {
                            Console.WriteLine("Tour not found. Please try again.");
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
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter a valid integer for Seat Count.");
                    }
                }
                existingBooking.SeatCount = newSeatCount;
                _bookingService.UpdateBooking(id, existingBooking);
                Console.WriteLine("Booking updated successfully.");
                
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating booking: {ex.Message}");
            }
        }





    }
}
