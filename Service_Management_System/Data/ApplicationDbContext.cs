using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Service_Management_System.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
            public DbSet<Models.Entitys.Client> Clients { get; set; }
            public DbSet<Models.Entitys.Car> Cars { get; set; }
            public DbSet<Models.Entitys.ServiceOrder> ServiceOrders { get; set; }



    }
}
