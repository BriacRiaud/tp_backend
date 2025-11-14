namespace ApiEnCouches.DataAccess
{
    using ApiEnCouches.DataAccess.Entity;

    using Microsoft.EntityFrameworkCore;

    public class AppDbContext : DbContext
    {
        public DbSet<Article> Articles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Salle> Salles { get; set; }
        public DbSet<Slot> Slots { get; set; }


        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Article>().HasData(new Article() { Id=1, Title = "Test" });
        }
    }
}