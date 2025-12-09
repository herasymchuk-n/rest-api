using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class BookGenreConfiguration : IEntityTypeConfiguration<BookGenre>
{
    public void Configure(EntityTypeBuilder<BookGenre> builder)
    {
        builder.ToTable("book_genres");
        builder.HasKey(bg => new { bg.BookId, bg.GenreId });

        builder.Property(bg => bg.BookId).HasColumnName("book_id");
        builder.Property(bg => bg.GenreId).HasColumnName("genre_id");

        builder.HasOne(bg => bg.Book).WithMany(b => b.BookGenres).HasForeignKey(bg => bg.BookId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(bg => bg.Genre).WithMany(g => g.BookGenres).HasForeignKey(bg => bg.GenreId).OnDelete(DeleteBehavior.Cascade);
    }
}
