using ApiProductManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiProductManagement.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        //Models
        public DbSet<Product> Products { get; set; }
    }
}
