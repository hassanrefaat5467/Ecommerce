using EcommerceManagement.DAL.Entities;
using Microsoft.AspNetCore.Identity;

namespace DataAccessLayer.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public String? FullName { get; set; }
        public ICollection<Order>? Orders { get; set; }
    }
}
