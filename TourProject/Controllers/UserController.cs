using Domain.Entities;
using Repository.Data;
using Repository.Repositories;
using Repository.Repositories.IRepositories;
using Service.Helpers.Extensions;
using Service.Services;
using Service.Services.IServices;
using System.Xml.Linq;

namespace TourProject.Controllers
{
    public class UserController
    {
        private readonly IUserService _userService;
        public UserController()
        {
            IUnitOfWork unitOfWork = new UnitOfWork(new AppDbContext());
            _userService =new UserService(unitOfWork);
        }
        public void AddUser()
        {
            //_userService.AddUser(user);
            try
            {
                string? fullName;
                while (true)
                {
                    Console.Write("Enter full name: ");
                    fullName = Console.ReadLine();
                    fullName = fullName?.Trim();
                    if (string.IsNullOrWhiteSpace(fullName))
                    {
                        Console.WriteLine("Full name cannot be empty. Please try again.");
                        continue;
                    }
                    if(fullName.Any(char.IsDigit))
                    {
                        Console.WriteLine("Full name cannot contain numbers. Please try again.");
                        continue;
                    }
                    if(fullName.Any(char.IsPunctuation))
                    {
                        Console.WriteLine("Full name cannot contain punctuation. Please try again.");
                        continue;
                    }
                    fullName = string.Join(" ", fullName.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
                    fullName = fullName.FormatFullName();

                    break;
                }
                string? email;
                while (true)
                {
                    Console.Write("Enter email: ");
                    email = Console.ReadLine();
                    email = email?.Trim();
                    if (string.IsNullOrWhiteSpace(email))
                    {
                        Console.WriteLine("Email cannot be empty. Please try again.");
                        continue;
                    }
                    if (email.Any(char.IsWhiteSpace))
                    {
                        Console.WriteLine("Email cannot contain spaces. Please try again.");
                        continue;
                    }
                    if(!email.Contains("@") || !email.Contains("."))
                    {
                        Console.WriteLine("Email must contain '@' and '.'. Please try again.");
                        continue;
                    }
                    if(_userService.ExistsByEmail(email))
                    {
                        Console.WriteLine("Email already exists. Please try again.");
                        continue;
                    }
                    break;
                }
                string? password;
                while (true)
                {
                    Console.Write("Enter password: ");
                    password = Console.ReadLine();
                    password = password?.Trim();
                    if (string.IsNullOrWhiteSpace(password))
                    {
                        Console.WriteLine("Password cannot be empty. Please try again.");
                        continue;
                    }
                    if (password.Length < 8)
                    {
                        Console.WriteLine("Password must be at least 8 characters long. Please try again.");
                        continue;
                    }
                    if(password.Any(char.IsWhiteSpace))
                    {
                        Console.WriteLine("Password cannot contain spaces. Please try again.");
                        continue;
                    }
                    if (!password.Any(char.IsUpper))
                    {
                        Console.WriteLine("Password must contain at least one uppercase letter. Please try again.");
                        continue;
                    }
                    if (!password.Any(char.IsLower))
                    {
                        Console.WriteLine("Password must contain at least one lowercase letter. Please try again.");
                        continue;
                    }
                    if (!password.Any(char.IsDigit))
                    {
                        Console.WriteLine("Password must contain at least one digit. Please try again.");
                        continue;
                    }
                    if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
                    {
                        Console.WriteLine("Password must contain at least one special character. Please try again.");
                        continue;
                    }
                    break;
                }
                string? confirmPassword;
                while (true)
                {
                    Console.Write("Confirm password: ");
                    confirmPassword = Console.ReadLine();
                    confirmPassword = confirmPassword?.Trim();
                    if (string.IsNullOrWhiteSpace(confirmPassword))
                    {
                        Console.WriteLine("Confirm password cannot be empty. Please try again.");
                        continue;
                    }
                    if (confirmPassword != password)
                    {
                        Console.WriteLine("Passwords do not match. Please try again.");
                        continue;
                    }
                    break;
                }
                User user = new User
                {
                    FullName = fullName,
                    Email = email,
                    Password = password
                };

                _userService.AddUser(user);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding user: {ex.Message}");
            }
        }

        public User? GetByEmail()
        {
            try
            {
                string? email;
                while (true)
                {
                    Console.Write("Enter email: ");
                    email = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(email))
                    {
                        Console.WriteLine("Email cannot be empty. Please try again.");
                        continue;
                    }
                    if (email.Any(char.IsWhiteSpace))
                    {
                        Console.WriteLine("Email cannot contain spaces. Please try again.");
                        continue;
                    }
                    if (!email.Contains("@") || !email.Contains("."))
                    {
                        Console.WriteLine("Email must contain '@' and '.'. Please try again.");
                        continue;
                    }

                    break;
                }
                string? password;
                while (true)
                {
                    Console.Write("Enter password: ");
                    password = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(password))
                    {
                        Console.WriteLine("Password cannot be empty. Please try again.");
                        continue;
                    }
                    if (password.Length < 8)
                    {
                        Console.WriteLine("Password must be at least 8 characters long. Please try again.");
                        continue;
                    }
                    if (password.Any(char.IsWhiteSpace))
                    {
                        Console.WriteLine("Password cannot contain spaces. Please try again.");
                        continue;
                    }
                    if (!password.Any(char.IsUpper))
                    {
                        Console.WriteLine("Password must contain at least one uppercase letter. Please try again.");
                        continue;
                    }
                    if (!password.Any(char.IsLower))
                    {
                        Console.WriteLine("Password must contain at least one lowercase letter. Please try again.");
                        continue;
                    }
                    if (!password.Any(char.IsDigit))
                    {
                        Console.WriteLine("Password must contain at least one digit. Please try again.");
                        continue;
                    }
                    if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
                    {
                        Console.WriteLine("Password must contain at least one special character. Please try again.");
                        continue;
                    }
                    break;
                }
                var user = _userService.GetByEmail(email, password);
                return user;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving user: {ex.Message}");
                return null;
            }
        }
    }
}
