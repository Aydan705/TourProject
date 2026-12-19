using Domain.Constants;
using Domain.Entities;
using Repository.Data;
using Repository.Repositories;
using Repository.Repositories.IRepositories;
using Service.Helpers.Extensions;
using Service.Services;
using Service.Services.IServices;
using System.Globalization;

namespace TourProject.Controllers
{
    public class TourController
    {
        private const int MinimumTourTextLength = 3;
        private readonly ITourService _tourService;
        private readonly IBookingService _bookingService;
        public TourController(IUnitOfWork unitOfWork)
        {
            _tourService = new TourService(unitOfWork);
            _bookingService = new BookingService(unitOfWork);
        }
        public void AddTour(User currentUser)
        {
            try
            {
                string? name;
                while (true)
                {
                    Console.Write("Enter tour name: ");
                    name = Console.ReadLine();
                    if(name is null)
                    {
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("Tour name cannot be empty. Please try again.");
                        continue;
                    }
                    name = string.Join(" ", name.Trim().Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
                    if (name.Length < MinimumTourTextLength)
                    {
                        Console.WriteLine($"Tour name must have at least {MinimumTourTextLength} characters. Please try again.");
                        continue;
                    }
                    //if (name.Any(char.IsPunctuation))
                    //{
                    //    Console.WriteLine("Tour name cannot contain punctuation. Please try again.");
                    //    continue;
                    //}
                    name = name.ToSentenceCase();
                    break;
                }
                string? destination;
                while (true)
                {
                    Console.Write("Enter destination: ");
                    destination = Console.ReadLine();
                    if(destination is null)
                    {
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(destination))
                    {
                        Console.WriteLine("Destination cannot be empty. Please try again.");
                        continue;
                    }
                    destination = string.Join(" ", destination.Trim().Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
                    if (destination.Length < MinimumTourTextLength)
                    {
                        Console.WriteLine($"Destination must have at least {MinimumTourTextLength} characters. Please try again.");
                        continue;
                    }
                    //if (destination.Any(char.IsDigit))
                    //{
                    //    Console.WriteLine("Destination cannot contain numbers. Please try again.");
                    //    continue;
                    //}
                    //if (destination.Any(char.IsPunctuation))
                    //{
                    //    Console.WriteLine("Destination cannot contain punctuation. Please try again.");
                    //    continue;
                    //}
                    destination = destination.ToSentenceCase();
                    break;
                }
                DateTime? startDate;
                while (true)
                {
                    Console.Write("Enter start date (yyyy-MM-dd): ");
                    string? startDateInput = Console.ReadLine();
                    if(startDateInput is null)
                    {
                        return;
                    }
                    if (DateTime.TryParseExact(startDateInput?.Trim(),"yyyy-MM-dd",CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out DateTime parsedStartDate))
                    {
                        if (parsedStartDate.Date < DateTime.Today)
                        {
                            Console.WriteLine("Start date cannot be in the past. Please try again.");
                            continue;
                        }
                        startDate = parsedStartDate;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid date format. Please enter a valid date in the format yyyy-MM-dd.");
                    }
                }
                decimal price;
                while (true)
                {
                    Console.Write("Enter price: ");
                    string? priceInput = Console.ReadLine();
                    if (priceInput is null)
                    {
                        return;
                    }
                    if (TryParsePrice(priceInput, out decimal parsedPrice))
                    {
                        if (parsedPrice < 0)
                        {
                            Console.WriteLine("Price cannot be negative. Please try again.");
                            continue;
                        }
                        price = parsedPrice;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid price format. Please enter a valid decimal number.");
                    }
                }
                int capacity;
                while (true)
                {
                    Console.Write("Enter capacity: ");
                    string? capacityInput = Console.ReadLine();
                    if(capacityInput is null)
                    {
                        return;
                    }
                    if (int.TryParse(capacityInput, out int parsedCapacity))
                    {
                        if (parsedCapacity <= 0)
                        {
                            Console.WriteLine("Capacity cannot be negative or zero. Please try again.");
                            continue;
                        }
                        capacity = parsedCapacity;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid capacity format. Please enter a valid integer.");
                    }
                }
                Tour tour = new Tour
                {
                    Name = name,
                    Destination = destination,
                    StartDate = startDate ?? DateTime.Now,
                    Price = price,
                    CreatedByUserId = currentUser.Id,
                    Capacity = capacity
                };
                _tourService.AddTour(tour);
                Console.WriteLine("Tour added successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while adding the tour: {ex.Message}");
            }
        }
        public void GetAllTours(User currentUser)
        {
            try
            {
                var tours = _tourService.GetAllTours();
                if (tours == null || !tours.Any())
                {
                    Console.WriteLine("No tours available.");
                    return;
                }
                Console.WriteLine("All Tours:");
                foreach (var tour in tours)
                {
                    Console.WriteLine($"Id: {tour.Id}, Name: {tour.Name}, Created by: {tour.CreatedByUserId}, Destination: {tour.Destination}, Start Date: {tour.StartDate.ToShortDateString()}, Price: {tour.Price:C}, Capacity: {tour.Capacity}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while retrieving tours: {ex.Message}");
            }
        }
        public void GetTourById(User currentUser)
        {
            try
            {
                int id;
                while (true)
                {
                    Console.Write("Enter tour ID (or press Enter to go back): ");
                    string? idInput = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(idInput))
                    {
                        return;
                    }
                    if (int.TryParse(idInput, out id))
                    {
                        if (id <= 0)
                        {
                            Console.WriteLine("ID must be a positive integer. Please try again.");
                            continue;
                        }
                        try
                        {
                            var tour = _tourService.GetTourById(id);
                            if (tour is null || tour.IsDeleted)
                            {
                                Console.WriteLine("This tour is no longer available.");
                                continue;
                            }
                            Console.WriteLine(
                            $"Id: {tour.Id}, Name: {tour.Name}, Destination: {tour.Destination}, " +
                            $"Start Date: {tour.StartDate.ToShortDateString()}, " +
                            $"Price: {tour.Price:C}, Capacity: {tour.Capacity}");
                        }
                        catch (KeyNotFoundException ex)
                        {
                            Console.WriteLine(ex.Message);
                            continue;
                        }
                        

                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid ID format. Please enter a valid integer.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while retrieving the tour: {ex.Message}");
            }
        }
        public void GetActiveTours(User currentUser)
        {
            try
            {
                var tours = _tourService.GetActiveTours();
                if (tours == null || !tours.Any())
                {
                    Console.WriteLine("No active tours available.");
                    return;
                }
                Console.WriteLine("Active Tours:");
                foreach (var tour in tours)
                {
                    Console.WriteLine($"Id: {tour.Id}, Name: {tour.Name}, Destination: {tour.Destination}, Start Date: {tour.StartDate.ToShortDateString()}, Price: {tour.Price:C}, Capacity: {tour.Capacity}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while retrieving active tours: {ex.Message}");
            }
        }
        public void SoftDeleteTour(User currentUser)
        {
            try
            {
                int id;
                Tour? tour;

                while (true)
                {
                    Console.Write("Enter tour ID to soft delete (or press Enter to go back): ");
                    string? idInput = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(idInput))
                    {
                        return;
                    }
                    if (!int.TryParse(idInput, out id) || id <= 0)
                    {
                        Console.WriteLine("Enter a positive tour ID.");
                        continue;
                    }

                    try
                    {
                        tour = _tourService.GetTourById(id, nameof(Tour.Bookings));
                    }
                    catch (KeyNotFoundException ex)
                    {
                        Console.WriteLine(ex.Message);
                        continue;
                    }

                    break;
                }
                if (tour == null)
                {
                    Console.WriteLine($"No tour found with ID {id}.");
                    return;
                }
                if (tour.IsDeleted)
                {
                    Console.WriteLine("This tour has already been deleted.");
                    return;
                }
                if (tour.CreatedByUserId != currentUser.Id)
                {
                    Console.WriteLine("You are not the creator of this tour.");
                    return;
                }
                if (tour.Bookings.Count > 0)
                {
                    Console.Write("This tour has bookings. Delete it and cancel active bookings? (y/n): ");
                    string? answer = Console.ReadLine()?.Trim();

                    if (!string.Equals(answer, "y", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("Tour deletion cancelled.");
                        return;
                    }
                }
                _tourService.SoftDeleteTour(tour.Id);
                Console.WriteLine($"Tour with ID {id} has been soft deleted successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while soft deleting the tour: {ex.Message}");
            }
        }
        public void UpdateTour(User currentUser)
        {
            try
            {
                var tours = _tourService.GetToursByCreatorId(currentUser.Id);

                if (tours.Count == 0)
                {
                    Console.WriteLine("You have no tours to update.");
                    return;
                }

                Console.WriteLine("Your tours:");

                foreach (var tour in tours)
                {
                    Console.WriteLine(
                        $"Tour ID: {tour.Id}, Name: {tour.Name}, Destination: {tour.Destination}, " +
                        $"Price: {tour.Price:0.00}, Capacity: {tour.Capacity}");
                }
                int id;
                Tour? existingTour;

                while (true)
                {
                    Console.Write("Enter tour ID to update (or press Enter to go back): ");

                    string? idInput = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(idInput))
                    {
                        return;
                    }

                    if (!int.TryParse(idInput, out id))
                    {
                        Console.WriteLine("Invalid ID format. Please enter a valid integer.");
                        continue;
                    }

                    if (id <= 0)
                    {
                        Console.WriteLine("ID must be a positive integer. Please try again.");
                        continue;
                    }

                    try
                    {
                        existingTour = _tourService.GetTourById(id);
                    }
                    catch (KeyNotFoundException ex)
                    {
                        Console.WriteLine(ex.Message);
                        continue;
                    }
                    if (existingTour is null)
                    {
                        Console.WriteLine($"No tour found with ID {id}.");
                        continue;
                    }

                    if (existingTour.CreatedByUserId != currentUser.Id)
                    {
                        Console.WriteLine("You are not the creator of this tour. Please choose another Tour ID.");
                        continue;
                    }

                    if (existingTour.IsDeleted)
                    {
                        Console.WriteLine("This tour has been deleted. Please choose another Tour ID.");
                        continue;
                    }

                    break;
                }
                string? name;
                while (true)
                {
                    Console.Write("Enter new tour name: ");
                    name = Console.ReadLine();
                    if (name is null)
                    {
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("No changes made.");
                        name = existingTour.Name;
                        break;
                    }
                    name = string.Join(" ", name.Trim().Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
                    if (name.Length < MinimumTourTextLength)
                    {
                        Console.WriteLine($"Tour name must have at least {MinimumTourTextLength} characters. Please try again.");
                        continue;
                    }
                    name = name.ToSentenceCase();
                    
                    break;
                }
                string? destination;
                while (true)
                {
                    Console.Write("Enter new destination: ");
                    destination = Console.ReadLine();
                    if (destination is null)
                    {
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(destination))
                    {
                        Console.WriteLine("No changes made.");
                        destination = existingTour.Destination;
                        break;
                    }
                    destination = string.Join(" ", destination.Trim().Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
                    if (destination.Length < MinimumTourTextLength)
                    {
                        Console.WriteLine($"Destination must have at least {MinimumTourTextLength} characters. Please try again.");
                        continue;
                    }
                    destination = destination.ToSentenceCase();

                    break;
                }
                decimal price;
                while (true)
                {
                    Console.Write("Enter new price: ");
                    string? priceInput = Console.ReadLine();
                    if (priceInput is null)
                    {
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(priceInput))
                    {
                        Console.WriteLine("No changes made.");
                        price = existingTour.Price;
                        break;
                    }
                    if (TryParsePrice(priceInput, out decimal parsedPrice))
                    {
                        if (parsedPrice < 0)
                        {
                            Console.WriteLine("Price cannot be negative. Please try again.");
                            continue;
                        }
                        price = parsedPrice;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid price format. Please enter a valid decimal number.");
                    }
                }
                int bookedSeats = _bookingService.GetBookedSeatsCount(existingTour.Id, 0);
                int capacity;
                while (true)
                {
                    Console.Write("Enter new capacity: ");
                    string? capacityInput = Console.ReadLine();
                    if (capacityInput is null)
                    {
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(capacityInput))
                    {
                        Console.WriteLine("No changes made.");
                        capacity = existingTour.Capacity;
                        break;
                    }
                    if (int.TryParse(capacityInput, out int parsedCapacity))
                    {
                        if (parsedCapacity <= 0)
                        {
                            Console.WriteLine("Capacity cannot be negative or zero. Please try again.");
                            continue;
                        }
                        if (parsedCapacity < bookedSeats)
                        {
                            Console.WriteLine(
                                $"Capacity cannot be less than {bookedSeats} booked seats. Please try again.");
                            continue;
                        }
                        capacity = parsedCapacity;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid capacity format. Please enter a valid integer.");
                    }
                }
                DateTime startDate;
                while (true)
                {
                    Console.Write("Enter new start date (yyyy-MM-dd): ");
                    string? startDateInput = Console.ReadLine();
                    if (startDateInput is null)
                    {
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(startDateInput))
                    {
                        Console.WriteLine("No changes made.");
                        startDate = existingTour.StartDate;
                        break;
                    }
                    if (DateTime.TryParseExact(startDateInput?.Trim(),"yyyy-MM-dd",CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out DateTime parsedStartDate))
                    {
                        if (parsedStartDate.Date < DateTime.Today)
                        {
                            Console.WriteLine("Start date cannot be in the past. Please try again.");
                            continue;
                        }
                        startDate = parsedStartDate;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid date format. Please enter a valid date in the format yyyy-MM-dd.");
                    }
                }
                Tour newTour = new Tour
                {
                    Id = existingTour.Id,
                    Name = name,
                    Destination = destination,
                    Price = price,
                    CreatedByUserId = currentUser.Id,
                    StartDate = startDate,
                    Capacity = capacity
                };
                if(_tourService.ExistsTour(newTour))
                {
                    Console.WriteLine("A tour with the same details already exists. Update aborted.");
                    return;
                }
                _tourService.UpdateTour(id, newTour);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while updating the tour: {ex.Message}");
            }
        }
        public void GetToursByCreatorId(User currentUser)
        {
            try
            {
                //var tours = _tourService.GetToursByCreatorId(currentUser.Id);
                var tours = _tourService.GetToursByCreatorId(currentUser.Id, nameof(Tour.CreatedByUser));
                if (tours == null || !tours.Any())
                {
                    Console.WriteLine("No tours found for the current user.");
                    return;
                }
                Console.WriteLine($"Tours created by {currentUser.FullName}:");
                Console.WriteLine("All Tours : ");
                foreach (var tour in tours)
                {
                    Console.WriteLine($"Id: {tour.Id}, Name: {tour.Name}, Created by: {tour.CreatedByUser.FullName}, Destination: {tour.Destination}, Start Date: {tour.StartDate.ToShortDateString()}, Price: {tour.Price:C}, Capacity: {tour.Capacity}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while retrieving tours: {ex.Message}");
            }
        }
        public void SearchTours(User currentUser)
        {
            try
            {
                Console.Write("Enter keyword to search tours: ");
                string? keyword = Console.ReadLine();
                if (keyword is null)
                {
                    return;
                }
                keyword = string.Join(" ", keyword.Trim().Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    Console.WriteLine("No keyword entered. Displaying all tours:");
                    foreach (var tour in _tourService.GetAllTours())
                    {
                        Console.WriteLine($"Id: {tour.Id}, Name: {tour.Name}, Destination: {tour.Destination}, Start Date: {tour.StartDate.ToShortDateString()}, Price: {tour.Price:C}, Capacity: {tour.Capacity}");
                    }
                    return;
                }
                var tours = _tourService.SearchTours(keyword);
                if (tours == null || !tours.Any())
                {
                    Console.WriteLine("No tours found matching the keyword.");
                    return;
                }
                Console.WriteLine($"Tours matching '{keyword}':");
                foreach (var tour in tours)
                {
                    Console.WriteLine($"Id: {tour.Id}, Name: {tour.Name}, Destination: {tour.Destination}, Start Date: {tour.StartDate.ToShortDateString()}, Price: {tour.Price:C}, Capacity: {tour.Capacity}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while searching for tours: {ex.Message}");
            }
        }
        public void FilterTours(User currentUser)
        {
            try
            {
                string ? choice;
                while (true)
                {
                    Console.Write("Enter sorting choice (asc/desc) for price (or press Enter to asc): ");
                    choice = Console.ReadLine()?.Trim();
                    if(choice is null)
                    {
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(choice))
                    {
                        Console.WriteLine("Defaulting to ascending order.");
                        choice = "asc";
                        break;
                    }
                    if (!string.Equals(choice, "asc", StringComparison.OrdinalIgnoreCase) && !string.Equals(choice, "desc", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("Invalid sorting choice. Please enter 'asc' or 'desc'.");
                        continue;
                    }
                    break;
                }
                string? tourName;
                while (true)
                {
                    Console.Write("Enter tour name to filter by (or press Enter to skip): ");
                    tourName = Console.ReadLine();

                    if (tourName is null)
                    {
                        return;
                    }

                    tourName = string.Join(" ", tourName.Split(
                        new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
                    var tours = _tourService.FilterTours(choice, tourName);
                    if (tours == null || !tours.Any())
                    {
                        Console.WriteLine("No tours found matching the criteria.");
                        return;
                    }
                    Console.WriteLine("Filtered Tours:");
                    foreach (var tour in tours)
                    {
                        Console.WriteLine($"Id: {tour.Id}, Name: {tour.Name}, Destination: {tour.Destination}, Start Date: {tour.StartDate.ToShortDateString()}, Price: {tour.Price:C}, Capacity: {tour.Capacity}");
                    }
                    break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while filtering tours: {ex.Message}");
            }
        }
        public void GetAvailableSeats(User currentUser)
        {
            try
            {
                int tourId;
                while (true)
                {
                    Console.Write("Enter tour ID to check available seats (or press Enter to go back): ");
                    string? idInput = Console.ReadLine();
                    //idInput = string.Join(" ", idInput?.Trim().Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
                    if (string.IsNullOrWhiteSpace(idInput))
                    {
                        return;
                    }
                    if (!int.TryParse(idInput, out tourId) || tourId <= 0)
                    {
                        Console.WriteLine("Enter a positive tour ID.");
                        continue;
                    }
                    break;
                }
                int availableSeats = _tourService.GetAvailableSeats(tourId);
                Console.WriteLine($"Available seats for tour ID {tourId}: {availableSeats}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while retrieving available seats: {ex.Message}");
            }
        }
        public void GetMostBookedTours(User currentUser)
        {
            try
            {
                int topCount;
                while (true)
                {
                    Console.Write("Enter the number of top booked tours to retrieve (or press Enter to go back): ");
                    string? countInput = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(countInput))
                    {
                        return;
                    }
                    if (!int.TryParse(countInput, out topCount) || topCount <= 0)
                    {
                        Console.WriteLine("Enter a positive integer for the number of tours.");
                        continue;
                    }
                    break;
                }
                var tours = _tourService.GetMostBookedTours(topCount);
                if (tours == null || !tours.Any())
                {
                    Console.WriteLine("No booked tours found.");
                    return;
                }
                Console.WriteLine($"Top {topCount} Most Booked Tours:");
                foreach (var tour in tours)
                {
                    int bookedSeats = _bookingService.GetBookedSeatsCount(tour.Id, 0);
                    decimal bookingPercentage = tour.Capacity > 0 ? ((decimal)bookedSeats / tour.Capacity) * 100 : 0;
                    Console.WriteLine($"Id: {tour.Id}, Name: {tour.Name}, Capacity: {tour.Capacity}, Booked Seats: {bookedSeats}, Booking Percentage: {bookingPercentage:F2}%");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while retrieving most booked tours: {ex.Message}");
            }
        }
        public void GetMostBookedToursWithPercent(User currentUser)
        {
            try
            {
                int topCount;
                while (true)
                {
                    Console.Write("Enter the number of top booked tours to retrieve with percentage (or press Enter to go back): ");
                    string? countInput = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(countInput))
                    {
                        return;
                    }
                    if (!int.TryParse(countInput, out topCount) || topCount <= 0)
                    {
                        Console.WriteLine("Enter a positive integer for the number of tours.");
                        continue;
                    }
                    break;
                }
                var tours = _tourService.GetMostBookedToursWithPercent(topCount);
                if (tours == null || !tours.Any())
                {
                    Console.WriteLine("No booked tours found.");
                    return;
                }
                Console.WriteLine($"Top {topCount} Most Booked Tours with Booking Percentage:");
                foreach (var tour in tours)
                {
                    int bookedSeats = _bookingService.GetBookedSeatsCount(tour.Id, 0);
                        decimal bookingPercentage = tour.Capacity > 0 ? ((decimal)bookedSeats / tour.Capacity) * 100 : 0;
                    Console.WriteLine($"Id: {tour.Id}, Name: {tour.Name}, Capacity: {tour.Capacity}, Booked Seats: {bookedSeats}, Booking Percentage: {bookingPercentage:F2}%");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while retrieving most booked tours with percentage: {ex.Message}");
            }
        }
        private static bool TryParsePrice(string? input, out decimal price)
        {
            price = 0m;

            if (string.IsNullOrWhiteSpace(input))
            {
                return false;
            }

            string normalizedInput = input.Trim().Replace(',', '.');

            int separatorIndex = normalizedInput.IndexOf('.');
            if (separatorIndex >= 0)
            {
                int decimalPlaces = normalizedInput.Length - separatorIndex - 1;

                if (decimalPlaces > 2)
                {
                    return false;
                }
            }

            if (!decimal.TryParse(
                normalizedInput,
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out price))
            {
                return false;
            }

            if (price == 0m && normalizedInput.StartsWith('-'))
            {
                return false;
            }

            return price <= PriceLimits.MaxAmount;
        }

    }
}
