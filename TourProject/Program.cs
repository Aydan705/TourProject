using Repository.Repositories;
using Repository.Repositories.IRepositories;
using Service.Services;
using Service.Services.IServices;
using TourProject.Controllers;

//Console.WriteLine("Hello, World!");
using IUnitOfWork unitOfWork = new UnitOfWork(new Repository.Data.AppDbContext());
IUserService userService = new UserService(unitOfWork);

//var userController = new UserController();
////userController.AddUser();
//var user = userController.GetByEmail();
//Console.WriteLine(user.FullName);

//userController.GetByEmail();

