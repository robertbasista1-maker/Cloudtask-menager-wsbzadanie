# Zajęcia 5/10 - Przegląd zmian w kodzie

## 📁 Pliki zmienione / utworzone:

### ✅ **Nowy plik**: DTOs/TaskUpdateDto.cs
**Status**: UTWORZONY  
**Zawartość**: DTO dla operacji UPDATE
```
namespace CloudBackend.DTOs;

public class TaskUpdateDto
{
    public string Name { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
}
```

---

### ✅ **Plik zmieniony**: Controllers/TasksController.cs
**Status**: ZAKTUALIZOWANY - Wszystkie metody zwracają DTO  

| Metoda | Zmiana | Przed | Po |
|--------|--------|-------|-----|
| GetAll() | Zwraca TaskReadDto zamiast Task | `List<Task>` | `IEnumerable<TaskReadDto>` |
| GetById(id) | Mapowanie na DTO | `Task` | `TaskReadDto` |
| Create() | Przyjmuje TaskCreateDto | `Task` | `TaskCreateDto` + zwraca `TaskReadDto` |
| Update() | Używa TaskUpdateDto | `Task` | `TaskUpdateDto` |

**Kluczowe zmiany**:
- Linia 22: Zwracane są obiekty TaskReadDto, nie czyste encje
- Linia 37-47: GetById mapuje na DTO
- Linia 49-68: Create przyjmuje DTO i zwraca DTO
- Linia 70-99: Update używa TaskUpdateDto
- Import: `using CloudBackend.DTOs;`

---

### ✅ **Plik istniejący**: DTOs/TaskReadDto.cs
**Status**: BEZ ZMIAN (już poprawny)
```
namespace CloudBackend.DTOs;
public class TaskReadDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
}
```

---

### ✅ **Plik istniejący**: DTOs/TaskCreateDto.cs
**Status**: BEZ ZMIAN (już poprawny)
```
namespace CloudBackend.DTOs;
public class TaskCreateDto
{
    public string Name { get; set; } = string.Empty;
    // Nie potrzebujemy Id, bo nada je baza danych
}
```

---

### ✅ **Foldery/Pliki migracji**: Migrations/
**Status**: NOWO WYGENEROWANE

```
backend/
  Migrations/
    ├── 20260329185524_InitialCreate.cs          [NOWY]
    ├── 20260329185524_InitialCreate.Designer.cs [NOWY]
    └── AppDbContextModelSnapshot.cs              [NOWY]
```

**Zawartość**: Schemat bazy danych (Tasks table)

---

### ✅ **Plik docker-compose.yml**
**Status**: ZAWIERA VOLUMES (już skonfigurowany)
```yaml
volumes:
  - sql-data:/var/opt/mssql

volumes:
  sql-data:
```

---

### ✅ **Frontend**: frontend/src/pages/Dashboard.tsx
**Status**: BEZ ZMIAN - już implementuje UI form
- Zawiera formularz dla dodawania zadań
- Nie używa Swaggera
- Kalibruje z API endpoint `/api/tasks`

---

## 🔄 Workflow zmian:

### Krok 1: TaskUpdateDto (NOWY)
```
1. Utworzono DTOs/TaskUpdateDto.cs
2. Zawiera: Name, IsCompleted
```

### Krok 2: TasksController.Update()
```
1. Zmieniono parametr z CloudTask na TaskUpdateDto
2. Mapowanie: TaskUpdateDto -> CloudTask encja
3. Zapis i zwrot NoContent()
```

### Krok 3: Migracje EF Core
```
1. dotnet ef migrations add InitialCreate
2. Program.cs: context.Database.Migrate()
3. Automatyczne tworzenie schema przy starcie
```

### Krok 4: docker-compose up --build
```
1. Budowanie kontenerów
2. Migracja i seeding bazy
3. Aplikacja gotowa na porcie 8082 (frontend), 8081 (backend)
```

### Krok 5: Testy
```
1. API test: GET /api/tasks (zwraca TaskReadDto)
2. API test: POST /api/tasks (przyjmuje TaskCreateDto)
3. Frontend test: Formularz dodawania zadań
4. Persistence test: docker-compose down + up
```

---

## 📊 Statystyka zmian:

| Kategoria | Liczba | Notatka |
|-----------|--------|---------|
| Pliki utworzone | 4 | TaskUpdateDto.cs + 3 migrations |
| Pliki zmienione | 1 | TasksController.cs |
| DTOs razem | 3 | TaskReadDto, TaskCreateDto, TaskUpdateDto |
| Endpoints | 5 | GET /tasks, GET /tasks/{id}, POST, PUT, DELETE |
| Kontenery | 3 | backend, frontend, database |

---

## 🎓 Koncepty nauczone:

1. **Separacja warstw** - API nie zna DB schema
2. **DTOs** - Kontrakty między frontendem a backendem
3. **Migracje** - Historyczne zmiany schematu
4. **Named Volumes** - Perzystencja danych w Dockerze
5. **Automation** - Backend.Migrate() przy starcie
6. **React Forms** - Bez Swaggera w production

---

## ✅ Wymogi zadania 5:

| # | Wymóg | Status | Dowód |
|---|-------|--------|-------|
| 5.1 | GetAll() zwraca DTO | ✅ | Lines 22-35 TasksController.cs |
| 5.1 | GetById() zwraca DTO | ✅ | Lines 37-47 TasksController.cs |
| 5.1 | TasksController przebudowany | ✅ | Wszystkie metody z mapowaniem |
| 5.2 | Named volume w docker-compose.yml | ✅ | volumes: sql-data |
| 5.2 | Dane persystują | ✅ | Test: 4 tasks po restart |
| 5.3 | Migrations folder | ✅ | Folder backend/Migrations/ |
| 5.3 | InitialCreate migration | ✅ | 20260329185524_InitialCreate.cs |
| 5.4 | React form (bez Swagger) | ✅ | Dashboard.tsx handleAddTask() |
| 5.4 | Użytkownik może dodać zadanie | ✅ | POST request z frontendu |

---

**Dokument wygenerowany**: 2026-03-29 21:15 UTC  
**Aplikacja**: Cloud App - Zajęcia 5/10  
**Status**: ✅ GOTOWE
