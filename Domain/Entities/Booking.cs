using Domain.Enums;
namespace Domain.Entities
{
    public class Booking : BaseEntity
    {
        public int TourId { get; set; }
        public string CustomerName { get; set; }
        public int SeatCount { get; set; }
        public Status Status { get; set; } = Status.Active; // Active or Cancelled
        public decimal TotalPrice { get; set; }
        public Tour Tour { get; set; } = null!;
        public int UserId { get; set; }
        public User User { get; set; } = null!;

    }
}
