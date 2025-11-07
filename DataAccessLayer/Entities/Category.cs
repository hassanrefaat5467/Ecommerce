using ECommerce.DAL.Entities;

namespace EcommerceManagement.DAL.Entities
{
    public class Category
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;



        // Navigation
        public ICollection<Product> Products { get; set; } = new HashSet<Product>();
    }
}
