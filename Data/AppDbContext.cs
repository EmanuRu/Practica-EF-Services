namespace ProbandoEF.Data
{
    using Microsoft.EntityFrameworkCore;
    using ProbandoEF.Models;
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions options) :base(options)
        { }
        public DbSet<Cliente> Cliente { get; set; }
        public DbSet<Producto> Productos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options) 
        { options.UseSqlServer("Server=.;Database=MiTienda;Trusted_Connection=True;"); }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Producto>()
                .Property(p => p.Precio)
                .HasPrecision(18, 2);

            base.OnModelCreating(modelBuilder);
        }
    }
}
