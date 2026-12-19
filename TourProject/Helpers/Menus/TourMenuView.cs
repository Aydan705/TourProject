using Service.Helpers.Enums;

namespace TourProject.Helpers.Menus
{
    internal static class TourMenuView
    {
        public static void Show()
        {
            Console.WriteLine();
            Console.WriteLine("Tour Operations");
            Console.WriteLine($"{(int)TourMenu.Create}. Create Tour");
            Console.WriteLine($"{(int)TourMenu.List}. List Tours");
            Console.WriteLine($"{(int)TourMenu.ViewById}. View Tour by ID");
            Console.WriteLine($"{(int)TourMenu.Tours}. My Tours");
            Console.WriteLine($"{(int)TourMenu.Update}. Update Tour");
            Console.WriteLine($"{(int)TourMenu.Delete}. Delete Tour");
            Console.WriteLine($"{(int)TourMenu.Search}. Search Tours");
            Console.WriteLine($"{(int)TourMenu.Filter}. Filter Tours");
            Console.WriteLine($"{(int)TourMenu.AvailableSeats}. Check Available Seats");
            Console.WriteLine($"{(int)TourMenu.TopByBookedSeats}. Top Tours by Booked Seats");
            Console.WriteLine($"{(int)TourMenu.TopByOccupancy}. Top Tours by Occupancy");
            Console.WriteLine($"{(int)TourMenu.Back}. Back to Main Menu");
        }
    }
}
