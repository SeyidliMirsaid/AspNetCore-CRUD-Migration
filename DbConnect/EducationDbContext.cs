using AspNetCore_CRUD_Migration.Models;
using Microsoft.EntityFrameworkCore;

namespace AspNetCore_CRUD_Migration.DbConnect
{
    public class EducationDbContext : DbContext
    {
        public EducationDbContext(DbContextOptions<EducationDbContext> context) : base(context) { }

        public DbSet<Course> Courses { get; set; }
        public DbSet<Student> Students { get; set; }
    }
}
