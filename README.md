# BookCatalog REST API

## Опис проекту
BookCatalog - REST API для управління каталогом книг, авторів, жанрів, видавництв, рейтингів та статусів.

## Архітектура
Проект побудований за принципами Clean Architecture:
- **Domain**: Сутності та бізнес-логіка
- **Application**: Use cases, DTOs, валідатори
- **Infrastructure**: EF Core, репозиторії
- **Api**: REST контролери, Swagger

## Технології
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core 8
- PostgreSQL
- MediatR (CQRS)
- FluentValidation
- Swagger/OpenAPI

## Запуск проекту

### 1. Запуск PostgreSQL в Docker
```bash
docker run --name bookcatalog-postgres -p 5432:5432 -e POSTGRES_USER=postgres -e POSTGRES_PASSWORD=4321 -e POSTGRES_DB=bookcatalog -d postgres
```

### 2. Налаштування БД
Відредагуйте `src/Api/appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=bookcatalog;Username=postgres;Password=4321"
}
```

### 3. Міграції
```bash
dotnet ef migrations add Initial --project src/Infrastructure/Infrastructure.csproj --startup-project src/Api/Api.csproj --output-dir Persistence/Migrations
dotnet ef database update --project src/Infrastructure/Infrastructure.csproj --startup-project src/Api/Api.csproj
```

### 4. Запуск
```bash
dotnet run --project src/Api/Api.csproj
```

### 5. Swagger
Відкрийте: `https://localhost:7001/swagger`

## API Endpoints

### Books
- GET /api/books
- GET /api/books/{id}
- POST /api/books
- PUT /api/books/{id}
- DELETE /api/books/{id}

Аналогічно для: Authors, Genres, Publishers, Ratings, Statuses
