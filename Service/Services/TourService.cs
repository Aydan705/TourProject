using Domain.Entities;
using Repository.Repositories.IRepositories;
using Service.Services.IServices;

namespace Service.Services
{
    public class TourService : ITourService
    {
        private readonly IUnitOfWork _unitOfWork;
        public TourService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public void AddTour(Tour tour)
        {
            _unitOfWork.TourRepository.Add(tour);
            _unitOfWork.SaveChange();
        }

        public void DeleteTour(int? id)
        {
            if(id is null)
            {
                throw new ArgumentNullException(nameof(id));
            }
            var tour = _unitOfWork.TourRepository.GetById((int)id);
            if (tour is null)
            {
                throw new ArgumentException("Tour not found", nameof(id));
            }
            _unitOfWork.TourRepository.Delete(tour);
            _unitOfWork.SaveChange();
        }

        public List<Tour> GetAllTours(params string[] includes)
        {
            return _unitOfWork.TourRepository.GetAll(includes);
        }

        public List<Tour> GetAllToursWith()
        {
            return _unitOfWork.TourRepository.GetAllWith();
        }

        public Tour? GetTourById(int? id, params string[] includes)
        {
            if (id is null)
            {
                throw new ArgumentNullException(nameof(id));
            }
            var tour = _unitOfWork.TourRepository.GetById((int)id, includes);
            if (tour is null)
            {
                throw new ArgumentException("Tour not found", nameof(id));
            }
            return tour;
        }

        public void UpdateTour(int? id, Tour tour)
        {
            if (id is null)
            {
                throw new ArgumentNullException(nameof(id));
            }
            var existingTour = _unitOfWork.TourRepository.GetById((int)id);
            if (existingTour is null)
            {
                throw new ArgumentException("Tour not found", nameof(id));
            }
            _unitOfWork.TourRepository.Update(tour);
            _unitOfWork.SaveChange();
        }
    }
}
