using Domain.Entities;
using Repository.Data;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public User? GetByEmail(string email)
        {
            return _context.Users.FirstOrDefault(u => u.Email == email && !u.IsDeleted);
        }
        public bool ExistsByEmail(string email)
        {
            return _context.Users.Any(u => u.Email == email);
        }
        public void SoftDelete(User user)
        {
            user.IsDeleted = true;
            _context.Users.Update(user);
        }
    }
}
