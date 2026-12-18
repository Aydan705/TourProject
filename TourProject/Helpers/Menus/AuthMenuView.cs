using Service.Helpers.Enums;

namespace TourProject.Helpers.Menus
{
    internal static class AuthMenuView
    {
        public static void Show()
        {
            Console.WriteLine();
            Console.WriteLine("Account");
            Console.WriteLine($"{(int)AuthMenu.Register}. Register");
            Console.WriteLine($"{(int)AuthMenu.Login}. Login");
            Console.WriteLine($"{(int)AuthMenu.Exit}. Exit");
        }
    }
}
