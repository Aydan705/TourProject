using Domain.Entities;
using Repository.Data;
using Repository.Repositories;
using Service.Helpers.Enums;
using Service.Services;
using TourProject.Controllers;

int? currentUserId = null;

while (true)
{
    if (currentUserId is null)
    {
        ShowAuthMenu();
        Console.Write("Please select an option: ");
        string? authInput = Console.ReadLine();
        if (authInput is null)
        {
            return;
        }

        if (!int.TryParse(authInput, out int authOption))
        {
            Console.WriteLine("Please enter a valid number.");
            continue;
        }

        switch (authOption)
        {
            case (int)AuthMenu.Register:
                new UserController().AddUser();
                break;
            case (int)AuthMenu.Login:
                currentUserId = new UserController().GetByEmail()?.Id;
                break;
            case (int)AuthMenu.Exit:
                return;
            default:
                Console.WriteLine("Please select an option from the menu.");
                break;
        }

        continue;
    }

    User? currentUser;
    using (var unitOfWork = new UnitOfWork(new AppDbContext()))
    {
        currentUser = unitOfWork.UserRepository.GetById(currentUserId.Value);
    }

    if (currentUser is null || currentUser.IsDeleted)
    {
        currentUserId = null;
        continue;
    }

    ShowMainMenu(currentUser.FullName);
    Console.Write("Please select an option: ");
    string? mainInput = Console.ReadLine();
    if (mainInput is null)
    {
        return;
    }

    if (!int.TryParse(mainInput, out int mainOption))
    {
        Console.WriteLine("Please enter a valid number.");
        continue;
    }

    switch (mainOption)
    {
        case (int)MainMenu.Tours:
            RunTourMenu(currentUser);
            break;
        case (int)MainMenu.Bookings:
            RunBookingMenu(currentUser);
            break;
        case (int)MainMenu.UpdateProfile:
            new UserController().UpdateUser(currentUser);
            break;
        case (int)MainMenu.DeleteAccount:
            new UserController().DeleteUser(currentUser);
            break;
        case (int)MainMenu.Logout:
            currentUserId = null;
            break;
        case (int)MainMenu.Exit:
            return;
        default:
            Console.WriteLine("Please select an option from the menu.");
            break;
    }
}

static void RunTourMenu(User currentUser)
{
    while (true)
    {
        ShowTourMenu();
        Console.Write("Please select an option: ");
        string? input = Console.ReadLine();
        if (input is null)
        {
            return;
        }

        if (!int.TryParse(input, out int tourOption))
        {
            Console.WriteLine("Please enter a valid number.");
            continue;
        }

        if (tourOption == (int)TourMenu.Back)
        {
            return;
        }

        using var unitOfWork = new UnitOfWork(new AppDbContext());
        var tourController = new TourController(unitOfWork);

        switch (tourOption)
        {
            case (int)TourMenu.Create:
                tourController.AddTour(currentUser);
                break;
            case (int)TourMenu.List:
                tourController.GetAllTours(currentUser);
                break;
            case (int)TourMenu.ViewById:
                tourController.GetTourById(currentUser);
                break;
            case (int)TourMenu.Tours:
                tourController.GetToursByCreatorId(currentUser);
                break;
            case (int)TourMenu.Update:
                tourController.GetAllTours(currentUser);
                tourController.UpdateTour(currentUser);
                break;
            case (int)TourMenu.Delete:
                tourController.GetAllTours(currentUser);
                tourController.SoftDeleteTour(currentUser);
                break;
            case (int)TourMenu.Search:
                tourController.SearchTours(currentUser);
                break;
            case (int)TourMenu.Filter:
                tourController.FilterTours(currentUser);
                break;
            case (int)TourMenu.AvailableSeats:
                tourController.GetAvailableSeats(currentUser);
                break;
            case (int)TourMenu.TopByBookedSeats:
                tourController.GetMostBookedTours(currentUser);
                break;
            case (int)TourMenu.TopByOccupancy:
                tourController.GetMostBookedToursWithPercent(currentUser);
                break;
            default:
                Console.WriteLine("Please select an option from the menu.");
                break;
        }
    }
}

