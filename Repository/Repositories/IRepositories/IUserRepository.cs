using Domain.Entities;

namespace Repository.Repositories.IRepositories
{
    public interface IUserRepository
    {
        //User? GetByEmail(string email, string password);
        User? GetByEmail(string email);
        //bool IsDeleted(string email);
        void SoftDelete(User user);
        bool ExistsByEmail(string email);
    }
}
