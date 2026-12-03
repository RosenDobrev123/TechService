using System.Text;
using Microsoft.EntityFrameworkCore;
using TechService.Data;
using TechService.Models;

Console.OutputEncoding = Encoding.UTF8;

using var context = new TechServiceDbContext();


context.Database.Migrate();


if (!context.Customers.Any())
{
    SeedData.Seed(context);
    Console.WriteLine("Примерните данни са въведени.");
}
else
{
    Console.WriteLine("Данните вече съществуват – въвеждането е пропуснато.");
}

var ivan = context.Customers.First(c => c.FullName == "Иван Петров");
if (ivan.Email == null)
{
    ivan.Email = "ivan.petrov@example.com";
}

var maria = context.Customers.First(c => c.FullName == "Мария Георгиева");
if (maria.Email == null)
{
    maria.Email = "maria.georgieva@example.com";
}

if (string.IsNullOrWhiteSpace(maria.Phone))
{
    maria.Phone = "0888123456";
}

var nikolay = context.Customers.First(c => c.FullName == "Николай Димитров");
if (string.IsNullOrWhiteSpace(nikolay.Phone))
{
    nikolay.Phone = "0877654321";
}

var cleaning = context.RepairTasks.FirstOrDefault(t => t.Description == "Почистване на охлаждането");
if (cleaning != null)
{
    cleaning.Description = "Почистване на охладителната система от натрупан прах, демонтаж и почистване на вентилатора, проверка на въздушния поток и измерване на температурите при продължително натоварване.";
}

context.SaveChanges();

Console.WriteLine();


Console.WriteLine("=== 1. Клиенти и устройства ===");
var customers = context.Customers
    .AsNoTracking()
    .OrderBy(c => c.Id)
    .Select(c => new
    {
        c.FullName,
        c.Phone,
        Devices = c.Devices
            .OrderBy(d => d.Id)
            .Select(d => new { d.Brand, d.Model, d.SerialNumber })
            .ToList()
    })
    .ToList();

foreach (var c in customers)
{
    Console.WriteLine($"{c.FullName} (тел.: {c.Phone})");
    if (c.Devices.Count == 0)
    {
        Console.WriteLine("    (няма устройства)");
    }
    foreach (var d in c.Devices)
    {
        Console.WriteLine($"    - {d.Brand} {d.Model}, сериен №: {d.SerialNumber ?? "няма"}");
    }
}
Console.WriteLine();

// 2. Незавършени заявки
Console.WriteLine("=== 2. Незавършени заявки ===");
var openOrders = context.RepairOrders
    .AsNoTracking()
    .Where(o => !o.IsCompleted)
    .OrderBy(o => o.CreatedOn)
    .Select(o => new
    {
        CustomerName = o.Device.Customer.FullName,
        o.Device.Brand,
        o.Device.Model,
        o.ReportedProblem,
        o.CreatedOn
    })
    .ToList();

foreach (var o in openOrders)
{
    Console.WriteLine($"{o.CreatedOn:dd.MM.yyyy} | {o.CustomerName} | {o.Brand} {o.Model} | {o.ReportedProblem}");
}
Console.WriteLine($"Общо незавършени: {openOrders.Count}");
Console.WriteLine();


Console.WriteLine("=== 3. Дейности и обща цена по заявки ===");
var ordersWithTasks = context.RepairOrders
    .AsNoTracking()
    .OrderBy(o => o.Id)
    .Select(o => new
    {
        o.Id,
        o.Device.Brand,
        o.Device.Model,
        o.ReportedProblem,
        Tasks = o.RepairTasks
            .OrderBy(t => t.Id)
            .Select(t => new { t.Description, t.Price })
            .ToList(),
        Total = o.RepairTasks.Sum(t => t.Price)
    })
    .ToList();

foreach (var o in ordersWithTasks)
{
    Console.WriteLine($"Заявка #{o.Id} – {o.Brand} {o.Model}: {o.ReportedProblem}");
    foreach (var t in o.Tasks)
    {
        Console.WriteLine($"    - {t.Description}: {t.Price:F2}");
    }
    Console.WriteLine($"    Обща цена: {o.Total:F2}");
}
Console.WriteLine();


Console.WriteLine("=== 4. История на Lenovo ThinkPad T480 (LT480-001) ===");
var history = context.RepairOrders
    .AsNoTracking()
    .Where(o => o.Device.Brand == "Lenovo"
             && o.Device.Model == "ThinkPad T480"
             && o.Device.SerialNumber == "LT480-001")
    .OrderBy(o => o.CreatedOn)
    .Select(o => new
    {
        o.CreatedOn,
        o.ReportedProblem,
        o.IsCompleted,
        Total = o.RepairTasks.Sum(t => t.Price)
    })
    .ToList();

foreach (var h in history)
{
    string status = h.IsCompleted ? "завършена" : "незавършена";
    Console.WriteLine($"{h.CreatedOn:dd.MM.yyyy} | {h.ReportedProblem} | {status} | {h.Total:F2}");
}
Console.WriteLine();


Console.WriteLine("=== 5. Проверка ===");
Console.WriteLine($"Клиенти: {context.Customers.Count()}, устройства: {context.Devices.Count()}, " +
                  $"заявки: {context.RepairOrders.Count()}, дейности: {context.RepairTasks.Count()}");
