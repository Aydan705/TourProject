using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;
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
            if (_unitOfWork.TourRepository.ExistsTour(tour))
            {
                throw new InvalidOperationException("A tour with the same details already exists.");
            }
            _unitOfWork.TourRepository.Add(tour);
            _unitOfWork.SaveChange();
        }
        public void SoftDeleteTour(int? id)
        {
            if (id is null)
            {
                throw new ArgumentNullException(nameof(id));
            }

            var tour = _unitOfWork.TourRepository.GetById(id.Value, nameof(Tour.Bookings));

            if (tour is null)
            {
                throw new ArgumentException("Tour not found.", nameof(id));
            }

            tour.IsDeleted = true;

            foreach (var booking in tour.Bookings)
            {
                if (booking.Status == Status.Active)
                {
                    booking.Status = Status.Cancelled;
                }
            }

            _unitOfWork.SaveChange();
        }
        public List<Tour> GetAllTours(params string[] includes)
        {

            return _unitOfWork.TourRepository.GetActiveTours(includes);
        }
        public List<Tour> GetActiveTours(params string[] includes)
        {
            return _unitOfWork.TourRepository.GetActiveTours(includes);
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
                throw new KeyNotFoundException("Tour not found.");
            }
            return tour;
        }
        public List<Tour> GetToursByCreatorId(int creatorId, params string[] includes)
        {
            if (creatorId <= 0)
            {
                throw new ArgumentException("Invalid creator ID.", nameof(creatorId));
            }
            return _unitOfWork.TourRepository.GetToursByCreatorId(creatorId, includes);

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
            if (tour.Capacity <= 0)
            {
                throw new InvalidOperationException("Capacity must be a positive number.");
            }

            int bookedSeats = _unitOfWork.BookingRepository.GetBookedSeatsCount(existingTour.Id, 0);

            if (tour.Capacity < bookedSeats)
            {
                throw new InvalidOperationException(
                    $"Capacity cannot be less than {bookedSeats} booked seats.");
            }
            bool dateChanged = existingTour.StartDate.Date != tour.StartDate.Date;
            bool destinationChanged = existingTour.Destination != tour.Destination;

            if (bookedSeats > 0 && (dateChanged || destinationChanged))
            {
                throw new InvalidOperationException("Cannot change the date or destination of a tour with active bookings.");
            }
            existingTour.Name = tour.Name;
            existingTour.Destination = tour.Destination;
            existingTour.StartDate = tour.StartDate;
            existingTour.Price = tour.Price;
            existingTour.Capacity = tour.Capacity;

            _unitOfWork.SaveChange();
        }
        public bool ExistsTour(Tour tour)
        {
            if (tour is null)
            {
                throw new ArgumentNullException(nameof(tour));
            }
            return _unitOfWork.TourRepository.ExistsTour(tour);
        }
        public List<Tour> SearchTours(string keyword)
        {
            if (string.IsNullOrEmpty(keyword))
            {
                throw new ArgumentNullException(nameof(keyword));
            }
            return _unitOfWork.TourRepository.SearchTours(keyword);
        }
        public List<Tour> FilterTours(string? choice, string? tourName, params string[] includes)
        {
            return _unitOfWork.TourRepository.FilterTours(choice, tourName, includes);
        }
        public int GetAvailableSeats(int tourId)
        {
            if (tourId <= 0)
            {
                throw new ArgumentException("Invalid tour ID.", nameof(tourId));
            }
            return _unitOfWork.TourRepository.GetAvailableSeats(tourId);
        }
        public List<Tour> GetMostBookedTours(int topCount, params string[] includes)
        {
            if (topCount <= 0)
            {
                throw new ArgumentException("Top count must be a positive number.", nameof(topCount));
            }
            return _unitOfWork.TourRepository.GetMostBookedTours(topCount, includes);
        }
        public List<Tour> GetMostBookedToursWithPercent(int topCount, params string[] includes)
        {
            if (topCount <= 0)
            {
                throw new ArgumentException("Top count must be a positive number.", nameof(topCount));
            }
            return _unitOfWork.TourRepository.GetMostBookedToursWithPercent(topCount, includes);
        }
    }
}
