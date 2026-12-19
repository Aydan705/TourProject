using Service.Helpers.Enums;

namespace TourProject.Helpers.Menus
{
    internal static class BookingMenuView
    {
        public static void Show()
        {
            Console.WriteLine();
            Console.WriteLine("Booking Operations");
            Console.WriteLine($"{(int)BookingMenu.Create}. Create Booking");
            Console.WriteLine($"{(int)BookingMenu.Bookings}. Bookings");
            Console.WriteLine($"{(int)BookingMenu.MyBookings}. My Bookings");
            Console.WriteLine($"{(int)BookingMenu.ViewById}. View Booking by ID");
            Console.WriteLine($"{(int)BookingMenu.Update}. Update Booking");
            Console.WriteLine($"{(int)BookingMenu.Cancel}. Cancel Booking");
            Console.WriteLine($"{(int)BookingMenu.Activate}. Activate Booking");
            Console.WriteLine($"{(int)BookingMenu.ViewByTourId}. View Bookings by Tour ID");
            Console.WriteLine($"{(int)BookingMenu.Search}. Search Bookings");
            Console.WriteLine($"{(int)BookingMenu.Filter}. Filter Bookings");
            Console.WriteLine($"{(int)BookingMenu.Back}. Back to Main Menu");
        }
    }
}
