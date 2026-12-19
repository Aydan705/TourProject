using Domain.Entities;
using Service.Helpers.Enums;
using Service.Services;
using TourProject.Controllers;

namespace TourProject.Helpers.Menus
{
    internal sealed class ConsoleApplication
    {
        private readonly ConsoleControllerFactory _controllerFactory = new ConsoleControllerFactory();

        public void Run()
        {
            int? currentUserId = null;

            while (true)
            {
                if (currentUserId is null)
                {
                    AuthMenuView.Show();
                    Console.Write("Please select an option: ");
                    string? authInput = Console.ReadLine();
                    if (authInput is null)
                    {
                        return;
                    }

                    if (!TryParseMenuOption(authInput, out int authOption))
                    {
                        Console.WriteLine("Please enter a valid number.");
                        continue;
                    }

                    switch (authOption)
                    {
                        case (int)AuthMenu.Register:
                            _controllerFactory.CreateUserController().AddUser();
                            break;
                        case (int)AuthMenu.Login:
                            currentUserId = _controllerFactory.CreateUserController().GetByEmail()?.Id;
                            break;
                        case (int)AuthMenu.Exit:
                            return;
                        default:
                            Console.WriteLine("Please select an option from the menu.");
                            break;
                    }

                    continue;
                }

                User? currentUser = _controllerFactory.LoadCurrentUser(currentUserId.Value);

                if (currentUser is null || currentUser.IsDeleted)
                {
                    currentUserId = null;
                    continue;
                }

                MainMenuView.Show(currentUser.FullName);
                Console.Write("Please select an option: ");
                string? mainInput = Console.ReadLine();
                if (mainInput is null)
                {
                    return;
                }

                if (!TryParseMenuOption(mainInput, out int mainOption))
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
                        _controllerFactory.CreateUserController().UpdateUser(currentUser);
                        break;
                    case (int)MainMenu.DeleteAccount:
                        _controllerFactory.CreateUserController().DeleteUser(currentUser);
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
        }

        private static bool TryParseMenuOption(string input, out int option)
        {
            if (!int.TryParse(input, out option))
            {
                return false;
            }

            return option != 0 || !input.TrimStart().StartsWith('-');
        }

    private void RunTourMenu(User currentUser)
    {
        while (true)
        {
            TourMenuView.Show();
            Console.Write("Please select an option: ");
            string? input = Console.ReadLine();
            if (input is null)
            {
                return;
            }

            if (!TryParseMenuOption(input, out int tourOption))
            {
                Console.WriteLine("Please enter a valid number.");
                continue;
            }

            if (tourOption == (int)TourMenu.Back)
            {
                return;
            }

            using var unitOfWork = _controllerFactory.CreateUnitOfWork();
            var tourController = _controllerFactory.CreateTourController(unitOfWork);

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
                    tourController.UpdateTour(currentUser);
                    break;
                case (int)TourMenu.Delete:
                    tourController.GetToursByCreatorId(currentUser);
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

    private void RunBookingMenu(User currentUser)
    {
        while (true)
        {
            BookingMenuView.Show();
            Console.Write("Please select an option: ");
            string? input = Console.ReadLine();
            if (input is null)
            {
                return;
            }

            if (!TryParseMenuOption(input, out int bookingOption))
            {
                Console.WriteLine("Please enter a valid number.");
                continue;
            }

            if (bookingOption == (int)BookingMenu.Back)
            {
                return;
            }

            using var unitOfWork = _controllerFactory.CreateUnitOfWork();
            var bookingController = _controllerFactory.CreateBookingController(unitOfWork);
            var tourController = _controllerFactory.CreateTourController(unitOfWork);
            switch (bookingOption)
            {
                case (int)BookingMenu.Create:
                    var tourService = _controllerFactory.CreateTourService(unitOfWork);
                    CreateBookingWithTourCheck(currentUser, tourService, tourController, bookingController);
                    break;

                case (int)BookingMenu.Bookings:
                    bookingController.ListAllBookings(currentUser);
                    break;
                case (int)BookingMenu.MyBookings:
                    bookingController.GetBookingsByUserId(currentUser);
                    break;
                case (int)BookingMenu.ViewById:
                    bookingController.GetBookingById(currentUser);
                    break;
                case (int)BookingMenu.Update:
                    bookingController.UpdateBooking(currentUser);
                    break;
                case (int)BookingMenu.Cancel:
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

    private static void CreateBookingWithTourCheck(
        User currentUser,
        TourService tourService,
        TourController tourController,
        BookingController bookingController)
    {
        bool hasTour = tourService.GetActiveTours()
            .Any(tour => tour.StartDate.Date >= DateTime.Today);

        if (!hasTour)
        {
            Console.WriteLine("To create a booking, first create a current or upcoming tour.");
            tourController.AddTour(currentUser);

            var tours = tourService.GetActiveTours()
                .Where(tour => tour.StartDate.Date >= DateTime.Today)
                .ToList();

            if (tours.Count == 0)
            {
                Console.WriteLine("No tour was created. Returning to the booking menu.");
                return;
            }

            foreach (Tour tour in tours)
            {
                Console.WriteLine($"Tour ID: {tour.Id}, Name: {tour.Name}");
            }
        }

        tourController.GetAllTours(currentUser);
        bookingController.CreateBooking(currentUser);
    }
    }
}
