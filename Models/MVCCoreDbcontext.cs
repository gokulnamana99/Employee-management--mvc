using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace mvcdatabase.Models
{
    public class MVCCoreDbcontext : IdentityDbContext

    {
        public MVCCoreDbcontext(DbContextOptions options) : base(options)
        {

        }
        public DbSet<Customer> Customers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Customer>().HasData(
                new Customer { Custid = 105, Name = "X", Balance = 25000, City = "Vijayawada", Status = true },
                new Customer { Custid = 106, Name = "y", Balance = 34000, City = "Vijayawada", Status = true },
                new Customer { Custid = 107, Name = "z", Balance = 45000, City = "Vijayawada", Status = true },
                new Customer { Custid = 108, Name = "p", Balance = 870000, City = "Vijayawada", Status = true }
                );
        }
    }
}
