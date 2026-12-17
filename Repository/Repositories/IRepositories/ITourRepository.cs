using Domain.Entities;
using static Microsoft.Data.SqlClient.Internal.SqlClientEventSource;

namespace Repository.Repositories.IRepositories
{
    public interface ITourRepository
    {
        List<Tour> GetToursByCreatorId(int creatorId, params string[] includes);
        void SoftDeleteTour(Tour tour);
        bool ExistsTour(Tour tour);
        List<Tour> GetActiveTours(params string[] includes);
        List<Tour> SearchTours(string keyword);
        List<Tour> FilterTours(string choise, string tourName, params string[] includes);
        int GetAvailableSeats(int tourId);
        List<Tour> GetMostBookedTours(int topCount, params string[] includes);
        List<Tour> GetMostBookedToursWithPercent(int topCount, params string[] includes);
    }
}
