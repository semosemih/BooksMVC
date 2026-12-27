# Books MVC

ASP.NET Core MVC (.NET 8) project, Books domain: **Book**, **Author**, **Genre**, **BookGenre**.

- 1 to many: Author → Books
- Many to many: Book ↔ Genre (through BookGenre)

Solution structure (same as the course projects):

- **CORE**: Record, CommandResponse, Service, DbService, IService
- **APP**: Domain (entities, Db, DbFactory), Models (requests/responses), Services
- **MVC**: Controllers, Views, Templates, Program.cs (IoC), appsettings.json (connection string)

## Run

```bash
cd MVC
dotnet run
```

`MVC/DB.db` already includes the tables and sample data. `/Db/Seed` resets the database to the initial sample data (optional).

Login users: `admin` / `admin` (Admin role), `user` / `user` (User role).

## Phases

- Phase 1: CRUD operations for all entities 
- Final Phase: Cookie Authentication, Authorization (Admin and User roles) and Session (Temp Books)

## Team

- Mevlüt Yılmaz
- Semih Şengül
- Dilara Öztürk
