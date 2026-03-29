# Zajęcia 5/10 - Podsumowanie Realizacji (Task Summary)

## ✅ Zespół 5.1: Stabilność (DTO Implementation)

### Zmiany w controllrze:

#### GetAll() - Mapowanie na TaskReadDto
- **Lokalizacja**: [backend/Controllers/TasksController.cs](backend/Controllers/TasksController.cs#L22-L35)
- **Zmiana**: GetAll() zwraca IEnumerable<TaskReadDto> zamiast IEnumerable<Task>
- **Mechanizm**: Każda encja ClodTask jest mapowana na TaskReadDto, który zawiera tylko pola dostępne dla API

```csharp
[HttpGet]
public async Task<ActionResult<IEnumerable<TaskReadDto>>> GetAll()
{
    var tasks = await _context.Tasks.ToListAsync();
    var tasksDto = tasks.Select(t => new TaskReadDto
    {
        Id = t.Id,
        Name = t.Name,
        IsCompleted = t.IsCompleted
    });
    return Ok(tasksDto);
}
```

#### GetById() - Zwracanie QueryParameterErrorResponse DTO 
- **Lokalizacja**: [backend/Controllers/TasksController.cs](backend/Controllers/TasksController.cs#L37-L47)
- **Zmiana**: GetById() zwraca TaskReadDto zamiast czystej encji
- **Benefit**: Ukrywa wewnętrzne pola systemowe bazy danych

```csharp
[HttpGet("{id}")]
public async Task<ActionResult<TaskReadDto>> GetById(int id)
{
    var task = await _context.Tasks.FindAsync(id);
    if (task == null) return NotFound();
    return Ok(new TaskReadDto 
    { 
        Id = task.Id, 
        Name = task.Name, 
        IsCompleted = task.IsCompleted 
    });
}
```

#### Create() - Mapowanie DTO -> Entity -> DTO
- **Zmiana**: Metoda przyjmuje TaskCreateDto (bez Id)
- **Zwrot**: Zwraca TaskReadDto z ID nadanym przez bazę

```csharp
[HttpPost]
public async Task<ActionResult<TaskReadDto>> Create(TaskCreateDto taskDto)
{
    var newTask = new CloudTask
    {
        Name = taskDto.Name,
        IsCompleted = false
    };
    _context.Tasks.Add(newTask);
    await _context.SaveChangesAsync();
    var readDto = new TaskReadDto
    {
        Id = newTask.Id,
        Name = newTask.Name,
        IsCompleted = newTask.IsCompleted
    };
    return CreatedAtAction(nameof(GetById), new { id = readDto.Id }, readDto);
}
```

#### Update() - Nowy TaskUpdateDto
- **Zmiana**: Metoda przyjmuje TaskUpdateDto zamiast czystej encji
- **Plik**: [backend/DTOs/TaskUpdateDto.cs](backend/DTOs/TaskUpdateDto.cs) (NOWY)
- **Benefit**: Jasne API kontraktów - klient wie dokładnie jakie pola może aktualizować

### DTOs - Pełna separacja warstw:

1. **TaskCreateDto** - Dane wejściowe od klienta (POST)
   - Zawiera: name
   - NIE zawiera: Id (nadawane przez DB)

2. **TaskReadDto** - Dane wyjściowe do klienta (GET, POST response)
   - Zawiera: id, name, isCompleted
   - Ukrywa: pola systemowe (CreatedAt itp.)

3. **TaskUpdateDto** (NOWY) - Dane do aktualizacji (PUT)
   - Zawiera: name, isCompleted
   - Nie wymaga Id w body (bierze z URL)

### Test API - Weryfikacja DTO mapowania:

**GET /api/tasks** - Zwraca TaskReadDto:
```json
[
  {
    "id": 1,
    "name": "Zrobić kawę",
    "isCompleted": true
  },
  {
    "id": 2,
    "name": "Uruchomić projekt w Dockerze",
    "isCompleted": false
  },
  {
    "id": 3,
    "name": "Zaliczyć chmurę na 5.0",
    "isCompleted": false
  },
  {
    "id": 4,
    "name": "Nowe zadanie testowe",
    "isCompleted": false
  }
]
```

**POST /api/tasks** - Przyjmuje TaskCreateDto, zwraca TaskReadDto:
```json
Request Body:
{
  "name": "Nowe zadanie testowe"
}

Response (201 Created):
{
  "id": 4,
  "name": "Nowe zadanie testowe",
  "isCompleted": false
}
```

---

## ✅ Zespół 5.2: Trwałość (Named Volumes)

### Konfiguracja docker-compose.yml:

**Zmiana**: Dodanie named volume dla SQL Server

```yaml
services:
  db:
    image: mcr.microsoft.com/azure-sql-edge
    container_name: cloud-db
    environment:
      MSSQL_SA_PASSWORD: "StrongPassword123!"
      ACCEPT_EULA: "Y"
    ports:
      - "1433:1433"
    volumes:
      - sql-data:/var/opt/mssql    # Named volume!
    networks:
      - cloud-network

# Globalna definicja named volume
volumes:
  sql-data:
```

### Test trwałości danych:

**Kroki**:
1. Dane testowe załadowane i dodano nowe zadanie ("Nowe zadanie testowe")
2. Wykonano: `docker-compose down` (kontenery zatrzymane, ale volume zachowany)
3. Wykonano: `docker-compose up` (kontenery wznowione)
4. Weryfikacja: Wszystkie dane (łącznie z nowym zadaniem) zostały zachowane

**Wynik**: ✅ Dane persystują prawidłowo - volume nie uległ zmianom

---

## ✅ Zespół 5.3: Migracje (EF Core Migrations)

### Folder Migrations - Historia zmian:

**Utworzone pliki**:
- `Migrations/20260329185524_InitialCreate.cs` - Główna migracja
- `Migrations/20260329185524_InitialCreate.Designer.cs` - Metadata migracji  
- `Migrations/AppDbContextModelSnapshot.cs` - Snapshot modelu

### Automatyczne wykonanie migracji:

**Program.cs** - Migracje wykonywane przy starcie aplikacji:

```csharp
using (var scope = app.Services.CreateScope()) 
{
    var services = scope.ServiceProvider;
    try 
    {
        var context = services.GetRequiredService<AppDbContext>();
        context.Database.Migrate();  // Wykonuje Migrations/ z bazy automatycznie
        
        // Dane testowe (SEED)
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
```

### Schemat bazy - Tworzony przez migracje:

```sql
CREATE TABLE [Tasks] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [IsCompleted] bit NOT NULL DEFAULT CAST(0 AS bit),
    CONSTRAINT [PK_Tasks] PRIMARY KEY ([Id])
);
```

---

## ✅ Zespół 5.4: Użytkownik dodaje zadanie przez React UI

### Frontend - Dashboard.tsx:

**Komponenty**:
1. **Stan (State)**:
   - `items` - Lista zadań z API
   - `error` - Komunikaty błędów
   - `newTaskName` - Wartość inputu

2. **Funkcja pobierania danych** - `fetchTasks()`:
   ```typescript
   const fetchTasks = () => {
     api.get('/tasks')
       .then((res: any) => setItems(res.data))
       .catch((err: any) => setError("Błąd połączenia z API..."));
   };
   ```

3. **Handler formularza** - `handleAddTask()`:
   ```typescript
   const handleAddTask = async (e: React.FormEvent) => {
     e.preventDefault();
     if (!newTaskName.trim()) return;
     
     try {
       await api.post('/tasks', { name: newTaskName });
       setNewTaskName("");
       fetchTasks();  // Odświeża listę
     } catch (err) {
       setError("Nie udało się dodać zadania...");
     }
   };
   ```

4. **Formularz HTML**:
   - Input type="text" - Pole dla nazwy zadania
   - Button type="submit" - Przycisk dodawania
   - Lista zadań - Wyświetlanie z ikonami (✅ dla ukończonych, ⏳ dla w toku)

### Workflow - Bez Swaggera:

1. Użytkownik rozpoczyna stronę → `useEffect` pobiera `/api/tasks`
2. Lista zadań wyświetlana w React
3. Użytkownik wpisuje "Moje nowe zadanie" w input
4. Kliknięcie "Dodaj Zadanie" → `handleAddTask()` wysyła POST
5. API akceptuje TaskCreateDto i zwraca TaskReadDto
6. Frontend odświeża listę → pojawia się nowe zadanie
7. Dane persystują w SQL Server Volume

---

## 📋 Checklist Wymagań:

### ❌ 5.1 - Stabilność (DTO):
- [x] GetAll zwraca TaskReadDto
- [x] GetById zwraca TaskReadDto  
- [x] TasksController.cs przebudowany
- [x] Test zapisu i odczytu (API zwraca DTOs)

### ❌ 5.2 - Trwałość (Named Volumes):
- [x] docker-compose.yml ma `volumes: sql-data:/var/opt/mssql`
- [x] Dane persystują po `docker-compose down` i `up`
- [x] Weryfikacja: "Nowe zadanie testowe" zostało zachowane

### ❌ 5.3 - Migracje:
- [x] Folder `Migrations/` istnieje w backend
- [x] Pliki migracji: `20260329185524_InitialCreate.cs` + Designer + Snapshot
- [x] Program.cs wykonuje `context.Database.Migrate()`

### ❌ 5.4 - Użytkownik bez Swaggera:
- [x] React form pozwala dodawać zadania
- [x] API endpoint POST `/api/tasks` accessible z frontendu
- [x] Nowe zadania pojawią się w liście po dodaniu
- [x] Bez użycia Swaggera

---

## 🎯 Korzyści Architektury Chmurowej:

1. **Separacja warstw** - DTOs oddzielają bazę od API
2. **Przenaszalność** - Connection string zmienia się, kod nie
3. **DevOps** - Migracje automatyzują deployment
4. **Skalowanie** - Volume strategy przygotowuje do Azure SQL
5. **Testowość** - DTOs ułatwiają unit testy

---

**Status**: ✅ GOTOWE DO MIGRACJI NA AZURE
