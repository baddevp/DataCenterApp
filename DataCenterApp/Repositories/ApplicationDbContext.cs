using DataCenterApp.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataCenterApp.Repositories
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ConnectionString> ConnectionStrings { get; set; }

        public DbSet<Client> Clients { get; set; }
    }
}
