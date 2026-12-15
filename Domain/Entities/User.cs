namespace Domain.Entities
{
    public class User : BaseEntity
    {
        public string FullName { get; set; }
        public string Email { get; set; }   
        public string Password { get; set; }
        public bool IsDeleted { get; set; } = false;
        public ICollection<Booking> Bookings { get; set; } = [];
        public ICollection<Tour> CreatedTours { get; set; } = [];
        public User()
        {
                    
        }
        public User(string fullName, string email, string password)
        {
            FullName = fullName;
            Email = email;
            Password = password;
        }
    }
}
