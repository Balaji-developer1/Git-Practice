
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Today_Crud.Models;

namespace Today_Crud.Data
 
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions <AppDbContext>options):base (options)
        {
            
        }
        public DbSet<Employee> EmplyeeDb { get; set; }
    }
}
