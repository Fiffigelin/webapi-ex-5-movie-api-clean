using Microsoft.EntityFrameworkCore;
using Movie.Core.Models;

namespace Movie.Data.Context;

public partial class MovieDbContext : DbContext
{
    public MovieDbContext()
    { }

    public MovieDbContext(DbContextOptions<MovieDbContext> options) : base(options)
    { }

    public DbSet<MovieModel> Movies => Set<MovieModel>();
    public DbSet<MovieDetails> MovieDetails => Set<MovieDetails>();
    public DbSet<Actor> Actors => Set<Actor>();
    public DbSet<Genre> Genre => Set<Genre>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<MovieGenre> MovieGenre => Set<MovieGenre>();
    public DbSet<MovieActor> MovieActors => Set<MovieActor>();

    // auth
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // UserProfile: en e-postadress per användare
        modelBuilder.Entity<UserProfile>(user =>
        {
            user.Property(u => u.Email).HasMaxLength(256);
            user.Property(u => u.Role).HasMaxLength(50);
            user.HasIndex(u => u.Email).IsUnique();
        });

        // Movie - MovieDetails 1:1
        modelBuilder.Entity<MovieModel>()
            .HasOne(m => m.MovieDetails)
            .WithOne(d => d.Movie)
            .HasForeignKey<MovieDetails>(d => d.MovieId);

        // Movie - Review 1:N
        modelBuilder.Entity<MovieModel>()
            .HasMany(m => m.Reviews)
            .WithOne(r => r.Movie)
            .HasForeignKey(r => r.MovieId);

        // Movie - Actor N:M
        modelBuilder.Entity<MovieActor>()
            .HasOne(ma => ma.Movie)
            .WithMany(m => m.MovieActors)
            .HasForeignKey(ma => ma.MovieId);

        modelBuilder.Entity<MovieActor>()
            .HasOne(ma => ma.Actor)
            .WithMany(a => a.MovieActors)
            .HasForeignKey(ma => ma.ActorId);

        // Movie - Genre N:M
        modelBuilder.Entity<MovieGenre>()
            .HasKey(mg => new { mg.MovieId, mg.GenreId });

        modelBuilder.Entity<MovieGenre>()
            .HasOne(mg => mg.Movie)
            .WithMany(m => m.MovieGenres)
            .HasForeignKey(mg => mg.MovieId);

        modelBuilder.Entity<MovieGenre>()
            .HasOne(mg => mg.Genre)
            .WithMany(g => g.MovieGenres)
            .HasForeignKey(mg => mg.GenreId);

        // Review: CreatedAt sätts automatiskt av SQL Server (UTC)
        modelBuilder.Entity<Review>()
            .Property(r => r.CreatedAt)
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .ValueGeneratedOnAdd();

        // Review: Rating måste vara mellan 1 och 5
        modelBuilder.Entity<Review>()
            .ToTable(t => t.HasCheckConstraint(
                "Ok_Review_Range",
                "[Rating] >= 1 AND [Rating] <= 5"
            ));

        // Businessregler: Unika filmtitlar
        modelBuilder.Entity<MovieModel>()
            .HasIndex(m => m.Title)
            .IsUnique();

        // Unika genrenamn
        modelBuilder.Entity<Genre>()
            .HasIndex(g => g.Name)
            .IsUnique();

        // Businessregler: En skådespelare får bara förekomma en gång per film
        modelBuilder.Entity<MovieActor>()
            .HasIndex(ma => new { ma.MovieId, ma.ActorId })
            .IsUnique();
    }
}