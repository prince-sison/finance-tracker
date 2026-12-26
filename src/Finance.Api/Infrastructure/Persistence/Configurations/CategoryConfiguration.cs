using Finance.Api.Features.Categories.Entity;
using Finance.Api.Infrastructure.Seeds;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Infrastructure.Persistence.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name).HasMaxLength(50);
        builder.Property(c => c.Color).HasMaxLength(7);
        builder.HasIndex(c => new { c.Name, c.Type }).IsUnique();

        builder.HasData(CategorySeed.Data);
    }
}