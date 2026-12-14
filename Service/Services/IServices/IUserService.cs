using Domain.Entities;

namespace Service.Services.IServices
{
    public interface IUserService
    {
        void AddUser(User user);
        void UpdateUser(int? id,User user);
        void DeleteUser(int? id);
        List<User> GetAllUsers(params string[] includes);
        //List<User> GetAllUsersWith();
        User? GetUserById(int? id, params string[] includes);
        User? GetByEmail(string email, string password);
        bool ExistsByEmail(string email);

    }
}
