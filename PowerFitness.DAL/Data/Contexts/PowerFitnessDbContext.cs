using PowerFitness.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace PowerFitness.DAL.Data.Contexts
{
    public class PowerFitnessDbContext : DbContext
    {
        public PowerFitnessDbContext(DbContextOptions<PowerFitnessDbContext> dbContextOptions) : base(dbContextOptions)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public DbSet<PlanEntity> Plans { get; set; }
    }
}
