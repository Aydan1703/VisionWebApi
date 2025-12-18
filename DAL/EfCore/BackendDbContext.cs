using Microsoft.EntityFrameworkCore;
using VisionAPİ.Entities;

namespace VisionAPİ.DAL.EfCore
{
    public class BackendDbContext:DbContext
    {
        public BackendDbContext(DbContextOptions options) : base(options) { }
        public DbSet<Student> Students { get; set; }
        
    }
}
