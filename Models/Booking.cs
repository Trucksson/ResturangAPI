namespace ResturangAPI.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public DateTime BookingTime { get; set; }

        public int NumberOfGuests { get; set; }

        // Foreign Keys
        public int CustomerId { get; set; }

        public int TableId { get; set; }

        public Customer? Customer { get; set; }

        public Table? Table { get; set; }
    }
}