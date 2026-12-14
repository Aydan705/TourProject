using Domain.Entities;

namespace Repository.Repositories.IRepositories
{
    public interface IUserRepository
    {
        User? GetByEmail(string email, string password);
        bool ExistsByEmail(string email);
    }
}
