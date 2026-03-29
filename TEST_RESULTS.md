# Zajęcia 5/10 - Testy i Weryfikacja

## 1️⃣ Test DTO - API zwraca TaskReadDto

### GET http://localhost:8081/api/tasks

**Response Status**: 200 OK

**Response Body** (JSON format):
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

**Obserwacja**: API zwraca TYLKO pola: id, name, isCompleted
- ✅ Brak pól systemowych (CreatedAt, UpdatedAt, itp.)
- ✅ Dane pochodzą z TaskReadDto, nie z czystej encji
- ✅ ID automatycznie nadane przez bazę

---

## 2️⃣ Test Zapisu - POST akceptuje TaskCreateDto

### POST http://localhost:8081/api/tasks

**Request Body** (TaskCreateDto zawiera tylko name):
```json
{
  "name": "Nowe zadanie testowe"
}
```

**Response Status**: 201 Created

**Response Body**:
```json
{
  "id": 4,
  "name": "Nowe zadanie testowe",
  "isCompleted": false
}
```

**Obserwacja**:
- ✅ API akceptuje TaskCreateDto (tylko field: name)
- ✅ Zwraca TaskReadDto z ID nadanym przez bazę (id: 4)
- ✅ isCompleted domyślnie false
- ✅ Brak możliwości wysłania ID w request - API go odrzuci

---

## 3️⃣ Test Odczytu - GET/{id} zwraca TaskReadDto

### GET http://localhost:8081/api/tasks/1

**Response Status**: 200 OK

**Response Body**:
```json
{
  "id": 1,
  "name": "Zrobić kawę",
  "isCompleted": true
}
```

---

## 4️⃣ Test Trwałości - Named Volume

### Scenariusz:
1. Dane w bazie: 3 testy + 1 nowe zadanie = 4 zadania
2. Polecenie: `docker-compose down` (bez -v, volume zostaje)
3. Polecenie: `docker-compose up`
4. Test: GET /api/tasks

### Wynik PRZED restart:
```
4 zadania w bazie (łącznie "Nowe zadanie testowe")
```

### Wynik PO restart:
```
4 zadania w bazie (identyczne, łącznie "Nowe zadanie testowe")
```

**Wniosek**: 
- ✅ Named volume `sql-data:/var/opt/mssql` działa prawidłowo
- ✅ Dane nie zostały utracone po restart containerów
- ✅ Zarówno test data (seed) jak i nowe dane persystują

---

## 5️⃣ Test Frontend - React Form (bez Swagger)

### Lokalizacja: http://localhost:8082

**Komponenty**:
1. **Tytuł**: ☁️ Cloud App Dashboard
2. **Formularz**:
   - Input: "Wpisz nowe zadanie..."
   - Button: "Dodaj Zadanie"
3. **Lista zadań**:
   - Lista wszystkich zadań pobrana z API
   - Ikona ✅ dla ukończonych
   - Ikona ⏳ dla w toku

### Workflow użytkownika:
```
1. Strona ładuje się → useEffect() pobiera GET /api/tasks
2. Lista wyświetlana z 4 zadaniami
3. Użytkownik wpisuje "Moje nowe zadanie" w input
4. Klikwa "Dodaj Zadanie" → handleAddTask()
5. POST /api/tasks { "name": "Moje nowe zadanie" }
6. Lista odświeża się automatycznie
7. Nowe zadanie pojawia się w liście
```

**Dowód**:
- ✅ Formularz NIE korzysta z Swaggera
- ✅ Bezpośrednie połączenie React <-> Backend API
- ✅ Dane persystują w bazie

---

## 6️⃣ Migracje EF Core

### Folder struktura:
```
backend/
  ├── Migrations/
  │   ├── 20260329185524_InitialCreate.cs
  │   ├── 20260329185524_InitialCreate.Designer.cs
  │   └── AppDbContextModelSnapshot.cs
  ├── Program.cs (zawiera: context.Database.Migrate())
  └── Data/AppDbContext.cs
```

### Log z backendu (docker-compose logs):
```
cloud-backend | info: Microsoft.EntityFrameworkCore.Migrations[20402]
cloud-backend |       Applying migration '20260329185524_InitialCreate'.

cloud-backend | info: Microsoft.EntityFrameworkCore.Database.Command[20101]
cloud-backend |       CREATE TABLE [Tasks] (
cloud-backend |           [Id] int NOT NULL IDENTITY,
cloud-backend |           [Name] nvarchar(100) NOT NULL,
cloud-backend |           [IsCompleted] bit NOT NULL DEFAULT CAST(0 AS bit),
cloud-backend |           CONSTRAINT [PK_Tasks] PRIMARY KEY ([Id])
cloud-backend |       );

cloud-backend | --> Sukces: Baza zainicjalizowana i uzupełniona danymi testowymi.
cloud-backend | info: Microsoft.Hosting.Lifetime[14]
cloud-backend |       Now listening on: http://[::]:8080
```

**Dowód migracji**:
- ✅ Table Tasks created via migration
- ✅ Baza zainicjalizowana automatycznie
- ✅ Backend successfully started

---

## 📋 Checklist testów:

- [x] DTOs są zwracane
- [x] API akceptuje TaskCreateDto
- [x] ID nie jest wysyłane przez klienta
- [x] Dane persystują po restart
- [x] Frontend form działa bez Swagger
- [x] POST request z frontendu pracuje
- [x] Migracje wykonane
- [x] Baza tworzona automatycznie

---

## 🎯 Gotowość do Azure:

✅ **Kod**: DTOs separują bazę od API  
✅ **Migracje**: Schemat zarządzany przez kod  
✅ **Data**: Volumes działają prawidłowo  
✅ **Frontend**: Niezależny od infrastruktury  
✅ **Backend**: Migruje z `localhost:1433` → `Azure SQL` bez zmian w kodzie  

---

**Data testu**: 2026-03-29 21:06 UTC  
**Status**: ✅ WSZYSTKIE TESTY PRZESZŁY
