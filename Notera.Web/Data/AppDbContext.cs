using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Notera.Web.Models;

namespace Notera.Web.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Song> Songs { get; set; }
    public DbSet<Instrument> Instruments { get; set; }
    public DbSet<Note> Notes { get; set; }
    public DbSet<Favorite> Favorites { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Favorite>(entity =>
        {
            // Aynı kullanıcının aynı şarkıyı birden fazla kez favorilemesini engelle
            entity.HasIndex(f => new { f.UserId, f.SongId }).IsUnique();

            entity.HasOne(f => f.User)
                  .WithMany(u => u.Favorites)
                  .HasForeignKey(f => f.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(f => f.Song)
                  .WithMany(s => s.Favorites)
                  .HasForeignKey(f => f.SongId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}