using Microsoft.EntityFrameworkCore;
using CondoClaims.Model.Entity;

namespace CondoClaims.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSets for each model
        public DbSet<UserModel> Users { get; set; }

        public DbSet<Notification> Notifications { get; set; }

        public DbSet<CondoFNOLModel> CondoFNOLs { get; set; }
      
        public DbSet<PolicyDetailsModel> PolicyDetails { get; set; }
    }
}
