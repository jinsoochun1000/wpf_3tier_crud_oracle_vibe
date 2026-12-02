using Board.Core;
using Microsoft.EntityFrameworkCore;

namespace Board.Data;

public sealed class BoardDbContext(DbContextOptions<BoardDbContext> options) : DbContext(options)
{
    public DbSet<BoardUser> Users => Set<BoardUser>();
    public DbSet<Post> Posts => Set<Post>();
    protected override void OnModelCreating(ModelBuilder model)
    {
        var u = model.Entity<BoardUser>();
        u.ToTable("TB_USER");
        u.HasKey(x => x.Id);
        u.Property(x => x.Id).HasColumnName("USER_ID").HasPrecision(19, 0).ValueGeneratedOnAdd();
        u.Property(x => x.Username).HasColumnName("USERNAME").HasColumnType("VARCHAR2(50)").IsRequired();
        u.Property(x => x.Password).HasColumnName("PASSWORD").HasColumnType("VARCHAR2(255)").IsRequired();
        u.Property(x => x.Email).HasColumnName("EMAIL").HasColumnType("VARCHAR2(100)").IsRequired();
        u.Property(x => x.Role).HasColumnName("ROLE").HasColumnType("VARCHAR2(20)").IsRequired();
        u.Property(x => x.CreatedAt).HasColumnName("CREATED_AT").HasColumnType("TIMESTAMP(6)");
        u.Property(x => x.UpdatedAt).HasColumnName("UPDATED_AT").HasColumnType("TIMESTAMP(6)");
        var p = model.Entity<Post>();
        p.ToTable("TB_POST");
        p.HasKey(x => x.Id);
        p.Property(x => x.Id).HasColumnName("POST_ID").HasPrecision(19, 0).ValueGeneratedOnAdd();
        p.Property(x => x.Title).HasColumnName("TITLE").HasColumnType("VARCHAR2(200)").IsRequired();
        p.Property(x => x.Content).HasColumnName("CONTENT").HasColumnType("CLOB").IsRequired();
        p.Property(x => x.UserId).HasColumnName("USER_ID").HasPrecision(19, 0);
        p.Property(x => x.ViewCount).HasColumnName("VIEW_COUNT").HasPrecision(10, 0);
        p.Property(x => x.CreatedAt).HasColumnName("CREATED_AT").HasColumnType("TIMESTAMP(6)");
        p.Property(x => x.UpdatedAt).HasColumnName("UPDATED_AT").HasColumnType("TIMESTAMP(6)").IsConcurrencyToken();
        p.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
    }
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Oracle TIMESTAMP(6)는 100ns tick을 보존하지 않으므로 응답도 microsecond로 맞춘다.
        foreach (var entry in ChangeTracker.Entries<Post>().Where(x => x.State is EntityState.Added or EntityState.Modified))
        {
            entry.Entity.UpdatedAt = Trim(entry.Entity.UpdatedAt);
            entry.Entity.CreatedAt = Trim(entry.Entity.CreatedAt);
        }
        return base.SaveChangesAsync(cancellationToken);
    }
    private static DateTime Trim(DateTime time) => new(time.Ticks - time.Ticks % 10, DateTimeKind.Unspecified);
}
