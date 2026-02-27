using Microsoft.EntityFrameworkCore;

namespace SSFILM.Models;


public class UsersDbContext : DbContext // Högskolan väst, (2025).
{
    public DbSet<Users> Users { get; set; }  
    public DbSet<Movie> Movies { get; set; }  
    public DbSet<UserMovieList> UserMovieLists { get; set; }  

    public UsersDbContext()
    {
        // Visa var databasen skapas (för debugging)
        var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "SSFilmDatabase.db");
        Console.WriteLine($" Databas: {dbPath}");
        
        Database.EnsureCreated();  // ÅTERSKAPA med nya tabeller
        
        Console.WriteLine("Databas med Users, Movies och UserMovieLists skapad!");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // Använd nytt databasnamn
            optionsBuilder.UseSqlite("DataSource=SSFilmDatabase.db");
            
            // Logga SQL-queries (bra för debugging i Rider)
            optionsBuilder.LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Konfigurera Users-tabellen
       modelBuilder.Entity<Users>(entity =>
        {
            entity.HasKey(e => e.UserId); // Microsoft, (u.å.).
            
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Password).IsRequired().HasMaxLength(100);
            entity.Property(e => e.CreatedDate).IsRequired();
            
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.Username).IsUnique();
        });
        
        // Movies tabellen
        modelBuilder.Entity<Movie>(entity =>
        {
            entity.HasKey(e => e.MovieId);
            
            entity.Property(e => e.TmdbId).IsRequired();
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.PosterPath).HasMaxLength(500);
            entity.Property(e => e.Overview).HasMaxLength(2000);
            entity.Property(e => e.Genre).HasMaxLength(50);
            entity.Property(e => e.Rating);
            
            // Unik TmdbId (samma film kan inte läggas till två gånger)
            entity.HasIndex(e => e.TmdbId).IsUnique();
        });
        
        // Kopplingstabellen 
        modelBuilder.Entity<UserMovieList>(entity =>
        {
            entity.HasKey(e => e.UserMovieListId);
            
            entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
            entity.Property(e => e.ListType).IsRequired().HasMaxLength(20);
            entity.Property(e => e.AddedDate).IsRequired();
            entity.Property(e => e.PersonalNote).HasMaxLength(500);
            
            // Foreign Key relation till Movie
            entity.HasOne(e => e.Movie)
                .WithMany()
                .HasForeignKey(e => e.MovieId)
                .OnDelete(DeleteBehavior.Cascade); // Om film raderas, radera även från listor
            
            // Samma film kan inte vara i samma lista två gånger för samma användare
            entity.HasIndex(e => new { e.Username, e.MovieId, e.ListType }).IsUnique();
        });
        
        Console.WriteLine("✅ Alla tabeller konfigurerade!");
    }
}