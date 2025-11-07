using ECommerce.DAL.Entities;
using EcommerceManagement.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public String ? FullName { get; set; }
        public ICollection<Order>? Orders { get; set; }
    }
}
