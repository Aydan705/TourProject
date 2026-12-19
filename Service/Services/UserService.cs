using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Repository.Repositories.IRepositories;
using Service.Services.IServices;

namespace Service.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PasswordHasher<User> _passwordHasher = new();
        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public void AddUser(User user)
        {
            user.Email = user.Email.Trim().ToLowerInvariant();

            if (_unitOfWork.UserRepository.ExistsByEmail(user.Email))
            {
                throw new InvalidOperationException("Email already exists.");
            }
            user.Password = _passwordHasher.HashPassword(user, user.Password);
            _unitOfWork.UserRepository.Add(user);
            _unitOfWork.SaveChange();
        }
        public void UpdateUser(int? id, User user, string? newPassword)
        {
            if (id is null)
            {
                throw new ArgumentNullException(nameof(id));
            }
            var existingUser = _unitOfWork.UserRepository.GetById((int)id);
            if (existingUser is null)
            {
                throw new ArgumentException("User not found", nameof(id));
            }
            if (newPassword is not null)
            {
                existingUser.Password = _passwordHasher.HashPassword(
                    existingUser, newPassword);
            }
            existingUser.FullName = user.FullName;
            existingUser.Email = user.Email;

            _unitOfWork.SaveChange();
        }
        public void SoftDeleteUser(int? id)
        {
            if (id is null)
            {
                throw new ArgumentNullException(nameof(id));
            }
            var user = _unitOfWork.UserRepository.GetById(
                id.Value, "CreatedTours.Bookings", "Bookings");

            if (user is null)
            {
                throw new ArgumentException("User not found.", nameof(id));
            }
            _unitOfWork.UserRepository.SoftDelete(user);
            foreach (var booking in user.Bookings)
            {
                if (booking.Status == Status.Active)
                {
                    booking.Status = Status.Cancelled;
                }
            }
            foreach (var tour in user.CreatedTours)
            {
                tour.IsDeleted = true;

                foreach (var booking in tour.Bookings)
                {
                    if (booking.Status == Status.Active)
                    {
                        booking.Status = Status.Cancelled;
                    }
                }
            }
            _unitOfWork.SaveChange();
        }
        public List<User> GetAllUsers(params string[] includes)
        {
            return _unitOfWork.UserRepository.GetAll(includes);
        }
        public User? GetUserById(int? id, params string[] includes)
        {
            if (id is null) throw new ArgumentNullException(nameof(id));
            var user = _unitOfWork.UserRepository.GetById((int)id, includes);
            if (user is null)
            {
                throw new ArgumentException("User not found", nameof(id));
            }
            return user;
        }
        public User GetByEmail(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email)) throw new ArgumentNullException(nameof(email));
            email = email.Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(password)) throw new ArgumentNullException(nameof(password));
            var user = _unitOfWork.UserRepository.GetByEmail(email);

            if (user is null)
            {
                throw new UnauthorizedAccessException("Email və ya parol yanlışdır.");
            }

            var result = _passwordHasher.VerifyHashedPassword(
                user, user.Password, password);

            if (result == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedAccessException("Email və ya parol yanlışdır.");
            }

            return user;
        }
        public bool ExistsByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) throw new ArgumentNullException(nameof(email));
            return _unitOfWork.UserRepository.ExistsByEmail(email);
        }
        public bool IsCurrentPassword(User user, string password)
        {
            if (user is null) throw new ArgumentNullException(nameof(user));
            if (string.IsNullOrWhiteSpace(password)) throw new ArgumentNullException(nameof(password));
            //return _passwordHasher.VerifyHashedPassword(user, user.Password, password) == PasswordVerificationResult.Success;
            var result = _passwordHasher.VerifyHashedPassword(user, user.Password, password);

            if (result == PasswordVerificationResult.Failed)
            {
                return false;
            }

            return true;
        }
    }
}
