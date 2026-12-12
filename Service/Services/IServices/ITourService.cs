using Domain.Entities;

namespace Service.Services.IServices
{
    public interface ITourService
    {
        void AddTour(Tour tour);
        void UpdateTour(int? id, Tour tour);
        void DeleteTour(int? id);
        List<Tour> GetAllTours(params string[] includes);
        List<Tour> GetAllToursWith();
        Tour? GetTourById(int? id, params string[] includes);

    }
}
