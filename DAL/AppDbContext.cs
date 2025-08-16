using Microsoft.EntityFrameworkCore;
using PaymentRequest.Models;

namespace PaymentRequest.DAL
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext>otions):base(otions) 
        {
            
        }
        public DbSet<Payment> Payments { get; set; }
    }
}
