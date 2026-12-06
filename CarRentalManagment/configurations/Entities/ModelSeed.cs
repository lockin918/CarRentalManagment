using CarRentalManagment.Data.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarRentalManagment.Configurations.Entities
{
    public class ModelSeed : IEntityTypeConfiguration<Model>
    {
        public void Configure(EntityTypeBuilder<Model> builder)
        {
            builder.HasData(
                new Model { Id = 1, Name = "i4", CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1), CreatedBy = "System", UpdatedBy = "System" },
                new Model { Id = 2, Name = "X5", CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1), CreatedBy = "System", UpdatedBy = "System" },
                new Model { Id = 3, Name = "Prius", CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1), CreatedBy = "System", UpdatedBy = "System" },
                new Model { Id = 4, Name = "C-HR", CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1), CreatedBy = "System", UpdatedBy = "System" }
            );
        }
    }
}