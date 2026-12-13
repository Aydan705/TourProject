using Repository.Data;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        //public UserRepository UserRepository => throw new NotImplementedException();

        //UserRepository IUnitOfWork.UserRepository { get; }
        public UserRepository UserRepository { get; }
        public TourRepository TourRepository { get; }
        public BookingRepository BookingRepository { get; }
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            UserRepository = new UserRepository(context);
            TourRepository = new TourRepository(context);
            BookingRepository = new BookingRepository(context);
        }
        public void Dispose()
        {
            _context.Dispose();
        }

        public void SaveChange()
        {
            _context.SaveChanges();
        }
    }
}
