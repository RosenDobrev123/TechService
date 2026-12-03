# TechService – Сервиз за компютърна техника

Конзолно C# приложение (.NET 10) с EF Core Code First и SQL Server (база `TechServiceDB`).

## Структура
- `Models/` – `Customer`, `Device`, `RepairOrder`, `RepairTask`
- `Data/TechServiceDbContext.cs` – контекст с `DbSet`-ове `Customers`, `Devices`, `RepairOrders`, `RepairTasks`
- `Migrations/` – миграция `InitialCreate`
- `Program.cs` – прилагане на миграцията, еднократно въвеждане на примерните данни и справки

Връзки: Customers → Devices → RepairOrders → RepairTasks (всички едно към много).

## Стартиране
1. Проверете връзката в `Data/TechServiceDbContext.cs` (по подразбиране `Server=.\SQLEXPRESS`).
2. Отворете `TechService.slnx` във Visual Studio и натиснете F5
   (или `Update-Database` в Package Manager Console, след това стартирайте).

Миграцията се прилага с `Database.Migrate()`; `EnsureCreated()` не се използва.
Примерните данни се въвеждат само ако таблицата `Customers` е празна.

## Справки
1. Всички клиенти и устройствата им
2. Незавършените заявки (клиент, марка, модел, проблем, дата)
3. Дейностите по всяка заявка и общата цена (изчислява се при справката)
4. История на ремонтите на Lenovo ThinkPad T480 (LT480-001)

## Очакван резултат
| Проверка | Резултат |
|---|---|
| Брой записи | 3 клиента, 5 устройства, 6 заявки, 12 дейности |
| Незавършени заявки | 3 |
| История на Lenovo ThinkPad T480 | 2 заявки (1 завършена, 1 незавършена) |
| Липсващи стойности | 2 клиента без телефон, 1 устройство без сериен номер |
| Сбор на цените | 485,00 |