Console.WriteLine($"Незавършени заявки: {context.RepairOrders.Count(o => !o.IsCompleted)}");
Console.WriteLine($"История на Lenovo ThinkPad T480: {history.Count} заявки " +
                  $"({history.Count(h => h.IsCompleted)} завършена, {history.Count(h => !h.IsCompleted)} незавършена)");
Console.WriteLine($"Клиенти с имейл: {context.Customers.Count(c => c.Email != null)}");
Console.WriteLine($"Устройства без сериен номер: {context.Devices.Count(d => d.SerialNumber == null)}");
Console.WriteLine($"Сбор на цените на всички дейности: {context.RepairTasks.Sum(t => t.Price):F2}");

static class SeedData
{
    public static void Seed(TechServiceDbContext context)
    {
        var customers = new List<Customer>
        {
            new Customer
            {
                FullName = "Иван Петров",
                Phone = "0898898898",
            },
            new Customer
            {
                FullName = "Мария Георгиева",
                Phone = "0888123456",
            },
            new Customer
            {
                FullName = "Николай Димитров",
                Phone = "0877654321",
            },
        };

        var devices = new List<Device>
        {
            new Device
            {
                Brand = "Lenovo",
                Model = "ThinkPad T480",
                SerialNumber = "LT480-001",
                Customer = customers[0],
            },
            new Device
            {
                Brand = "Dell",
                Model = "OptiPlex 7070",
                SerialNumber = "DO7070-002",
                Customer = customers[0],
            },
            new Device
            {
                Brand = "HP",
                Model = "Pavilion 15",
                SerialNumber = "HP15-003",
                Customer = customers[1],
            },
            new Device
            {
                Brand = "Asus",
                Model = "VivoBook 15",
                SerialNumber = "AV15-004",
                Customer = customers[1],
            },
            new Device
            {
                Brand = "Acer",
                Model = "Aspire 5",
                SerialNumber = null,
                Customer = customers[2],
            },
        };

        var repairOrders = new List<RepairOrder>
        {
            new RepairOrder
            {
                Device = devices[0],
                ReportedProblem = "Прегрява и се изключва при натоварване.",
                CreatedOn = new DateTime(2026, 11, 2),
                IsCompleted = true,
            },
            new RepairOrder
            {
                Device = devices[0],
                ReportedProblem = "Вентилаторът издава силен шум.",
                CreatedOn = new DateTime(2026, 11, 20),
                IsCompleted = false,
            },
            new RepairOrder
            {
                Device = devices[1],
                ReportedProblem = "Операционната система не стартира.",
                CreatedOn = new DateTime(2026, 11, 5),
                IsCompleted = true,
            },
            new RepairOrder
            {
                Device = devices[2],
                ReportedProblem = "Появява се син екран при работа.",
                CreatedOn = new DateTime(2026, 11, 23),
                IsCompleted = false,
            },
            new RepairOrder
            {
                Device = devices[3],
                ReportedProblem = "Батерията не се зарежда.",
                CreatedOn = new DateTime(2026, 11, 25),
                IsCompleted = false,
            },
            new RepairOrder
            {
                Device = devices[4],
                ReportedProblem = "Устройството работи много бавно.",
                CreatedOn = new DateTime(2026, 11, 10),
                IsCompleted = true,
            },
        };

        var repairTasks = new List<RepairTask>
        {
            new RepairTask
            {
                RepairOrder = repairOrders[0],
                Description = "Почистване на охлаждането",
                Price = 40.00m,
            },
            new RepairTask
            {
                RepairOrder = repairOrders[0],
                Description = "Смяна на термопаста",
                Price = 25.00m,
            },
            new RepairTask
            {
                RepairOrder = repairOrders[1],
                Description = "Диагностика на вентилатора",
                Price = 30.00m,
            },
            new RepairTask
            {
                RepairOrder = repairOrders[1],
                Description = "Смяна на вентилатор",
                Price = 70.00m,
            },
            new RepairTask
            {
                RepairOrder = repairOrders[2],
                Description = "Преинсталация на операционната система",
                Price = 60.00m,
            },
            new RepairTask
            {
                RepairOrder = repairOrders[2],
                Description = "Инсталиране на драйвери",
                Price = 20.00m,
            },
            new RepairTask
            {
                RepairOrder = repairOrders[3],
                Description = "Диагностика на хардуера",
                Price = 25.00m,
            },
            new RepairTask
            {
                RepairOrder = repairOrders[3],
                Description = "Тест на оперативната памет",
                Price = 15.00m,
            },
            new RepairTask
            {
                RepairOrder = repairOrders[4],
                Description = "Ремонт на буксата за зареждане",
                Price = 80.00m,
            },
            new RepairTask
            {
                RepairOrder = repairOrders[4],
                Description = "Почистване на платката",
                Price = 30.00m,
            },
            new RepairTask
            {
                RepairOrder = repairOrders[5],
                Description = "Смяна на SSD",
                Price = 50.00m,
            },
            new RepairTask
            {
                RepairOrder = repairOrders[5],
                Description = "Клониране на данните",
                Price = 40.00m,
            },
        };

        context.Customers.AddRange(customers);
        context.Devices.AddRange(devices);
        context.RepairOrders.AddRange(repairOrders);
        context.RepairTasks.AddRange(repairTasks);

        context.SaveChanges();
    }
}
