using Domain.Entities;
using Repository.Data;
using Repository.Repositories;
using Repository.Repositories.IRepositories;
using Service.Helpers.Extensions;
using Service.Services;
using Service.Services.IServices;

namespace TourProject.Controllers
{
    public class TourController
    {
        private readonly ITourService _tourService;
        private readonly IBookingService _bookingService;
        public TourController()
        {
            IUnitOfWork unitOfWork = new UnitOfWork(new AppDbContext());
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
                    name = name?.Trim();
                    name = string.Join(" ", name.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("Tour name cannot be empty. Please try again.");
                        continue;
                    }
                    if (name.Any(char.IsDigit))
                    {
                        Console.WriteLine("Tour name cannot contain numbers. Please try again.");
                        continue;
                    }
                    if (name.Any(char.IsPunctuation))
                    {
                        Console.WriteLine("Tour name cannot contain punctuation. Please try again.");
                        continue;
                    }
                    name = name.ToSentenceCase();
                    break;
                }
                string? destination;
                while (true)
                {
                    Console.Write("Enter destination: ");
                    destination = Console.ReadLine();
                    destination = destination?.Trim();
                    destination = string.Join(" ", destination.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
                    if (string.IsNullOrWhiteSpace(destination))
                    {
                        Console.WriteLine("Destination cannot be empty. Please try again.");
                        continue;
                    }
                    if (destination.Any(char.IsDigit))
                    {
                        Console.WriteLine("Destination cannot contain numbers. Please try again.");
                        continue;
                    }
                    if (destination.Any(char.IsPunctuation))
                    {
                        Console.WriteLine("Destination cannot contain punctuation. Please try again.");
                        continue;
                    }
                    destination = destination.ToSentenceCase();
                    break;
                }
                DateTime? startDate;
                while (true)
                {
                    Console.Write("Enter start date (yyyy-MM-dd): ");
                    string? startDateInput = Console.ReadLine();
                    if (DateTime.TryParse(startDateInput, out DateTime parsedStartDate))
                    {
                        if (parsedStartDate < DateTime.Now)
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
                    if (decimal.TryParse(priceInput, out decimal parsedPrice))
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
                    Console.WriteLine($"Id: {tour.Id}, Name: {tour.Name}, Destination: {tour.Destination}, Start Date: {tour.StartDate.ToShortDateString()}, Price: {tour.Price:C}, Capacity: {tour.Capacity}");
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
                    Console.Write("Enter tour ID: ");
                    string? idInput = Console.ReadLine();
                    if (int.TryParse(idInput, out id))
                    {
                        if (id <= 0)
                        {
                            Console.WriteLine("ID must be a positive integer. Please try again.");
                            continue;
                        }
                        var tour = _tourService.GetTourById(id);
                        if (tour != null && tour.CreatedByUserId == currentUser.Id)
                        {
                            Console.WriteLine($"Id: {tour.Id}, Name: {tour.Name}, Destination: {tour.Destination}, Start Date: {tour.StartDate.ToShortDateString()}, Price: {tour.Price:C}, Capacity: {tour.Capacity}");
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Tour not found or you are not the creator of this tour.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid ID format. Please enter a valid integer.");
                    }
                }
                
                //var tour = _tourService.GetTourById(id);
                //if (tour == null)
                //{
                //    Console.WriteLine($"No tour found with ID {id}.");
                //    return;
                //}
                //Console.WriteLine($"Id: {tour.Id}, Name: {tour.Name}, Destination: {tour.Destination}, Start Date: {tour.StartDate.ToShortDateString()}, Price: {tour.Price:C}, Capacity: {tour.Capacity}");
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
                if(tours.All(t => t.CreatedByUserId != currentUser.Id))
                {
                    Console.WriteLine("No active tours created by the current user.");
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
        //public void DeleteTour(User currentUser)
        //{
        //    try
        //    {
        //        int id;
        //        while (true)
        //        {
        //            Console.Write("Enter tour ID to delete: ");
        //            string? idInput = Console.ReadLine();
        //            if (int.TryParse(idInput, out id))
        //            {
        //                if (id <= 0)
        //                {
        //                    Console.WriteLine("ID must be a positive integer. Please try again.");
        //                    continue;
        //                }
        //                break;
        //            }
        //            else
        //            {
        //                Console.WriteLine("Invalid ID format. Please enter a valid integer.");
        //            }
        //        }
        //        var tour = _tourService.GetTourById(id);
        //        if (tour == null)
        //        {
        //            Console.WriteLine($"No tour found with ID {id}.");
        //            return;
        //        }
        //        if (tour.CreatedByUserId != currentUser.Id)
        //        {
        //            Console.WriteLine("You are not the creator of this tour.");
        //            return;
        //        }
        //        _tourService.DeleteTour(tour.Id);
        //        Console.WriteLine($"Tour with ID {id} has been deleted successfully.");
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"An error occurred while deleting the tour: {ex.Message}");
        //    }
        //}
        public void SoftDeleteTour(User currentUser)
        {
            try
            {
                int id;
                while (true)
                {
                    Console.Write("Enter tour ID to soft delete: ");
                    string? idInput = Console.ReadLine();
                    if (int.TryParse(idInput, out id))
                    {
                        if (id <= 0)
                        {
                            Console.WriteLine("ID must be a positive integer. Please try again.");
                            continue;
                        }
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid ID format. Please enter a valid integer.");
                    }
                }
                var tour = _tourService.GetTourById(id);
                if (tour == null)
                {
                    Console.WriteLine($"No tour found with ID {id}.");
                    return;
                }
                if (tour.CreatedByUserId != currentUser.Id)
                {
                    Console.WriteLine("You are not the creator of this tour.");
                    return;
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
                int id;
                while (true)
                {
                    Console.Write("Enter tour ID to update: ");
                    string? idInput = Console.ReadLine();
                    if (int.TryParse(idInput, out id))
                    {
                        if (id <= 0)
                        {
                            Console.WriteLine("ID must be a positive integer. Please try again.");
                            continue;
                        }
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid ID format. Please enter a valid integer.");
                    }
                }
                var existingTour = _tourService.GetTourById(id);
                if(existingTour != null && existingTour.CreatedByUserId != currentUser.Id)
                {
                    Console.WriteLine("You are not the creator of this tour.");
                    return;
                }
                if (existingTour == null)
                {
                    Console.WriteLine($"No tour found with ID {id}.");
                    return;
                }
                if (existingTour.IsDeleted)
                {
                    Console.WriteLine("This tour has been deleted.");
                    return;
                }
                string? name;
                while (true)
                {
                    Console.Write("Enter new tour name: ");
                    name = Console.ReadLine();
                    name = name?.Trim();
                    name = string.Join(" ", name.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("No changes made.");
                        name = existingTour.Name;
                        break;
                    }
                    if (name.Any(char.IsDigit))
                    {
                        Console.WriteLine("Tour name cannot contain numbers. Please try again.");
                        continue;
                    }
                    if (name.Any(char.IsPunctuation))
                    {
                        Console.WriteLine("Tour name cannot contain punctuation. Please try again.");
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
                    destination = destination?.Trim();
                    destination = string.Join(" ", destination.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
                    if (string.IsNullOrWhiteSpace(destination))
                    {
                        Console.WriteLine("No changes made.");
                        destination = existingTour.Destination;
                        break;
                    }
                    if (destination.Any(char.IsDigit))
                    {
                        Console.WriteLine("Destination cannot contain numbers. Please try again.");
                        continue;
                    }
                    if (destination.Any(char.IsPunctuation))
                    {
                        Console.WriteLine("Destination cannot contain punctuation. Please try again.");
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
                    if (string.IsNullOrWhiteSpace(priceInput))
                    {
                        Console.WriteLine("No changes made.");
                        price = existingTour.Price;
                        break;
                    }
                    if (decimal.TryParse(priceInput, out decimal parsedPrice))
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
                    startDateInput = startDateInput.Trim();
                    if (string.IsNullOrWhiteSpace(startDateInput))
                    {
                        Console.WriteLine("No changes made.");
                        startDate = existingTour.StartDate;
                        break;
                    }
                    if (DateTime.TryParse(startDateInput, out DateTime parsedStartDate))
                    {
                        if (parsedStartDate < DateTime.Now)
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
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while updating the tour: {ex.Message}");
            }
        }
        public void GetToursByCreatorId(User currentUser)
        {
            try
            {
                var tours = _tourService.GetToursByCreatorId(currentUser.Id);
                if (tours == null || !tours.Any())
                {
                    Console.WriteLine("No tours found for the current user.");
                    return;
                }
                Console.WriteLine($"Tours created by {currentUser.FullName}:");
                Console.WriteLine("All Tours : ");
                foreach (var tour in tours)
                {
                    Console.WriteLine($"Id: {tour.Id}, Name: {tour.Name}, Destination: {tour.Destination}, Start Date: {tour.StartDate.ToShortDateString()}, Price: {tour.Price:C}, Capacity: {tour.Capacity}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while retrieving tours: {ex.Message}");
            }
        }
    }
}