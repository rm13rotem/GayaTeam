using GayaTeam.Models;
using Microsoft.EntityFrameworkCore;
namespace GayaTeam.Data
{

    public class GayaDbContext : DbContext
    {
        public GayaDbContext(DbContextOptions<GayaDbContext> options)
            : base(options)
        {
        }

        public DbSet<Operation> Operations { get; set; }
        public DbSet<OperationExecution> OperationExecutions { get; set; }
    }
}


