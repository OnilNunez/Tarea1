using Microsoft.EntityFrameworkCore;
using Agro.data.Modelos;

namespace Agro.data
{
    public class CentroFermentacionContext : DbContext
    {
        public CentroFermentacionContext(DbContextOptions<CentroFermentacionContext> options)
            : base(options)
        {
        }

        public DbSet<Productor> Productores { get; set; }
        public DbSet<LoteCacao> LotesCacao { get; set; }
        public DbSet<Entrega> Entregas { get; set; }
        public DbSet<Liquidacion> Liquidaciones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Productor>().ToTable("Productores");
            modelBuilder.Entity<LoteCacao>().ToTable("LotesCacao");
            modelBuilder.Entity<Entrega>().ToTable("Entregas");
            modelBuilder.Entity<Liquidacion>().ToTable("Liquidaciones");

            
            modelBuilder.Entity<Productor>()
                .HasMany(p => p.Lotes)
                .WithOne(l => l.Productor)
                .HasForeignKey(l => l.ProductorId)
                .OnDelete(DeleteBehavior.SetNull);

           
            modelBuilder.Entity<LoteCacao>()
                .HasMany(l => l.Entregas)
                .WithOne(e => e.LoteCacao)
                .HasForeignKey(e => e.LoteCacaoId)
                .OnDelete(DeleteBehavior.SetNull);

            
            modelBuilder.Entity<Entrega>()
                .HasMany(e => e.Liquidaciones)
                .WithOne(l => l.Entrega)
                .HasForeignKey(l => l.EntregaId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}


