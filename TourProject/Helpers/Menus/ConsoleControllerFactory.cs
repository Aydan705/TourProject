using Domain.Entities;
using Repository.Data;
using Repository.Repositories;
using Service.Services;
using TourProject.Controllers;

namespace TourProject.Helpers.Menus
{
    internal sealed class ConsoleControllerFactory
    {
        public UserController CreateUserController()
        {
            return new UserController();
        }
        public TourController CreateTourController(UnitOfWork unitOfWork)
        {
            return new TourController(unitOfWork);
        }

        public BookingController CreateBookingController(UnitOfWork unitOfWork)
        {
            return new BookingController(unitOfWork);
        }

        public UnitOfWork CreateUnitOfWork()
        {
            return new UnitOfWork(new AppDbContext());
        }


        public TourService CreateTourService(UnitOfWork unitOfWork)
        {
            return new TourService(unitOfWork);
        }

        public User? LoadCurrentUser(int userId)
        {
            using var unitOfWork = CreateUnitOfWork();
            return unitOfWork.UserRepository.GetById(userId);
        }
    }
}
