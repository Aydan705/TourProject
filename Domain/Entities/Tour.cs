namespace Domain.Entities
{
    public class Tour : BaseEntity
    {
        public string Name { get; set; }
        public string Destination { get; set; }
        public DateTime StartDate { get; set; }
        public decimal Price { get; set; }
        public int Capacity { get; set; }
        public int CreatedByUserId { get; set; }
        public bool IsDeleted { get; set; } = false;
        public User CreatedByUser { get; set; } = null!;
        public ICollection<Booking> Bookings { get; set; } = [];
        public Tour()
        {
                    
        }
        public Tour(string name, string destination, DateTime startDate, decimal price, int capacity)
        {
            Name = name;
            Destination = destination;
            StartDate = startDate;
            Price = price;
            Capacity = capacity;
        }
    }
}
