using Domain.Entities;

namespace Service.Services.IServices
{
    public interface ITourService
    {
        void AddTour(Tour tour);
        void UpdateTour(int? id, Tour tour);
        void SoftDeleteTour(int? id);
        List<Tour> GetAllTours(params string[] includes);
        List<Tour> GetToursByCreatorId(int creatorId, params string[] includes);
        Tour? GetTourById(int? id, params string[] includes);
        bool ExistsTour(Tour tour);
        List<Tour> GetActiveTours(params string[] includes);
        List<Tour> SearchTours(string keyword);
        List<Tour> FilterTours(string? choice, string? tourName, params string[] includes);
        int GetAvailableSeats(int tourId);
        List<Tour> GetMostBookedTours(int topCount, params string[] includes);
        List<Tour> GetMostBookedToursWithPercent(int topCount, params string[] includes);
    }
}
