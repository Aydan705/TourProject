using Domain.Entities;
using Repository.Data;
using Repository.Repositories;
using Repository.Repositories.IRepositories;
using Service.Helpers.Extensions;
using Service.Services;
using Service.Services.IServices;
using System.Text.RegularExpressions;

namespace TourProject.Controllers
{
    public class UserController
    {
        private readonly IUserService _userService;
        public UserController()
        {
            IUnitOfWork unitOfWork = new UnitOfWork(new AppDbContext());
            _userService = new UserService(unitOfWork);
        }
        public void AddUser()
        {
            try
            {
                string? fullName;
                while (true)
                {
                    Console.Write("Enter full name: ");
                    fullName = Console.ReadLine();
                    fullName = fullName?.Trim();
                    if (fullName is null)
                    {
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(fullName))
                    {
                        Console.WriteLine("Full name cannot be empty. Please try again.");
                        continue;
                    }
                    if (fullName.Any(char.IsDigit))
                    {
                        Console.WriteLine("Full name cannot contain numbers. Please try again.");
                        continue;
                    }
                    if (fullName.Any(char.IsPunctuation))
                    {
                        Console.WriteLine("Full name cannot contain punctuation. Please try again.");
                        continue;
                    }
                    string[] nameParts = fullName.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                    if (!HasValidNameLengths(nameParts))
                    {
                        Console.WriteLine("First name must have at least 3 characters and last name at least 6.");
                        continue;
                    }

                    fullName = string.Join(" ", nameParts).FormatFullName();

                    break;
                }
                string? email;
                while (true)
                {
                    Console.Write("Enter email: ");
                    email = Console.ReadLine();
                    if (email is null)
                    {
                        return;
                    }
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
                    if (!Regex.IsMatch(email, @"\A[^@\s]+@(?:[A-Za-z0-9-]+\.)+[A-Za-z]{2,}\z"))
                    {
                        Console.WriteLine("Please enter a valid email address.");
                        continue;
                    }
                    if (_userService.ExistsByEmail(email))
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
                    if (password is null)
                    {
                        return;
                    }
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
                string? confirmPassword;
                while (true)
                {
                    Console.Write("Confirm password: ");
                    confirmPassword = Console.ReadLine();
                    if (confirmPassword is null)
                    {
                        return;
                    }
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
                Console.WriteLine("User added successfully.");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding user: {ex.Message}");
            }
        }
        public void UpdateUser(User currentUser)
        {
            try
            {
                Console.WriteLine($"Current full name: {currentUser.FullName}");

                string? fullName;
                while (true)
                {
                    Console.Write("Enter new full name (or press Enter to keep current): ");
                    fullName = Console.ReadLine();
                    if (fullName is null)
                    {
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(fullName))
                    {
                        fullName = currentUser.FullName;
                        Console.WriteLine("No changes made to full name.");
                        break;
                    }
                    if (fullName.Any(char.IsDigit))
                    {
                        Console.WriteLine("Full name cannot contain numbers. Please try again.");
                        continue;
                    }
                    if (fullName.Any(char.IsPunctuation))
                    {
                        Console.WriteLine("Full name cannot contain punctuation. Please try again.");
                        continue;
                    }

                    string[] nameParts = fullName.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                    if (!HasValidNameLengths(nameParts))
                    {
                        Console.WriteLine("First name must have at least 3 characters and last name at least 6.");
                        continue;
                    }

                    fullName = string.Join(" ", nameParts).FormatFullName();
                    break;
                }
                Console.Write("Enter new email (or press Enter to keep current): ");
                string? email;
                while (true)
                {
                    email = Console.ReadLine();
                    if (email is null)
                    {
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(email))
                    {
                        email = currentUser.Email;
                        Console.WriteLine("No changes made to email.");
                        break;
                    }
                    email = email.Trim().ToLowerInvariant();
                    string currentEmail = currentUser.Email.Trim().ToLowerInvariant();

                    if (email == currentEmail)
                    {
                        Console.WriteLine("This is your current email. Press Enter to keep it, or enter a different email.");
                        Console.Write("Enter new email (or press Enter to keep current): ");
                        continue;
                    }

                    if (_userService.ExistsByEmail(email))
                    {
                        Console.WriteLine("This email is already in use. Please enter a different email.");
                        Console.Write("Enter new email (or press Enter to keep current): ");
                        continue;
                    }
                    if (email.Any(char.IsWhiteSpace))
                    {
                        Console.WriteLine("Email cannot contain spaces. Please try again.");
                        Console.Write("Enter new email (or press Enter to keep current): ");
                        continue;
                    }
                    if (!Regex.IsMatch(email, @"\A[^@\s]+@(?:[A-Za-z0-9-]+\.)+[A-Za-z]{2,}\z"))
                    {
                        Console.WriteLine("Please enter a valid email address or press Enter to keep current.");
                        continue;
                    }
                    break;
                }
                string? password;
                while (true)
                {
                    Console.Write("Enter new password (or press Enter to keep current): ");
                    password = Console.ReadLine();
                    if(password is null)
                    {
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(password))
                    {
                        password = null;
                        Console.WriteLine("No changes made to password.");
                        break;
                    }
                    if (_userService.IsCurrentPassword(currentUser, password))
                    {
                        Console.WriteLine("This is your current password. Enter a different password or press Enter to keep it.");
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
                var updatedUser = new User
                {
                    FullName = fullName,
                    Email = email,
                    Password = password
                };

                _userService.UpdateUser(currentUser.Id, updatedUser, password);
                Console.WriteLine("User updated successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating user: {ex.Message}");
            }
        }
        private static bool HasValidNameLengths(string[] nameParts)
        {
            return nameParts.Length >= 2 &&
                nameParts[0].Length >= 3 &&
                nameParts[nameParts.Length - 1].Length >= 6;
        }

        public void DeleteUser(User currentUser)
        {
            try
            {
                Console.WriteLine("Can you confirm deletion of your account? (y/n)");
                string? confirmation = Console.ReadLine();
                if (string.Equals(confirmation, "y", StringComparison.OrdinalIgnoreCase))
                {
                    _userService.SoftDeleteUser(currentUser.Id);
                    Console.WriteLine("User deleted successfully.");

                }
                else
                {
                    Console.WriteLine("Deletion cancelled.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting user: {ex.Message}");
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
                    if (email is null)
                    {
                        return null;
                    }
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
                    if (!Regex.IsMatch(email, @"\A[^@\s]+@(?:[A-Za-z0-9-]+\.)+[A-Za-z]{2,}\z"))
                    {
                        Console.WriteLine("Please enter a valid email address.");
                        continue;
                    }

                    break;
                }
                string? password;
                while (true)
                {
                    Console.Write("Enter password: ");
                    password = Console.ReadLine();
                    if(password is null)
                    {
                        return null;
                    }       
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
            catch (Exception ex) when (ex is UnauthorizedAccessException or FormatException)
            {
                Console.WriteLine("Email və ya parol yanlışdır.");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving user: {ex.Message}");
                return null;
            }
        }
    }
}
