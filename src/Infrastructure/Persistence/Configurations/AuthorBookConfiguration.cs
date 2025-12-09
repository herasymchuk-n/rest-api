using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class AuthorBookConfiguration : IEntityTypeConfiguration<AuthorBook>
{
    public void Configure(EntityTypeBuilder<AuthorBook> builder)
    {
        builder.ToTable("author_books");
        builder.HasKey(ab => new { ab.AuthorId, ab.BookId });

        builder.Property(ab => ab.AuthorId).HasColumnName("author_id");
        builder.Property(ab => ab.BookId).HasColumnName("book_id");

        builder.HasOne(ab => ab.Author).WithMany(a => a.AuthorBooks).HasForeignKey(ab => ab.AuthorId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(ab => ab.Book).WithMany(b => b.AuthorBooks).HasForeignKey(ab => ab.BookId).OnDelete(DeleteBehavior.Cascade);
    }
}
