using Microsoft.EntityFrameworkCore;
using MidTermPractical.Models;

namespace MidTermPractical.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opt) : base(opt)
        {
            
        }
        public DbSet<StudentDetail> StudentDetails { get; set; }
    }
}
