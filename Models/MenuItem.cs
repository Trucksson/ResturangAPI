namespace ResturangAPI.Models
{
    public class MenuItem
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public decimal Price { get; set; }

        public string Description { get; set; } = null!;

        public bool IsPopular { get; set; }

        public string? BildUrl { get; set; } 

    }
}
