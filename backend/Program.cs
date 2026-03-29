using Microsoft.EntityFrameworkCore;
using CloudBackend.Data;
using CloudBackend.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Rejestracja usług (Controllers, Swagger)
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. Pobranie Connection String (Zgodnie z wymaganiem 4.2 i instrukcją prowadzącego)
// Najpierw szukamy w zmiennych środowiskowych (Docker), potem w appsettings.json
var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING") 
    ?? builder.Configuration.GetConnectionString("DefaultConnection");

// Walidacja połączenia dla łatwiejszego debugowania
if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("BŁĄD: Connection string nie został znaleziony. Sprawdź plik docker-compose.yml lub appsettings.json!");
}

// --- KLUCZOWE WYMAGANIE: EnableRetryOnFailure ---
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString, sqlOptions => 
    {
        sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,           // Próbuje połączyć się 5 razy
            maxRetryDelay: TimeSpan.FromSeconds(30), // Maksymalny odstęp 30s
            errorNumbersToAdd: null
        );
    }));

// 3. Konfiguracja CORS (umożliwia Reactowi dostęp do API)
builder.Services.AddCors(options => {
    options.AddDefaultPolicy(policy => {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

// --- 4. AUTOMATYCZNE TWORZENIE BAZY I DANYCH TESTOWYCH (SEED) ---
// Dzięki EnableRetryOnFailure ten blok kodu poczeka, aż baza w kontenerze wstanie
using (var scope = app.Services.CreateScope()) 
{
    var services = scope.ServiceProvider;
    try 
    {
        var context = services.GetRequiredService<AppDbContext>();
        
        // Zgodnie z wytycznymi: Używamy migracji EF Core (Migrate) zamiast EnsureCreated
        context.Database.Migrate();

        // DODAJEMY DANE TESTOWE (Seed)
        if (!context.Tasks.Any())
        {
            context.Tasks.AddRange(
                new CloudTask { Name = "Zrobić kawę", IsCompleted = true },
                new CloudTask { Name = "Uruchomić projekt w Dockerze", IsCompleted = false },
                new CloudTask { Name = "Zaliczyć chmurę na 5.0", IsCompleted = false }
            );
            context.SaveChanges();
            Console.WriteLine("--> Sukces: Baza zainicjalizowana i uzupełniona danymi testowymi.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"--> BŁĄD podczas inicjalizacji bazy: {ex.Message}");
    }
}

// 5. Middleware (Swagger i Routing)
app.UseSwagger();
app.UseSwaggerUI(c => {
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Cloud API V1");
    // Pozostawiamy c.RoutePrefix zgodnie z Twoim wyborem
    c.RoutePrefix = string.Empty; 
});

app.UseCors();
app.UseAuthorization(); // Dobra praktyka przed MapControllers
app.MapControllers();

app.Run();