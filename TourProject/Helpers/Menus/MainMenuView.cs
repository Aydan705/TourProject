using Service.Helpers.Enums;

namespace TourProject.Helpers.Menus
{
    internal static class MainMenuView
    {
        public static void Show(string fullName)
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
    }
}
