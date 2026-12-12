namespace Repository.Repositories.IRepositories
{
    public interface IUnitOfWork : IDisposable
    {
        UserRepository UserRepository { get; }
        TourRepository TourRepository { get; }
        void SaveChange();
        void Dispose();
    }
}
