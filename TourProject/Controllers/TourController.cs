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
        public TourController()
        {
            IUnitOfWork unitOfWork = new UnitOfWork(new AppDbContext());
            _tourService = new TourService(unitOfWork);
        }
        public void AddTour()
        {
            try
            {
                string ? name;
                while (true)
                {
                    Console.Write("Enter tour name: ");
                    name = Console.ReadLine();
                    name = name?.Trim();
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
                    name = string.Join(" ", name.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
                    name = name.ToSentenceCase();
                    break;
                }
                string? destination;
                while (true)
                {
                    Console.Write("Enter destination: ");
                    destination = Console.ReadLine();
                    destination = destination?.Trim();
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
                    destination = string.Join(" ", destination.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
                    destination = destination.ToSentenceCase();
                    break;
                }
                decimal? price;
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
                int? capacity;
                while (true)
                {
                    Console.Write("Enter capacity: ");
                    string? capacityInput = Console.ReadLine();
                    if (int.TryParse(capacityInput, out int parsedCapacity))
                    {
                        if (parsedCapacity < 0)
                        {
                            Console.WriteLine("Capacity cannot be negative. Please try again.");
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
                //name,destination ,startdate,price,capacity
                //Console.Write("Enter tour name: ");
                //string? name = Console.ReadLine();
                //Console.Write("Enter destination: ");
                //string? destination = Console.ReadLine();
                ////Console.Write("Enter start date (yyyy-MM-dd): ");
                ////DateTime startDate;
                ////while (!DateTime.TryParse(Console.ReadLine(), out startDate))
                ////{
                ////    Console.WriteLine("Invalid date format. Please enter the date in yyyy-MM-dd format.");
                ////    Console.Write("Enter start date (yyyy-MM-dd): ");
                ////}
                //Console.Write("Enter price: ");
                //decimal price;
                //while (!decimal.TryParse(Console.ReadLine(), out price))
                //{
                //    Console.WriteLine("Invalid price format. Please enter a valid decimal number.");
                //    Console.Write("Enter price: ");
                //}
                //Console.Write("Enter capacity: ");
                //int capacity;
                //while (!int.TryParse(Console.ReadLine(), out capacity))
                //{
                //    Console.WriteLine("Invalid capacity format. Please enter a valid integer.");
                //    Console.Write("Enter capacity: ");
                //}
                //var tour = new Domain.Entities.Tour(name, destination, startDate, price, capacity);
                //_tourService.AddTour(tour);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while adding the tour: {ex.Message}");
            }
        }
    }
}
