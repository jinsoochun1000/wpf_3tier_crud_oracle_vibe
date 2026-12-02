using BoardApp.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BoardApp.Api.Data;

public class BoardDbContext : DbContext
{
    public BoardDbContext(DbContextOptions<BoardDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Post> Posts => Set<Post>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("TB_USER");
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.UserId)
                  .HasColumnName("USER_ID")
                  .ValueGeneratedOnAdd();

            entity.Property(e => e.Username).HasColumnName("USERNAME").HasMaxLength(50).IsRequired();
            entity.Property(e => e.Password).HasColumnName("PASSWORD").HasMaxLength(255).IsRequired();
            entity.Property(e => e.Email).HasColumnName("EMAIL").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Role).HasColumnName("ROLE").HasMaxLength(20).IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnName("CREATED_AT").IsRequired();
            entity.Property(e => e.UpdatedAt).HasColumnName("UPDATED_AT").IsRequired();
        });

        modelBuilder.Entity<Post>(entity =>
        {
            entity.ToTable("TB_POST");
            entity.HasKey(e => e.PostId);
            entity.Property(e => e.PostId)
                  .HasColumnName("POST_ID")
                  .ValueGeneratedOnAdd();

            entity.Property(e => e.Title).HasColumnName("TITLE").HasMaxLength(200).IsRequired();
            entity.Property(e => e.Content).HasColumnName("CONTENT").HasColumnType("CLOB").IsRequired();
            entity.Property(e => e.UserId).HasColumnName("USER_ID").IsRequired();
            entity.Property(e => e.ViewCount).HasColumnName("VIEW_COUNT").IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnName("CREATED_AT").IsRequired();
            entity.Property(e => e.UpdatedAt).HasColumnName("UPDATED_AT").IsRequired();

            entity.HasOne(e => e.User)
                  .WithMany(u => u.Posts)
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
