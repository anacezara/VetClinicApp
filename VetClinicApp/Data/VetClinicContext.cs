using Microsoft.EntityFrameworkCore;
using VetClinicApp.Models;

namespace VetClinicApp.Data
{
    public class VetClinicContext : DbContext
    {
        public VetClinicContext(DbContextOptions<VetClinicContext> options) : base(options)
        {
        }
        public DbSet<Proprietar> Proprietar { get; set; } = default!;
        public DbSet<Animal> Animal { get; set; } = default!;
        public DbSet<Medic> Medic { get; set; } = default!;
        public DbSet<Serviciu> Serviciu { get; set; } = default!;
        public DbSet<Programare> Programare { get; set; } = default!;
        public DbSet<PredictionHistory> PredictionHistories { get; set; } = default!;

    }
}