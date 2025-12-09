using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using RestaurantRoulette.Models;

namespace RestaurantRoulette.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Place> Places { get; set; } = default!;
        public DbSet<Category> Categories { get; set; }
        public DbSet<PlaceVisit> PlaceVisits { get; set; }
        public DbSet<PlannedVisit> PlannedVisits { get; set; }
        public DbSet<ExcludedPlace> ExcludedPlaces { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            //builder.Entity<Category>().HasData(
            //    new Category { Id = 1, Name = "Ресторан" },
            //    new Category { Id = 2, Name = "Бар" }
            //    );

            base.OnModelCreating(builder);

            builder.Entity<Place>()
                .HasIndex(p => p.ExternalId)
                .IsUnique();

            //builder.Entity<PlaceVisit>() //убрал потому, что похоже на дублирование
            //    .HasIndex(v => v.UserId);

            //builder.Entity<PlaceVisit>() //убрал потому, что похоже на дублирование
            //    .HasOne(v => v.User)
            //    .WithMany(u => u.PlaceVisits)
            //    .HasForeignKey(v => v.UserId);

            builder.Entity<PlannedVisit>()
                .HasKey(pv => new { pv.UserId, pv.PlaceId });

            builder.Entity<PlannedVisit>()
                .HasOne(v => v.User)
                .WithMany(u => u.PlannedVisits)
                .HasForeignKey(v => v.UserId);

            builder.Entity<ExcludedPlace>()
                .HasKey(pv => new { pv.UserId, pv.PlaceId });

            builder.Entity<ExcludedPlace>()
                .HasOne(v => v.User)
                .WithMany(u => u.ExcludedPlaces)
                .HasForeignKey(v => v.UserId);
        }
    }
}