static void RunBookingMenu(User currentUser)
{
    while (true)
    {
        ShowBookingMenu();
        Console.Write("Please select an option: ");
        string? input = Console.ReadLine();
        if (input is null)
        {
            return;
        }

        if (!int.TryParse(input, out int bookingOption))
        {
            Console.WriteLine("Please enter a valid number.");
            continue;
        }

        if (bookingOption == (int)BookingMenu.Back)
        {
            return;
        }

        using var unitOfWork = new UnitOfWork(new AppDbContext());
        var bookingController = new BookingController(unitOfWork);
        var tourController = new TourController(unitOfWork);
        switch (bookingOption)
        {
            case (int)BookingMenu.Create:
            {
                var tourService = new TourService(unitOfWork);
                bool hasTour = tourService.GetActiveTours()
                    .Any(tour => tour.StartDate.Date >= DateTime.Today);

                if (!hasTour)
                {
                    Console.WriteLine("To create a booking, first create a current or upcoming tour.");
                    //var tourController = new TourController(unitOfWork);
                    tourController.AddTour(currentUser);

                    var tours = tourService.GetActiveTours()
                        .Where(tour => tour.StartDate.Date >= DateTime.Today)
                        .ToList();

                    if (tours.Count == 0)
                    {
                        Console.WriteLine("No tour was created. Returning to the booking menu.");
                        break;
                    }

                    foreach (Tour tour in tours)
                    {
                        Console.WriteLine($"Tour ID: {tour.Id}, Name: {tour.Name}");
                    }
                }
                tourController.GetAllTours(currentUser);
                bookingController.CreateBooking(currentUser);
                break;
            }

            case (int)BookingMenu.Bookings:
                tourController.GetAllTours(currentUser);
                bookingController.ListAllBookings(currentUser);
                break;
            case (int)BookingMenu.ViewById:
                bookingController.GetBookingById(currentUser);
                break;
            case (int)BookingMenu.Update:
                bookingController.GetBookingsByUserId(currentUser);
                bookingController.UpdateBooking(currentUser);
                break;
            case (int)BookingMenu.Cancel:
                bookingController.GetBookingsByUserId(currentUser);
                bookingController.CancelBooking(currentUser);
                break;
            case (int)BookingMenu.Activate:
                bookingController.ActivateBooking(currentUser);
                break;
            case (int)BookingMenu.ViewByTourId:
                bookingController.GetBookingsByTourId();
                break;
            case (int)BookingMenu.Search:
                bookingController.SearchBookings(currentUser);
                break;
            case (int)BookingMenu.Filter:
                bookingController.FilterBookings(currentUser);
                break;
            default:
                Console.WriteLine("Please select an option from the menu.");
                break;
        }
    }
}

static void ShowAuthMenu()
{
    Console.WriteLine();
    Console.WriteLine("Account");
    Console.WriteLine($"{(int)AuthMenu.Register}. Register");
    Console.WriteLine($"{(int)AuthMenu.Login}. Login");
    Console.WriteLine($"{(int)AuthMenu.Exit}. Exit");
}

static void ShowMainMenu(string fullName)
{
    Console.WriteLine();
    Console.WriteLine($"Welcome, {fullName}");
    Console.WriteLine($"{(int)MainMenu.Tours}. Tour Operations");
    Console.WriteLine($"{(int)MainMenu.Bookings}. Booking Operations");
    Console.WriteLine($"{(int)MainMenu.UpdateProfile}. Update Profile");
    Console.WriteLine($"{(int)MainMenu.DeleteAccount}. Delete Account");
    Console.WriteLine($"{(int)MainMenu.Logout}. Logout");
    Console.WriteLine($"{(int)MainMenu.Exit}. Exit");
}

static void ShowTourMenu()
{
    Console.WriteLine();
    Console.WriteLine("Tour Operations");
    Console.WriteLine($"{(int)TourMenu.Create}. Create Tour");
    Console.WriteLine($"{(int)TourMenu.List}. List Tours");
    Console.WriteLine($"{(int)TourMenu.ViewById}. View Tour by ID");
    Console.WriteLine($"{(int)TourMenu.Tours}. Tours");
    Console.WriteLine($"{(int)TourMenu.Update}. Update Tour");
    Console.WriteLine($"{(int)TourMenu.Delete}. Delete Tour");
    Console.WriteLine($"{(int)TourMenu.Search}. Search Tours");
    Console.WriteLine($"{(int)TourMenu.Filter}. Filter Tours");
    Console.WriteLine($"{(int)TourMenu.AvailableSeats}. Check Available Seats");
    Console.WriteLine($"{(int)TourMenu.TopByBookedSeats}. Top Tours by Booked Seats");
    Console.WriteLine($"{(int)TourMenu.TopByOccupancy}. Top Tours by Occupancy");
    Console.WriteLine($"{(int)TourMenu.Back}. Back to Main Menu");
}

static void ShowBookingMenu()
{
    Console.WriteLine();
    Console.WriteLine("Booking Operations");
    Console.WriteLine($"{(int)BookingMenu.Create}. Create Booking");
    Console.WriteLine($"{(int)BookingMenu.Bookings}. Bookings");
    Console.WriteLine($"{(int)BookingMenu.ViewById}. View Booking by ID");
    Console.WriteLine($"{(int)BookingMenu.Update}. Update Booking");
    Console.WriteLine($"{(int)BookingMenu.Cancel}. Cancel Booking");
    Console.WriteLine($"{(int)BookingMenu.Activate}. Activate Booking");
    Console.WriteLine($"{(int)BookingMenu.ViewByTourId}. View Bookings by Tour ID");
    Console.WriteLine($"{(int)BookingMenu.Search}. Search Bookings");
    Console.WriteLine($"{(int)BookingMenu.Filter}. Filter Bookings");
    Console.WriteLine($"{(int)BookingMenu.Back}. Back to Main Menu");
}
