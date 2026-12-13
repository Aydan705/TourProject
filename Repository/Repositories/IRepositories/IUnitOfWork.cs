namespace Repository.Repositories.IRepositories
{
    public interface IUnitOfWork : IDisposable
    {
        UserRepository UserRepository { get; }
        TourRepository TourRepository { get; }
        BookingRepository BookingRepository { get; }

        void SaveChange();
        void Dispose();
    }
}
