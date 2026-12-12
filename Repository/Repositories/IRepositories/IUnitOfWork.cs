namespace Repository.Repositories.IRepositories
{
    public interface IUnitOfWork : IDisposable
    {
        UserRepository UserRepository { get; }
        void SaveChange();
        void Dispose();
    }
}
