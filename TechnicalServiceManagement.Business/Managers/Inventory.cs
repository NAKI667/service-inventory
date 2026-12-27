using TechnicalServiceManagement.Data;
using TechnicalServiceManagement.Data.Entities;

namespace TechnicalServiceManagement.Business.Managers;

public static class Inventory
{
    public const int Low = 3;

    public static int Target(SparePart part) => part.StockCode switch
    {
        "THM-04" => 8, "PWR-12" => 7, "SSD-01" => 6, "RAM-16" => 5, "SCR-08" => 12,
        _ => 10
    };

    public static int Missing(SparePart part) => Math.Max(0, Target(part) - part.StockQuantity);

    public static void Issue(int id, int quantity)
    {
        InputSanitizer.ValidatePositiveInteger(quantity, "Quantity");
        using var db = TechnicalServiceDbContextFactory.CreateDbContext();
        var part = db.SpareParts.Find(id) ?? throw new InvalidOperationException();
        if (quantity > part.StockQuantity) throw new InvalidOperationException("Insufficient stock");
        part.StockQuantity -= quantity;
        Record(db, part, -quantity);
        db.SaveChanges();
    }

    // A single SaveChanges commits both the batch and its audit trail.
    public static int Replenish(IEnumerable<SparePart> selection)
    {
        using var db = TechnicalServiceDbContextFactory.CreateDbContext();
        var total = 0;
        foreach (var expected in selection.DistinctBy(p => p.Id))
        {
            var part = db.SpareParts.Find(expected.Id) ?? throw new InvalidOperationException();
            if (part.StockQuantity != expected.StockQuantity) throw new InvalidOperationException("Stock changed");
            var quantity = Missing(part);
            if (quantity == 0) continue;
            part.StockQuantity += quantity;
            total = checked(total + quantity);
            Record(db, part, quantity);
        }
        db.SaveChanges();
        return total;
    }

    internal static void Record(TechnicalServiceDbContext db, SparePart part, int delta, int? order = null)
    {
        db.AuditLogs.Add(new AuditLog
        {
            EntityName = order.HasValue ? "PartUsage" : "SparePart",
            EntityId = order ?? part.Id,
            Action = order.HasValue ? "Service" : delta > 0 ? "Restock" : "Issue",
            Details = $"{part.StockCode}    {delta:+0;-0}    →    {part.StockQuantity}" +
                      (order.HasValue ? $"    /    SR-{order:000}" : ""),
            Timestamp = DateTime.Now
        });
    }
}
