using Microsoft.EntityFrameworkCore;
using Movie.Core.Models.Auth;

namespace Movie.Data.Context;

public class AuthDbContext(DbContextOptions<AuthDbContext> options) : DbContext(options)
{
  public DbSet<Authenticated> Authenticated => Set<Authenticated>();
  public DbSet<Role> Roles => Set<Role>();
  public DbSet<Profile> Profiles => Set<Profile>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Profile>()
    .HasKey(p => p.AuthenticatedId);

    modelBuilder.Entity<Authenticated>()
        .HasOne(a => a.Profile)
        .WithOne(p => p.Authenticated)
        .HasForeignKey<Profile>(p => p.AuthenticatedId);

    modelBuilder.Entity<Role>().HasData(
    new Role { Id = 1, Value = "admin" },
    new Role { Id = 2, Value = "super-user" });
  }
}