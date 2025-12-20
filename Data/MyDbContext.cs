using Data.Mappings;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options)
        {
        }

        public DbSet<Animal> Animals { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Aplica o mapeamento do Animal
            modelBuilder.ApplyConfiguration(new AnimalMap());

            // Se tiver outros maps, aplique aqui
            // modelBuilder.ApplyConfiguration(new OutraEntidadeMap());
        }
    }
}
