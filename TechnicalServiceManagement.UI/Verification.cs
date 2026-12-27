using System.Drawing.Imaging;
using Microsoft.EntityFrameworkCore;
using TechnicalServiceManagement.Business.Managers;
using TechnicalServiceManagement.Data;

namespace TechnicalServiceManagement.UI;

internal static class Verification
{
    private static TechnicalServiceDbContext Open() => TechnicalServiceDbContextFactory.CreateDbContext();

    private static void Check(bool ok, string label)
    {
        if (!ok) throw new InvalidOperationException(label);
        Console.WriteLine("PASS  " + label);
    }

    private static IEnumerable<Control> Children(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            yield return child;
            if (child is DataGridView) continue;
            foreach (var nested in Children(child)) yield return nested;
        }
    }

    private static void Records(bool english, bool screenshots)
    {
        Check(Language.English == english && Language.Light == english, "Theme and language state");
        foreach (var (create,title,button) in new (Func<Form>,string,string)[]
        {
            (()=>new DashboardForm(),"Technical Service Management Dashboard","Customers"),
            (()=>new CustomerForm(),"Customer Management","Save Customer"),
            (()=>new ServiceRequestForm(),"Service Request Management","Update Status"),
            (()=>new SparePartForm(),"Spare Parts Inventory","Save Stock")
        })
        {
            using var f = create();
            f.StartPosition=FormStartPosition.Manual;
            f.Location=new Point(-8000,-8000);
            f.ShowInTaskbar=false;
            f.Show();
            f.Refresh();
            var controls=Children(f).ToArray();
            var grids=controls.OfType<DataGridView>().ToArray();
            Check(f.Visible && f.Text==Language.L(title) && controls.OfType<Button>().Any(b=>b.Text==Language.L(button))
                && grids.Length>0 && grids.All(grid=>grid.Rows.Count>0 && grid.Columns.Cast<DataGridViewColumn>()
                    .All(col=>col.HeaderText==Language.L(col.DataPropertyName))),
                $"{(english?"EN":"TR")} {f.GetType().Name} labels and tables");
            if(f is ServiceRequestForm)
            {
                var devices=grids[0].Rows.Cast<DataGridViewRow>().Select(row=>row.Cells["DeviceName"].FormattedValue?.ToString()).ToArray();
                Check(devices.Contains(english?"Demo PC":"Masaüstü bilgisayar") &&
                      devices.Contains(english?"Demo Laptop":"Dizüstü bilgisayar") &&
                      Language.Device(3,"Demo PC")=="Demo PC", "Only demo device labels translated");
                var selector=controls.OfType<ComboBox>().Single(c=>c.Items.Contains("Received"));
                var status=grids[0].Rows.Cast<DataGridViewRow>().First(r=>r.Cells["Status"].Value?.ToString()=="InProgress");
                Check(selector.GetItemText("WaitingForPart")== (english?"Waiting for part":"Parça bekliyor") &&
                    status.Cells["Status"].FormattedValue?.ToString()==(english?"In progress":"İşlemde"),
                    "Translated display, original status key");
            }
            if (screenshots && f is ServiceRequestForm && !english)
            {
                using var shot=new Bitmap(f.Width,f.Height);
                f.DrawToBitmap(shot,new Rectangle(Point.Empty,f.Size));
                shot.Save("06-Kayit.png",ImageFormat.Png);
            }
            f.Close();
        }
        Check(Language.Error(new InvalidOperationException("Quantity must be greater than zero."))==
            (english?"Quantity must be greater than zero.":"Adet sıfırdan büyük olmalıdır.") &&
            Language.Detail("Status changed: Received -> Delivered")==
            (english?"Status changed: Received → Delivered":"Durum değişti: Teslim alındı → Teslim edildi"),
            "Localized validation and status history");
    }

    public static void Run(Warehouse form, bool screenshots)
    {
        void Shot(string name)
        {
            if (!screenshots) return;
            using var bitmap = new Bitmap(form.ClientSize.Width, form.ClientSize.Height);
            using var full = new Bitmap(form.Width,form.Height);
            form.DrawToBitmap(full,form.Bounds with { X=0,Y=0 });
            var origin = form.PointToScreen(Point.Empty);
            using (var g = Graphics.FromImage(bitmap))
                g.DrawImageUnscaled(full,form.Left-origin.X,form.Top-origin.Y);
            bitmap.Save(name+".png", ImageFormat.Png);
        }
        // Offscreen windows may not receive WM_PAINT between synchronous test actions.
        using var surface = new Bitmap(form.Width,form.Height);
        void Click(string id)
        {
            form.DrawToBitmap(surface,new Rectangle(Point.Empty,form.Size));
            form.InvokeAction(id);
        }

        Check(form.Visible && Path.GetFileName(TechnicalServiceDbContextFactory.DatabasePath).StartsWith("check-"),
            "Real form, isolated SQLite");
        var original = form.ClientSize;
        var theme = (Button)form.Controls["theme"]!;
        form.ClippedLabels = [];
        foreach (var size in new[] { new Size(1160,740),new Size(820,550),new Size(1366,768),new Size(1450,925) })
        {
            form.ClientSize = size;
            using var sample = new Bitmap(form.Width,form.Height);
            form.DrawToBitmap(sample,new Rectangle(Point.Empty,form.Size));
            foreach (bool en in new[]{false,true})
            {
                foreach (bool light in new[]{false,true})
                {
                    if (Language.Light!=light) theme.PerformClick();
                    string expected = light ? (en?"Switch to dark mode":"Koyu temaya geç") :
                        (en?"Switch to light mode":"Açık temaya geç");
                    if (theme.AccessibleName!=expected) throw new InvalidOperationException(expected);
                    foreach (var view in new[]{"job","plan","history","shelf"})
                    {
                        form.InvokeAction(view);
                        form.DrawToBitmap(sample,new Rectangle(Point.Empty,form.Size));
                        if (form.ClippedLabels.Count>0)
                            throw new InvalidOperationException(size+" "+string.Join(", ",form.ClippedLabels));
                    }
                }
                form.InvokeAction("lang");
            }
            theme.PerformClick();
            if(size.Width==820) Shot("Compact");
            if(size.Width==1450) Shot("Large");
            Check(form.ClientRectangle.Contains(theme.Bounds), $"Native text and theme icon at {size}, TR/EN dark/light");
        }
        form.ClippedLabels=null;
        form.ClientSize=original;
        Shot("01-Depo");
        Click("use");
        Shot("02-Is-Emri");
        Click("shelf");
        Click("bin3");
        Click("use");
        using var stale = Open();
        var last = stale.SpareParts.Single(p=>p.StockCode=="SSD-01");
        int orderId = stale.ServiceRequests.Min(r=>r.Id);
        int before = stale.AuditLogs.Count();
        Check(last.StockQuantity==1, "Last unit initially available");
        Click("consume");
        Click("consume");
        void AssertSingleUse()
        {
            using var db = Open();
            Check(db.SpareParts.Single(p=>p.Id==last.Id).StockQuantity==0 &&
                  db.PartUsages.Single().Quantity==1 && db.PartUsages.Single().ServiceRequestId==orderId &&
                  db.AuditLogs.Count()==before+1 && db.AuditLogs.Count(a=>a.Action=="Service")==1,
                  "One unit, one usage, one history entry");
        }
        AssertSingleUse();
        var manager = new ServiceRequestManager();
        bool rejected = false;
        try { manager.AddPartUsage(orderId,last.Id,1); }
        catch(InvalidOperationException) { rejected=true; }
        Check(rejected,"Second consumption rejected by service");
        AssertSingleUse();

        last.StockQuantity = 0;
        stale.AuditLogs.Add(new() { Action="Stale", EntityName="SparePart" });
        bool conflict=false;
        try { stale.SaveChanges(); }
        catch(DbUpdateConcurrencyException) { conflict=true; }
        Check(conflict,"Stale concurrent write rejected");
        AssertSingleUse();

        Click("shelf");
        Click("bin1");
        Click("plus");
        Click("plus");
        Click("issue");
        using(var db=Open())
            Check(db.SpareParts.Single(p=>p.StockCode=="THM-04").StockQuantity==2 &&
                db.AuditLogs.Count()==before+1,"Excess issue leaves no partial records");
        Click("minus");
        Click("issue");
        using(var db=Open())
            Check(db.SpareParts.Single(p=>p.StockCode=="THM-04").StockQuantity==0,
                "Shelf issue persisted");
        Click("plan");
        Shot("03-Ikmal");
        Click("fill"+last.Id);
        using(var db=Open())
            Check(db.SpareParts.Single(p=>p.Id==last.Id).StockQuantity==6,"Single replenishment");
        Click("fillAll");
        using(var db=Open())
            Check(db.SpareParts.AsEnumerable().All(p=>Inventory.Missing(p)==0),"All targets met");
        Click("history");
        Shot("04-Gecmis");
        form.ClientSize=new Size(820,550);
        Shot("SmallHistory");
        form.ClientSize=original;
        Records(false, screenshots);
        Click("theme");
        Click("lang");
        Click("shelf");
        Shot("05-Shelf");
        Records(true, screenshots);
        var inventory = new SparePartManager();
        Check(inventory.GetSpareParts().Count==6,"Six demo items, no duplicates");
        inventory.AddOrUpdateStock("Test", "TEST-07", 2m, 1);
        var saved = inventory.AddOrUpdateStock("Test", "TEST-07", 2m, 2);
        Check(saved.StockQuantity==3 && inventory.GetSpareParts().Count==7, "New and existing stock code");
        Click("shelf");
        Click("next");
        Click("bin6");
        Click("issue");
        using var end = Open();
        Check(end.SpareParts.Single(p=>p.Id==saved.Id).StockQuantity==2, "Second shelf page");

        decimal initialCost = manager.GetRequestDetails(orderId).TotalCost;
        manager.AddPartUsage(orderId,saved.Id,1);
        inventory.AddOrUpdateStock("Test","TEST-07",5m,1);
        manager.AddPartUsage(orderId,saved.Id,1);
        Check(manager.GetRequestDetails(orderId).TotalCost == initialCost + 7m,
            "Each issue retains its own unit price");

        foreach (string status in new[] { "Completed", "Delivered" })
        {
            manager.UpdateStatus(orderId,status);
            int entries = end.AuditLogs.Count();
            bool blocked = false;
            try { manager.AddOperation(orderId,"Test",3m); }
            catch (InvalidOperationException ex) when (ex.Message=="Closed service request.") { blocked=true; }
            var details = manager.GetRequestDetails(orderId);
            Check(blocked && details.Status==status && details.Operations.Count==0 &&
                end.AuditLogs.Count()==entries, $"No implicit reopening of {status} orders");
        }
    }
}
