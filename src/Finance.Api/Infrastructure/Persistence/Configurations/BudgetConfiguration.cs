using Finance.Api.Features.Budgets.Entity;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Infrastructure.Persistence.Configurations;

public class BudgetConfiguration : IEntityTypeConfiguration<Budget>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Budget> builder)
    {
        builder.ToTable(t => t.HasCheckConstraint("CK_Budget_Amount_Positive", "\"Amount\" > 0"));

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Amount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(b => b.Month)
            .IsRequired();

        builder.HasOne(b => b.Category)
            .WithMany()
            .HasForeignKey(b => b.CategoryId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasIndex(b => new { b.CategoryId, b.Month })
            .IsUnique();
    }
}