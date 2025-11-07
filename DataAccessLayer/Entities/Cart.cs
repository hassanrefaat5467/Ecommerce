namespace ECommerce.DAL.Entities
{
    public class Cart
    {
        public int Id { get; set; }

        public string UserId { get; set; }

        public ICollection<Product> Products { get; set; } = new HashSet<Product>();
    }
}
