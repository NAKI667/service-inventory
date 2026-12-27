using TechnicalServiceManagement.Business.Managers;
using TechnicalServiceManagement.Data;
using TechnicalServiceManagement.Data.Entities;

namespace TechnicalServiceManagement.UI;

internal static class Demo
{
    private static readonly (string Code, string Name, string English, int Qty, decimal Price)[] Parts =
    [
        ("FAN-80", "Soğutma fanı", "Cooling fan", 3, 125),
        ("THM-04", "Termal macun", "Thermal paste", 2, 80),
        ("PWR-12", "Güç kablosu", "Power cable", 7, 55),
        ("SSD-01", "SSD modülü", "SSD module", 1, 850),
        ("RAM-16", "Bellek modülü", "Memory module", 5, 650),
        ("SCR-08", "Montaj vidası", "Mounting screw", 9, 2)
    ];

    public static string Translate(SparePart part) =>
        Parts.FirstOrDefault(p => p.Name == part.Name && p.Code == part.StockCode).English ?? part.Name;

    public static string TranslateUsage(string usage)
    {
        foreach (var part in Parts)
            if (usage.StartsWith(part.Name+" x",StringComparison.Ordinal))
                return part.English + usage[part.Name.Length..];
        return usage;
    }

    public static void Seed()
    {
        using var db = TechnicalServiceDbContextFactory.CreateDbContext();
        if (db.Customers.Any() || db.SpareParts.Any()) return;
        var customer = new Customer { FullName = "DEMO" };
        db.Customers.Add(customer);
        foreach (var p in Parts)
            db.SpareParts.Add(new SparePart { Name = p.Name, StockCode = p.Code, UnitPrice = p.Price, StockQuantity = p.Qty });
        db.SaveChanges();
        var jobs = new ServiceRequestManager();
        jobs.CreateServiceRequest(customer.Id, "Demo", "PC", "TEST-001", "Fan değişimi");
        jobs.CreateServiceRequest(customer.Id, "Demo", "Laptop", "TEST-002", "Bellek yükseltme");
    }
}
