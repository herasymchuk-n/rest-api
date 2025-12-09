using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("books");
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id).ValueGeneratedNever();
        builder.Property(b => b.Name).HasColumnName("name").IsRequired().HasMaxLength(200);
        builder.Property(b => b.PublisherId).HasColumnName("publisher_id").IsRequired();
        builder.Property(b => b.StatusId).HasColumnName("status_id").IsRequired();
        builder.Property(b => b.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(b => b.UpdatedAt).HasColumnName("updated_at");

        builder.HasOne(b => b.Publisher).WithMany(p => p.Books).HasForeignKey(b => b.PublisherId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(b => b.Status).WithMany(s => s.Books).HasForeignKey(b => b.StatusId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(b => b.Ratings).WithOne(r => r.Book).HasForeignKey(r => r.BookId).OnDelete(DeleteBehavior.Cascade);
    }
}
