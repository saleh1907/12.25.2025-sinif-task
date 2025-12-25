using Furni101.APP.Models;
using Furni101.APP.Models.Employes;
using Microsoft.EntityFrameworkCore;

namespace Furni101.APP.Contexts
{
    public class FurniDbContext: DbContext
    {
        public DbSet<Product>Products { get; set; }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public FurniDbContext(DbContextOptions<FurniDbContext>options):base(options)
        {
            
        }
    }
}
