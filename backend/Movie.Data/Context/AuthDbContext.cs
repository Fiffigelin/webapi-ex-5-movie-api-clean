using Microsoft.EntityFrameworkCore;
using Movie.Core.Models;

namespace Movie.Data.Context;

public class AuthDbContext(DbContextOptions<AuthDbContext> options) : DbContext(options)
{
  public DbSet<UserProfile> UserProfiles => Set<UserProfile>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<UserProfile>(user =>
    {
      user.Property(u => u.Email).HasMaxLength(256);
      user.Property(u => u.Role).HasMaxLength(50);
      user.HasIndex(u => u.Email).IsUnique();
    });
  }
}