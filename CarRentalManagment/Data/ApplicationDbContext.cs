using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CarRentalManagment.Configurations.Entities;


namespace CarRentalManagment.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<CarRentalManagement.Domain.Customer> Customer { get; set; } = default!;
        public DbSet<CarRentalManagment.Data.Domain.Vehicle> Vehicle { get; set; } = default!;
        public DbSet<CarRentalManagment.Data.Domain.Booking> Booking { get; set; } = default!;
        public DbSet<CarRentalManagment.Data.Domain.Colour> Colour { get; set; } = default!;
        public new DbSet<CarRentalManagment.Data.Domain.Model> Model { get; set; } = default!;
        public DbSet<CarRentalManagment.Data.Domain.Make> Make { get; set; } = default!;
    
    protected override void OnModelCreating(ModelBuilder builder)
     {
            base.OnModelCreating(builder);

            builder.ApplyConfiguration(new ColourSeed());
            builder.ApplyConfiguration(new MakeSeed());
            builder.ApplyConfiguration(new ModelSeed());
     }
    }
  }
    