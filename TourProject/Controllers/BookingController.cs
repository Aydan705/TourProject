using Domain.Entities;
using Domain.Enums;
using Repository.Repositories.IRepositories;
using Service.Helpers.Exceptions;
using Service.Services;
using Service.Services.IServices;

namespace TourProject.Controllers
{
    public class BookingController
    {
        private readonly IBookingService _bookingService;
        private readonly ITourService _tourService;
        private readonly IUserService _userService;
        public BookingController(IUnitOfWork unitOfWork)
        {
            //IUnitOfWork unitOfWork = new UnitOfWork(new AppDbContext());
            _bookingService = new BookingService(unitOfWork);
            _tourService = new TourService(unitOfWork);
            _userService = new UserService(unitOfWork);
        }
        public void CreateBooking(User currentUser)
        {
            try
            {
                
                int tourId;
                Tour? tour;
                while (true)
                {
                    Console.Write("Enter Tour ID (or press Enter to cancel): ");
                    string? tourIdInput = Console.ReadLine();
                    if (tourIdInput is null)
                    {
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(tourIdInput))
                    {
                        Console.WriteLine("Booking creation cancelled.");
                        return;
                    }
                    if (int.TryParse(tourIdInput, out int id))
                    {
                        if(id <= 0)
                        {
                            Console.WriteLine("Tour ID must be a positive integer. Please try again.");
                            continue;
                        }
                        try
                        {
                            tour = _tourService.GetTourById(id);
                        }
                        catch (KeyNotFoundException ex)
                        {
                            Console.WriteLine(ex.Message);
                            continue;
                        }
                        if (tour == null)
                        {
                            Console.WriteLine("Tour not found. Please try again.");
                            continue;
                        }
                        if (tour.StartDate.Date < DateTime.Today)
                        {
                            Console.WriteLine("Cannot activate a booking for a past tour. Please try again.");
                            continue;
                        }
                        if (tour.IsDeleted)
                        {
                            Console.WriteLine("This tour has been deleted. Select another tour.");
                            continue;
                        }
                        int bookedSeats = _bookingService.GetBookedSeatsCount(tour.Id, 0);
                        int availableSeats = tour.Capacity - bookedSeats;

                        if (availableSeats <= 0)
                        {
                            Console.WriteLine("This tour is full. Please select another tour.");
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
                    Console.Write("Enter Seat Count (or press Enter to cancel): ");
                    string? seatInput = Console.ReadLine();
                    if (seatInput is null)
                    {
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(seatInput))
                    {
                        Console.WriteLine("Booking creation cancelled.");
                        return;
                    }

                    if (int.TryParse(seatInput, out int count))
                    {
                        if (count <= 0)
                        {
                            Console.WriteLine("Seat count must be a positive integer. Please try again.");
                            continue;
                        }
                        int bookedSeats = _bookingService.GetBookedSeatsCount(tour.Id, 0);
                        int availableSeats = tour.Capacity - bookedSeats;

                        if (count > availableSeats)
                        {
                            Console.WriteLine($"Only {availableSeats} seats are available. Please try again.");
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
                Booking booking = new Booking
                {
                    TourId = tourId,
                    UserId = currentUser.Id,
                    CustomerName = currentUser.FullName,
                    TotalPrice = _tourService.GetTourById(tourId).Price * seatCount,
                    SeatCount = seatCount
                };

                _bookingService.AddBooking(booking);
                Console.WriteLine("Booking created successfully.");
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
                var activeBookings = _bookingService.GetBookingsByUserId(currentUser, nameof(Booking.Tour))
                                                                        .Where(booking => booking.Status == Status.Active)
                                                                        .ToList();

                if (activeBookings.Count == 0)
                {
                    Console.WriteLine("You have no active bookings.");
                    return;
                }

                foreach (var booking in activeBookings)
                {
                    Console.WriteLine(
                        $"Booking ID: {booking.Id}, Tour: {booking.Tour.Name}, Seats: {booking.SeatCount}");
                }
                while (true)
                {
                    Console.Write("Enter the Booking ID to cancel (or press Enter to go back): ");
                    string? input = Console.ReadLine();
                
                    if (string.IsNullOrWhiteSpace(input))
                    {
                        Console.WriteLine("No booking was cancelled.");
                        return;
                    }
                
                    if (!int.TryParse(input, out int bookingId) || bookingId <= 0)
                    {
                        Console.WriteLine("Enter a positive Booking ID.");
                        continue;
                    }
                
                    Booking? booking;
                
                    try
                    {
                        booking = _bookingService.GetBookingById(bookingId);
                    }
                    catch (KeyNotFoundException ex)
                    {
                        Console.WriteLine(ex.Message);
                        continue;
                    }
                
                    if (booking is null || booking.UserId != currentUser.Id)
                    {
                        Console.WriteLine("You do not have permission to cancel this booking.");
                        continue;
                    }
                    if (booking.Status == Status.Cancelled)
                    {
                        Console.WriteLine("This booking is already cancelled. Please choose another booking.");
                        continue;
                    }
                    _bookingService.CancelBooking(bookingId);
                    Console.WriteLine("Booking cancelled successfully.");
                    return;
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
                if (!ShowCancelledBookings(currentUser))
                {
                    return;
                }
                while (true)
                {
                    Console.Write("Enter the Booking ID to activate (or press Enter to go back): ");
                    string? input = Console.ReadLine();
                
                    if (string.IsNullOrWhiteSpace(input))
                    {
                        Console.WriteLine("No booking was activated.");
                        return;
                    }
                
                    if (!int.TryParse(input, out int bookingId) || bookingId <= 0)
                    {
                        Console.WriteLine("Enter a positive Booking ID.");
                        continue;
                    }
                
                    Booking? booking;
                
                    try
                    {
                        booking = _bookingService.GetBookingById(bookingId);
                    }
                    catch (KeyNotFoundException ex)
                    {
                        Console.WriteLine(ex.Message);
                        continue;
                    }
                
                    if (booking is null || booking.UserId != currentUser.Id)
                    {
                        Console.WriteLine("You do not have permission to activate this booking.");
                        continue;
                    }
                    if (booking.Status == Status.Active)
                    {
                        Console.WriteLine("This booking is already active.");
                        continue;
                    }
                    var tour = _tourService.GetTourById(booking.TourId);
                
                    if (tour is null || tour.IsDeleted)
                    {
                        Console.WriteLine("This tour is no longer available.");
                        return;
                    }
                    if (tour.StartDate.Date < DateTime.Today)
                    {
                        Console.WriteLine("Cannot activate a booking for a tour that has already started.");
                        continue;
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
                    return;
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

                var bookings = _bookingService.GetAllBookings(nameof(Booking.Tour))
                                              .Where(booking => booking.Status == Status.Active)
                                              .ToList();

                if (bookings.Count == 0)
                {
                    Console.WriteLine("No active bookings found.");
                    return;
                }
                Console.WriteLine("All active bookings:");
                foreach (var booking in bookings)
                {
                    Console.WriteLine($"Booking ID: {booking.Id}, Tour ID: {booking.TourId}, Customer Name: {booking.CustomerName}, Seat Count: {booking.SeatCount}, Status: {booking.Status}, Tour Name: {booking.Tour.Name}");
                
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
                while (true)
                {
                    Console.Write("Enter the Booking ID to view (or press Enter to go back): ");
                    string? input = Console.ReadLine();
                
                    if (string.IsNullOrWhiteSpace(input))
                    {
                        Console.WriteLine("Booking lookup cancelled.");
                        return;
                    }
                
                    if (!int.TryParse(input, out int bookingId) || bookingId <= 0)
                    {
                        Console.WriteLine("Enter a positive Booking ID.");
                        continue;
                    }
                
                    Booking? booking;
                
                    try
                    {
                        booking = _bookingService.GetBookingById(
                            bookingId, nameof(Booking.Tour));
                    }
                    catch (KeyNotFoundException ex)
                    {
                        Console.WriteLine(ex.Message);
                        continue;
                    }
                
                    if (booking is null || booking.UserId != currentUser.Id)
                    {
                        Console.WriteLine("You do not have permission to view this booking.");
                        continue;
                    }
                
                    Console.WriteLine(
                        $"Booking ID: {booking.Id}, Tour ID: {booking.TourId}, " +
                        $"Customer Name: {booking.CustomerName}, Seat Count: {booking.SeatCount}, " +
                        $"Status: {booking.Status}, Tour Name: {booking.Tour.Name}");
                
                    return;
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
                var bookings = _bookingService.GetBookingsByUserId(currentUser, nameof(Booking.Tour))
                                              .Where(booking => booking.Status == Status.Active && !booking.Tour.IsDeleted 
                                              && booking.Tour.StartDate.Date >= DateTime.Today).ToList();

                if (bookings.Count == 0)
                {
                    Console.WriteLine("You have no bookings that can be updated.");
                    return;
                }

                foreach (var booking in bookings)
                {
                    Console.WriteLine(
                        $"Booking ID: {booking.Id}, Tour: {booking.Tour.Name}, Seats: {booking.SeatCount}");
                }
                int id;
                Booking? existingBooking;
                while (true)
                {
                    Console.Write("Enter Booking ID to update (or press Enter to cancel): ");
                    string? bookingIdInput = Console.ReadLine();
                
                    if (string.IsNullOrWhiteSpace(bookingIdInput))
                    {
                        Console.WriteLine("Booking update cancelled.");
                        return;
                    }
                
                    if (int.TryParse(bookingIdInput, out int bookingId) && bookingId > 0)
                    {
                        try
                        {
                            existingBooking = _bookingService.GetBookingById(bookingId);
                        }
                        catch (KeyNotFoundException ex)
                        {
                            Console.WriteLine(ex.Message);
                            continue;
                        }
                        if (existingBooking == null || existingBooking.UserId != currentUser.Id)
                        {
                            Console.WriteLine("Booking not found or you do not have permission to update this booking.");
                            continue;
                        }
                        if (existingBooking.Status == Status.Cancelled)
                        {
                            Console.WriteLine("This booking is cancelled. Please choose an active booking.");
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
                Console.WriteLine($"Tour id: {existingBooking.TourId}, Seat Count: {existingBooking.SeatCount}, Total Price: {existingBooking.TotalPrice}");
                while (true)
                {
                    Console.WriteLine("1. Change seat count");
                    Console.WriteLine("2. Move booking to another tour and cancel the current one");
                    Console.Write("Choose an option (or press Enter to cancel): ");
                    string? choice = Console.ReadLine()?.Trim();
                
                    if (string.IsNullOrWhiteSpace(choice))
                    {
                        Console.WriteLine("Booking update cancelled.");
                        return;
                    }
                
                    if (choice == "1")
                    {
                        break;
                    }
                
                    if (choice == "2")
                    {
                        var tours = _tourService.GetActiveTours()
                            .Where(tour => tour.Id != existingBooking.TourId &&
                                          tour.StartDate.Date >= DateTime.Today)
                            .ToList();

                        if (tours.Count == 0)
                        {
                            Console.WriteLine("No other current or upcoming tours found.");
                            continue;
                        }

                        Console.WriteLine("Choose a new tour:");
                        foreach (var tour in tours)
                        {
                            var activeBooking = bookings.FirstOrDefault(booking => booking.TourId == tour.Id);
                            string bookingNote = "";

                            if (activeBooking is not null)
                            {
                                bookingNote = $" | You already have an active booking (ID: {activeBooking.Id})";
                            }

                            Console.WriteLine(
                                $"Tour ID: {tour.Id}, Name: {tour.Name}, " +
                                $"Date: {tour.StartDate:yyyy-MM-dd}, Price: {tour.Price:0.00}{bookingNote}");
                        }

                        while (true)
                        {
                            Console.Write("Enter the new Tour ID (or press Enter to go back): ");
                            string? input = Console.ReadLine();
                
                            if (string.IsNullOrWhiteSpace(input))
                            {
                                Console.WriteLine("Booking move cancelled.");
                                break;
                            }
                
                            if (!int.TryParse(input, out int newTourId) || newTourId <= 0)
                            {
                                Console.WriteLine("Enter a positive Tour ID.");
                                continue;
                            }
                
                            try
                            {
                                _bookingService.MoveBooking(id, newTourId, currentUser.Id);
                            }
                            catch (KeyNotFoundException ex)
                            {
                                Console.WriteLine(ex.Message);
                                continue;
                            }
                            catch (BookingDestinationException ex)
                            {
                                Console.WriteLine(ex.Message);
                                continue;
                            }
                
                            Console.WriteLine("Booking moved successfully.");
                            return;
                        }
                
                        continue;
                    }
                
                    Console.WriteLine("Invalid choice. Please enter 1 or 2.");
                }
                
                int newSeatCount;
                //decimal newTotalPrice;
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
                        if (seatCount == existingBooking.SeatCount)
                        {
                            Console.WriteLine("No changes made. The seat count is already the same.");
                            return;
                        }
                        var tour = _tourService.GetTourById(existingBooking.TourId);
                        int bookedSeats = _bookingService.GetBookedSeatsCount(existingBooking.TourId, existingBooking.Id);
                
                        int maxSeatCount = tour.Capacity - bookedSeats;
                
                        if (seatCount > maxSeatCount)
                        {
                            Console.WriteLine($"You can book a maximum of {maxSeatCount} seats.");
                            continue;
                        }
                        newSeatCount = seatCount;
                        //newTotalPrice = tour.Price * newSeatCount;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter a valid integer for Seat Count.");
                    }
                }
                _bookingService.UpdateBooking(id, new Booking { 
                    SeatCount = newSeatCount, 
                    //TotalPrice = newTotalPrice 
                });
                Console.WriteLine("Booking updated successfully.");
                                
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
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
                var bookings = _bookingService
                    .GetBookingsByUserId(currentUser, nameof(Booking.Tour))
                    .Where(booking => booking.Status == Status.Active)
                    .ToList();

                if (bookings.Count == 0)
                {
                    Console.WriteLine("You have no active bookings.");
                    return;
                }
               
                Console.WriteLine("Your active bookings:");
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
        public void FilterBookings(User currentUser)
        {
            try
            {
                string? statusInput;
                while (true)
                {
                    Console.WriteLine("Filter bookings by status:");
                    Console.WriteLine("1. Active");
                    Console.WriteLine("2. Cancelled");
                    Console.Write("Enter your choice (1 or 2): ");
                    statusInput = Console.ReadLine();
                    if (statusInput is null)
                    {
                        return;
                    }
                    if (statusInput == "1" || statusInput == "2")
                    {
                        break;
                    }
                    Console.WriteLine("Invalid choice. Please enter 1 or 2.");
                }
                Status status = statusInput == "1" ? Status.Active : Status.Cancelled;
                string? sortOrder;
                while (true)
                {
                    Console.Write("Enter sorting order (asc or desc): ");
                    sortOrder = Console.ReadLine()?.Trim().ToLower();
                    if (sortOrder is null)
                    {
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(sortOrder))
                    {
                        sortOrder = "asc";
                    }
                    if (sortOrder == "asc" || sortOrder == "desc")
                    {
                        break;
                    }
                    Console.WriteLine("Invalid sorting order. Please enter 'asc' or 'desc'.");
                }
                var bookings = _bookingService.FilterBookings(status, sortOrder, nameof(Booking.Tour), nameof(Booking.User));
                if (bookings.Count == 0)
                {
                    Console.WriteLine($"No {status} bookings found.");
                    return;
                }
                Console.WriteLine($"Bookings with status {status}:");
                foreach (var booking in bookings)
                {
                    Console.WriteLine($"Booking ID: {booking.Id}, Tour ID: {booking.TourId}, Customer Name: {booking.CustomerName}, Seat Count: {booking.SeatCount}, Status: {booking.Status}, Tour Name: {booking.Tour.Name}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error filtering bookings: {ex.Message}");
            }
        }
        public void SearchBookings(User currentUser)
        {
            try
            {
                Console.Write("Enter search term (Customer Name): ");
                string? searchTerm;
                while (true)
                {
                    searchTerm = Console.ReadLine();
                    if (searchTerm is null)
                    {
                        return;
                    }
                    searchTerm = string.Join(" ", searchTerm.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
                    if (string.IsNullOrWhiteSpace(searchTerm))
                    {
                        ListAllBookings(currentUser);
                        return;
                    }
                    break;
                }
                var bookings = _bookingService.SearchBookings(searchTerm, nameof(Booking.Tour), nameof(Booking.User));
                if (bookings.Count == 0)
                {
                    Console.WriteLine("No bookings found matching the search term.");
                    return;
                }
                Console.WriteLine($"Bookings matching '{searchTerm}':");
                foreach (var booking in bookings)
                {
                    Console.WriteLine($"Booking ID: {booking.Id}, Tour ID: {booking.TourId}, Customer Name: {booking.CustomerName}, Seat Count: {booking.SeatCount}, Status: {booking.Status}, Tour Name: {booking.Tour.Name}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error searching bookings: {ex.Message}");
            }
        }
        public void GetBookingsByTourId()
        {
            try
            {
                int tourId;

                while (true)
                {
                    Console.Write("Enter Tour ID to view bookings (or press Enter to cancel): ");
                    string? input = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(input))
                    {
                        Console.WriteLine("Booking lookup cancelled.");
                        return;
                    }

                    if (!int.TryParse(input, out tourId) || tourId <= 0)
                    {
                        Console.WriteLine("Please enter a positive integer for Tour ID.");
                        continue;
                    }

                    try
                    {
                        var tour = _tourService.GetTourById(tourId);

                        if (tour?.IsDeleted == true)
                        {
                            Console.WriteLine("This tour has been cancelled. Please select another tour.");
                            continue;
                        }
                    }
                    catch (KeyNotFoundException)
                    {
                        Console.WriteLine("Tour not found. Please enter another Tour ID.");
                        continue;
                    }

                    break;
                }

                var bookings = _bookingService.GetBookingsByTourId(tourId);
                if (bookings.Count == 0)
                {
                    Console.WriteLine("No bookings found for this tour.");
                    return;
                }
                Console.WriteLine($"Bookings for Tour ID {tourId}:");
                foreach (var booking in bookings)
                {
                    Console.WriteLine($"Booking ID: {booking.Id}, Customer Name: {booking.CustomerName}, Seat Count: {booking.SeatCount}, Status: {booking.Status}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving bookings for the tour: {ex.Message}");
            }
        }
        private bool ShowCancelledBookings(User currentUser)
        {
            var bookings = _bookingService
                .GetBookingsByUserId(currentUser, nameof(Booking.Tour))
                .Where(booking => booking.Status == Status.Cancelled &&
                                  !booking.Tour.IsDeleted &&
                                  booking.Tour.StartDate.Date >= DateTime.Today)
                .ToList();

            if (bookings.Count == 0)
            {
                Console.WriteLine("You have no cancelled bookings for current or upcoming tours.");
                return false;
            }

            foreach (var booking in bookings)
            {
                Console.WriteLine(
                    $"Booking ID: {booking.Id}, Tour: {booking.Tour.Name}, Seats: {booking.SeatCount}");
            }

            return true;
        }
    }
}
