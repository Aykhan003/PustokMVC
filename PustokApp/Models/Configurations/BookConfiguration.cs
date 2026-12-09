using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PustokApp.Models.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(x => x.MainImageUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.HoverImageUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.Code)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.Code)
            .IsUnique();

        builder.Property(x => x.Price)
            .HasPrecision(18, 2);

        builder.Property(x => x.DiscountPercent)
            .HasDefaultValue(0);

        builder.Property(x => x.InStock)
            .HasDefaultValue(true);

        builder.Property(x => x.IsFeatured)
            .HasDefaultValue(false);

        builder.Property(x => x.IsNew)
            .HasDefaultValue(false);

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Books_Price", "[Price] >= 0");
            t.HasCheckConstraint("CK_Books_DiscountPercent", "[DiscountPercent] >= 0 AND [DiscountPercent] <= 100");
        });

        builder.HasOne(x => x.Author)
            .WithMany(x => x.Books)
            .HasForeignKey(x => x.AuthorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

