namespace ResturangAPI.Models
{
    public class MenuItem
    {
        public int Id { get; set; }

        public string MenuItemName { get; set; }

        public decimal Price { get; set; }

        public string Description { get; set; }

        public bool IsPopular { get; set; }

    }
}
