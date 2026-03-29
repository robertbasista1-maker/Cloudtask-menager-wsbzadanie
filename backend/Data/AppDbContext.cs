using Microsoft.EntityFrameworkCore;
using CloudBackend.Models;

namespace CloudBackend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
    { 
        // Konstruktor przekazuje opcje (np. Connection String) do bazy
    }

    // Twoja encja domenowa zgodna z punktem 4.2
    public DbSet<CloudTask> Tasks { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Konfiguracja modelu za pomocą Fluent API (uzupełnienie walidacji z klasy CloudTask)
        modelBuilder.Entity<CloudTask>(entity =>
        {
            entity.ToTable("Tasks");
            entity.HasKey(e => e.Id);
            
            // Dodatkowe zabezpieczenie długości nazwy na poziomie bazy danych
            entity.Property(e => e.Name)
                  .IsRequired()
                  .HasMaxLength(100);

            // Domyślna wartość dla nowo dodawanych zadań
            entity.Property(e => e.IsCompleted)
                  .HasDefaultValue(false);
        });
    }
}