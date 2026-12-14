using Domain.Entities;

namespace Repository.Repositories.IRepositories
{
    public interface ITourRepository
    {
        List<Tour> GetToursByCreatorId(int creatorId, params string[] includes);
        void SoftDeleteTour(Tour tour);
        bool ExistsTour(Tour tour);
        List<Tour> GetActiveTours(params string[] includes);
    }
}
