using System.Drawing.Drawing2D;
using System.Drawing.Text;
using TechnicalServiceManagement.Business.Managers;
using TechnicalServiceManagement.Data;
using TechnicalServiceManagement.Data.Entities;

namespace TechnicalServiceManagement.UI;

internal sealed partial class Warehouse : Form
{
    private readonly bool demo;
    private readonly SparePartManager inventory = new();
    private readonly ServiceRequestManager service = new();
    private SparePart[] parts = [];
    private ServiceRequest[] jobs = [];
    private AuditLog[] logs = [];
    private int index, job, page, quantity = 1, used;
    private bool light, english;
    private string view = "shelf", notice = "";
    private bool error;
    private const int W = 1160, H = 740;
    private const int Rows = 6;
    private readonly List<(string Id, Rectangle Area, Action Click)> actions = [];
    private int hover = -1, focus = -1;
    private float ScaleFactor => Math.Min(ClientSize.Width / (float)W, ClientSize.Height / (float)H);
    private int OffsetX => (int)((ClientSize.Width - W * ScaleFactor) / 2);
    private int OffsetY => (int)((ClientSize.Height - H * ScaleFactor) / 2);
    private static Color Hex(string s) => ColorTranslator.FromHtml("#" + s);
    private Color Paper => Hex(light ? "FAFAFC" : "080809");
    private Color Ink => Hex(light ? "18161E" : "F6F5FA");
    private Color Gray => Hex(light ? "625F6F" : "AAA8B4");
    private Color Rule => Hex(light ? "D9D7E1" : "302F37");
    private Color Panel => Hex(light ? "ECEBF1" : "1B1A20");
    private Color Violet => Hex(light ? "6D28D9" : "BFA6FF");
    private Color Warn => Hex(light ? "994610" : "F2B684");
    private static readonly Color Royal = Hex("6D28D9");
    private string T(string tr, string en) => english ? en : tr;
    private SparePart Part => parts[index];
    private string NameFor(SparePart p) => english && demo ? Demo.Translate(p) : p.Name;
    private static string Slot(SparePart p) => $"{(char)('A' + (p.Id-1)/3%26)}-{(p.Id-1)%3+1:00}" +
        (p.Id > 78 ? $"/{1+(p.Id-1)/78}" : "");

    public Warehouse(bool demoMode)
    {
        Language.DemoMode = demo = demoMode;
        Text = demo ? "Teknik Servis · DEMO" : "Teknik Servis";
        DoubleBuffered = ResizeRedraw = true;
        AutoScaleMode = AutoScaleMode.None;
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(820, 550);
        ClientSize = new Size(W, H);
        BackColor = Paper;
        themeButton.FlatAppearance.BorderSize = 0;
        themeButton.Paint += PaintTheme;
        themeButton.Click += (_,_) => InvokeAction("theme");
        Controls.Add(themeButton);
        ClientSizeChanged += (_,_) => PositionTheme();
        PositionTheme();
        UpdateThemeControl();
        Reload();
    }

    private void Reload()
    {
        using var db = TechnicalServiceDbContextFactory.CreateDbContext();
        int current = parts.ElementAtOrDefault(index)?.Id ?? -1;
        int order = jobs.ElementAtOrDefault(job)?.Id ?? -1;
        parts = inventory.GetSpareParts().OrderBy(x => x.Id).ToArray();
        jobs = db.ServiceRequests.Where(x => x.Status != ServiceRequestStatus.Completed &&
            x.Status != ServiceRequestStatus.Delivered).OrderBy(x => x.Id).ToArray();
        index = Math.Max(0, Array.FindIndex(parts, p => p.Id == current));
        job = Math.Max(0, Array.FindIndex(jobs, j => j.Id == order));
        logs = db.AuditLogs.OrderByDescending(x => x.Timestamp).ThenByDescending(x => x.Id).Take(120).ToArray();
        ReadUsage();
        Refresh();
    }

    private void ReadUsage()
    {
        if (jobs.Length == 0) return;
        using var db = TechnicalServiceDbContextFactory.CreateDbContext();
        var id = jobs[job].Id;
        used = db.PartUsages.Where(x => x.ServiceRequestId == id).Sum(x => x.Quantity);
    }

    private void Go(string next)
    {
        view = next;
        page = next == "shelf" ? index / Rows : 0;
        quantity = 1;
        Reload();
    }

    private void Issue(bool toOrder)
    {
        if (quantity > Part.StockQuantity)
        {
            error = true;
            notice = T("Yetersiz stok. Mevcut miktar", "Insufficient stock. Available") + $" · {Part.StockQuantity}";
            return;
        }
        if (toOrder) service.AddPartUsage(jobs[job].Id, Part.Id, quantity);
        else Inventory.Issue(Part.Id, quantity);
        notice = $"{Part.StockCode}   −{quantity}   /   " + T("Kalan", "Remaining") + $"  {Part.StockQuantity - quantity}";
        quantity = 1;
        Reload();
    }

    private void Receive(IEnumerable<SparePart> items)
    {
        int count = Inventory.Replenish(items);
        notice = T("Stoğa eklendi", "Received") + $"   +{count}";
        Reload();
    }

    private void OpenRecords()
    {
        using var records = new DashboardForm();
        records.ShowDialog(this);
        Reload();
    }

    internal void InvokeAction(string id)
    {
        var action = actions.Single(a => a.Id == id);
        notice = "";
        error = false;
        focus = hover = -1;
        try { action.Click(); }
        catch (Exception ex) when (ex is InvalidOperationException or Microsoft.EntityFrameworkCore.DbUpdateException
            or Microsoft.Data.Sqlite.SqliteException or OverflowException)
        {
            error = true;
            notice = T("İşlem kaydedilemedi. Güncel miktarı kontrol edin.", "Could not save. Check the current quantity.");
            Reload();
        }
        Refresh();
    }

    private int Hit(Point p) => actions.FindIndex(a => a.Area.Contains(
        (int)((p.X - OffsetX) / ScaleFactor), (int)((p.Y - OffsetY) / ScaleFactor)));

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int i = Hit(e.Location);
        if (i == hover) return;
        hover = i;
        Cursor = i < 0 ? Cursors.Default : Cursors.Hand;
        Invalidate();
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        int i = Hit(e.Location);
        if (i >= 0 && e.Button == MouseButtons.Left) InvokeAction(actions[i].Id);
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if ((keyData & Keys.KeyCode) == Keys.Tab && actions.Count > 0)
        {
            focus = (focus + (keyData.HasFlag(Keys.Shift) ? -1 : 1) + actions.Count) % actions.Count;
            Invalidate();
            return true;
        }
        if (keyData is Keys.Enter or Keys.Space && focus >= 0 && focus < actions.Count)
        {
            InvokeAction(actions[focus].Id);
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private Graphics g = null!;
    private readonly Button themeButton = new()
    {
        Name = "theme", FlatStyle = FlatStyle.Flat, AccessibleRole = AccessibleRole.PushButton,
        Cursor = Cursors.Hand, UseVisualStyleBackColor = false, TabStop = false
    };
    private readonly ToolTip tip = new() { InitialDelay = 300, ShowAlways = true };

    private void UpdateThemeControl()
    {
        var target = light ? T("Koyu temaya geç","Switch to dark mode") :
            T("Açık temaya geç","Switch to light mode");
        themeButton.AccessibleName = target;
        tip.SetToolTip(themeButton,target);
        themeButton.BackColor = Paper;
        themeButton.Invalidate();
    }

    private void PositionTheme()
    {
        int side = (int)Math.Round(42*ScaleFactor);
        themeButton.Bounds = new Rectangle(OffsetX+(int)Math.Round(974*ScaleFactor),
            OffsetY+(int)Math.Round(23*ScaleFactor),side,side);
    }

    private void PaintTheme(object? sender, PaintEventArgs e)
    {
        var canvas = e.Graphics;
        var side = themeButton.Width;
        var hot = themeButton.ClientRectangle.Contains(themeButton.PointToClient(MousePosition));
        var background = hot ? Rule : Panel;
        canvas.Clear(Paper);
        canvas.SmoothingMode = SmoothingMode.AntiAlias;
        using var fill = new SolidBrush(background);
        canvas.FillRoundedRectangle(fill,themeButton.ClientRectangle,new Size(side/4,side/4));
        canvas.TranslateTransform(side/2f,side/2f);
        canvas.ScaleTransform(side/42f,side/42f);
        using var stroke = new Pen(Ink,2) { StartCap=LineCap.Round,EndCap=LineCap.Round };
        if (light)
        {
            using var crescent = new GraphicsPath();
            crescent.AddBezier(-2,-10,-15,-6,-10,13,3,10);
            crescent.AddBezier(3,10,7,9,9,6,10,3);
            crescent.AddBezier(10,3,1,6,-5,-2,-2,-10);
            canvas.DrawPath(stroke,crescent);
        }
        else
        {
            canvas.DrawEllipse(stroke,-5,-5,10,10);
            for (int ray=0;ray<8;ray++)
            {
                canvas.DrawLine(stroke,0,-9,0,-12);
                canvas.RotateTransform(45);
            }
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) tip.Dispose();
        base.Dispose(disposing);
    }

    internal List<string>? ClippedLabels;

    private void LabelAt(string text, int x, int y, int width, float size, Color color,
        bool bold = false, StringAlignment align = StringAlignment.Near, int height = 30)
    {
        // Map the shelf's local translation as well as the window scale, then render at native pixels.
        PointF[] corners = [new(x,y),new(x+width,y+height)];
        using (var matrix = g.Transform) matrix.TransformPoints(corners);
        var a = Point.Round(corners[0]);
        var b = Point.Round(corners[1]);
        var rect = Rectangle.FromLTRB(a.X,a.Y,b.X,b.Y);
        var flags = TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding |
            TextFormatFlags.VerticalCenter | (align switch
            {
                StringAlignment.Center => TextFormatFlags.HorizontalCenter,
                StringAlignment.Far => TextFormatFlags.Right,
                _ => TextFormatFlags.Left
            });
        var state = g.Save();
        g.ResetTransform();
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        int pixels = Math.Max(12,(int)Math.Round(size*ScaleFactor));
        for (;;pixels--)
        {
            using var font = new Font(bold ? "Segoe UI Semibold" : "Segoe UI", pixels,
                FontStyle.Regular, GraphicsUnit.Pixel);
            var extent = TextRenderer.MeasureText(g,text,font,Size.Empty,flags);
            bool tooBig = extent.Width > rect.Width || extent.Height > rect.Height;
            if (tooBig && pixels > Math.Max(12,(int)(size*ScaleFactor*.85))) continue;
            if (tooBig) ClippedLabels?.Add($"{text} {extent} / {rect.Size}");
            TextRenderer.DrawText(g,text,font,rect,color,flags | TextFormatFlags.EndEllipsis);
            break;
        }
        g.Restore(state);
    }

    private void Box(int x, int y, int w, int h, Color c, int radius = 0)
    {
        using var brush = new SolidBrush(c);
        if (radius == 0) g.FillRectangle(brush, x,y,w,h);
        else g.FillRoundedRectangle(brush, new Rectangle(x,y,w,h), new Size(radius,radius));
    }

    private void Line(int x, int y, int x2, int y2, Color c, float width = 1)
    {
        using var pen = new Pen(c, width);
        g.DrawLine(pen, x,y,x2,y2);
    }

    private void ButtonAt(string id, string text, int x, int y, int w, int h, Action click,
        bool primary = false, bool active = false, bool quiet = false)
    {
        bool over = hover == actions.Count;
        actions.Add((id,new Rectangle(x,y,w,h),click));
        if (!quiet || over || active || primary)
            Box(x,y,w,h,primary ? over ? Hex("8045E4") : Royal : over ? Rule : Panel, 10);
        LabelAt(text,x,y,w,16,primary ? Color.White : active ? Violet : quiet ? Gray : Ink,
            true,StringAlignment.Center,h);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (ScaleFactor <= 0) return;
        g = e.Graphics;
        g.Clear(Paper);
        g.TranslateTransform(OffsetX, OffsetY);
        g.ScaleTransform(ScaleFactor, ScaleFactor);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        ClippedLabels?.Clear();
        actions.Clear();
        TopBar();
        if (view == "history") History();
        else if (parts.Length == 0)
        {
            LabelAt(T("Depo boş", "Empty warehouse"),60,210,850,48,Ink,true,height:80);
            ButtonAt("newPart",T("Parça ekle","Add part"),60,320,230,54,AddPart,true);
        }
        else if (view == "shelf") Shelf();
        else if (view == "job") Order();
        else Plan();
        Line(54,668,1106,668,Rule);
        LabelAt(notice.Length > 0 ? notice : T("Düşük stok", "Low stock") +
            $"   {parts.Count(p => p.StockQuantity <= Inventory.Low)}   /   " + T("Eşik ≤ 3", "Threshold ≤ 3"),
            54,687,710,16,error ? Warn : notice.Length > 0 ? Violet : Gray);
        ButtonAt("records",T("Kayıt yönetimi", "Manage records"),905,683,201,40,OpenRecords,quiet:true);
        if (focus >= 0 && focus < actions.Count)
        {
            using var pen = new Pen(Violet,2);
            g.DrawRectangle(pen,Rectangle.Inflate(actions[focus].Area,2,2));
        }
    }

    private void TopBar()
    {
        for (int i = 0; i < 3; i++)
        {
            Line(55,33+i*8,71,41+i*8,Violet,3);
            Line(71,41+i*8,87,33+i*8,Violet,3);
        }
        LabelAt(T("Teknik Servis","Service Desk"),99,28,165,21,Ink,true);
        if (demo) LabelAt("DEMO",251,29,70,13,Violet,true);
        ButtonAt("shelf",T("Depo","Shelf"),337,23,96,42,()=>Go("shelf"),active:view=="shelf",quiet:true);
        ButtonAt("job",T("İş emri","Work order"),440,23,125,42,()=>Go("job"),active:view=="job",quiet:true);
        ButtonAt("plan",T("İkmal","Restock"),572,23,105,42,()=>Go("plan"),active:view=="plan",quiet:true);
        ButtonAt("history",T("Geçmiş","History"),684,23,105,42,()=>Go("history"),active:view=="history",quiet:true);
        actions.Add(("theme",new Rectangle(974,23,42,42),()=>{
            Language.Light=light=!light;
            BackColor=Paper;
            UpdateThemeControl();
        }));
        ButtonAt("lang",T("EN","TR"),1044,23,62,42,()=>{ Language.English=english=!english; UpdateThemeControl(); Text=T("Teknik Servis","Service Desk")+(demo?" · DEMO":""); });
        Line(54,87,1106,87,Rule);
    }

    private void Heading(string tag, string title)
    {
        LabelAt(tag,54,111,950,14,Violet,true);
        LabelAt(title,51,139,735,46,Ink,true,height:66);
    }

    private void Pages(int count, int x, int y)
    {
        int last = Math.Max(0,(count-1)/Rows);
        page = Math.Min(page,last);
        if (last == 0) return;
        void Turn(int step)
        {
            page += step;
            if (view == "shelf") { index = page*Rows; quantity = 1; }
        }
        if (page > 0) ButtonAt("prev","‹",x,y,38,36,()=>Turn(-1));
        LabelAt($"{page+1} / {last+1}",x+39,y+3,82,15,Gray,align:StringAlignment.Center);
        if (page < last) ButtonAt("next","›",x+122,y,38,36,()=>Turn(1));
    }

    private void Shelf()
    {
        Heading(T("DEPO   /   01","WAREHOUSE   /   01"),T("Yedek parça rafı","Parts shelf"));
        ButtonAt("newPart",T("+  Parça ekle","+  Add part"),938,146,168,44,AddPart);
        Pages(parts.Length,561,154);
        var metal = Hex(light ? "B8B7C4" : "54545F");
        for (int i = 0; i < 2; i++)
        {
            int x = 70+i*627;
            Box(x,236,12,374,metal,3);
            Box(x+3,240,2,364,Gray);
            for (int q=0;q<18;q++) Box(x+6,246+20*q,3,9,Paper,1);
        }
        Box(70,230,639,9,metal,2);
        for (int row=0;row<2;row++)
        {
            int y=253+row*177;
            using var shelf = new SolidBrush(Panel);
            g.FillPolygon(shelf,new Point[]{new(79,y+111),new(699,y+111),new(722,y+143),new(56,y+143)});
            Box(55,y+142,668,11,metal,2);
            Line(57,y+142,721,y+142,Gray);
            for(int col=0;col<3;col++)
            {
                int i=page*Rows+row*3+col;
                if (i<parts.Length) Bin(i,98+col*202,y);
            }
        }
        LabelAt(T("Toplam stok","Total inventory") + $"    {parts.Sum(p=>(long)p.StockQuantity)}",55,616,330,16,Gray);
        LabelAt($"{parts.Length}   " + T("çeşit","items"),393,616,330,16,Gray,align:StringAlignment.Far);
        Line(757,233,757,633,Rule);
        LabelAt($"{Slot(Part)}    /    {Part.StockCode}",794,240,312,16,Violet,true);
        LabelAt(NameFor(Part),791,278,315,30,Ink,true,height:45);
        LabelAt($"{Part.StockQuantity}",790,332,182,60,Ink,true,height:82);
        LabelAt(T("Hedef","Target")+$"   {Inventory.Target(Part)}",948,365,158,17,Gray,align:StringAlignment.Far);
        Meter(Part,795,421,311,10);
        if (Part.StockQuantity<=Inventory.Low)
            LabelAt(T("Düşük stok","Low stock"),793,435,312,15,Warn,true);
        Quantity(794,482);
        ButtonAt("issue",T("Raftan çıkar","Issue from shelf"),794,544,312,52,()=>Issue(false),true);
        ButtonAt("use",T("İş emrinde kullan  →","Use on work order  →"),794,607,312,38,()=>Go("job"),quiet:true);
    }

    private void Bin(int i,int x,int y)
    {
        var p=parts[i];
        bool selected=i==index, over=actions.Count==hover;
        actions.Add(($"bin{i}",new Rectangle(x,y,179,137),()=>{index=i;quantity=1;}));
        var border=selected||over ? Violet : Hex(light?"ABABB7":"565662");
        var front=selected ? Royal : over ? Rule : Panel;
        var rear=selected ? Hex("3C197F") : Rule;
        void Shape(Color c,params Point[] points)
        {
            using var brush=new SolidBrush(c);
            using var pen=new Pen(border,1.3f);
            g.FillPolygon(brush,points);
            g.DrawPolygon(pen,points);
        }
        var state=g.Save();
        g.TranslateTransform(x,y);
        Shape(rear,new(0,44),new(15,3),new(164,3),new(179,44),new(179,98),new(0,98));
        for(int j=0;j<Math.Min(8,p.StockQuantity);j++)
        {
            int top=12+(j%3)*4;
            Box(19+j*18,top,15,62,border,3);
            Box(20+j*18,top+2,13,60,Paper,2);
            Line(24+j*18,top+7,30+j*18,top+7,border);
        }
        Shape(front,new(0,44),new(43,44),new(57,61),new(122,61),new(136,44),new(179,44),
            new(179,134),new(0,134));
        LabelAt(Slot(p),12,68,107,23,selected?Color.White:Ink,true);
        LabelAt(p.StockQuantity.ToString(),88,68,79,25,selected?Color.White:Ink,true,StringAlignment.Far);
        LabelAt(p.StockCode,12,99,132,14,selected?Color.White:Gray,true);
        if (p.StockQuantity<=Inventory.Low) Box(152,110,9,9,selected?Hex("FFE0B5"):Warn,4);
        g.Restore(state);
    }

    private void Quantity(int x,int y)
    {
        LabelAt(T("Miktar","Quantity"),x,y+6,138,17,Gray);
        ButtonAt("minus","−",x+145,y,43,42,()=>quantity=Math.Max(1,quantity-1));
        LabelAt(quantity.ToString(),x+190,y+6,77,18,Ink,true,StringAlignment.Center);
        ButtonAt("plus","+",x+269,y,43,42,()=>quantity=Math.Min(99999,quantity+1));
    }

    private void Order()
    {
        Heading(T("SERVİS   /   PARÇA TÜKETİMİ","SERVICE   /   PART USAGE"),T("İş emri","Work order"));
        if(jobs.Length==0)
        {
            LabelAt(T("Açık iş emri yok.","No open work orders."),54,250,610,23,Gray);
            ButtonAt("createOrder",T("Kayıt yönetimini aç","Manage records"),54,308,312,52,OpenRecords,true);
            return;
        }
        var order=jobs[job];
        string issue=order.ProblemDescription;
        if (english && demo) issue=issue switch { "Fan değişimi"=>"Fan replacement",
            "Bellek yükseltme"=>"Memory upgrade", _=>issue };
        LabelAt($"SR-{order.Id:000}    /    {order.IntakeDate:dd.MM.yyyy}",54,237,360,17,Violet,true);
        LabelAt(issue,51,277,541,31,Ink,true,height:50);
        if(jobs.Length>1)
        {
            ButtonAt("orderPrev","‹",449,229,46,41,()=>{job=(job+jobs.Length-1)%jobs.Length;ReadUsage();});
            ButtonAt("orderNext","›",503,229,46,41,()=>{job=(job+1)%jobs.Length;ReadUsage();});
        }
        Line(54,355,549,355,Rule);
        LabelAt(T("Kullanılan parça","Parts used"),54,377,360,18,Gray);
        LabelAt(used.ToString(),398,377,151,20,Ink,true,StringAlignment.Far);
        LabelAt(T("İş emri durumu","Order status"),54,431,248,18,Gray);
        LabelAt(order.Status switch {
            ServiceRequestStatus.Received=>T("Teslim alındı","Received"),
            ServiceRequestStatus.WaitingForPart=>T("Parça bekliyor","Awaiting part"),
            _=>T("İşlemde","In progress")},285,431,264,17,Ink,true,StringAlignment.Far);
        if (Part.StockCode == "FAN-80") Fan();
        Line(608,228,608,608,Rule);
        LabelAt($"{Slot(Part)}    /    {Part.StockCode}",672,237,427,17,Violet,true);
        LabelAt(NameFor(Part),670,277,430,30,Ink,true,height:50);
        ButtonAt("choose",T("Raftan seç","Choose on shelf"),670,345,174,44,()=>Go("shelf"));
        LabelAt(T("Stok","Stock")+$"   {Part.StockQuantity}",851,352,249,19,Ink,true,StringAlignment.Far);
        Quantity(784,444);
        ButtonAt("consume",T("İş emrine ekle","Add to work order"),670,520,430,56,()=>Issue(true),true);
    }

    private void Fan()
    {
        var state=g.Save();
        g.TranslateTransform(136,554);
        g.RotateTransform(-12);
        Box(-71,-71,142,142,Panel,14);
        using var outline=new Pen(Gray,1.4f);
        using var paint=new SolidBrush(Royal);
        using var hub=new SolidBrush(Violet);
        g.DrawEllipse(outline,-63,-63,126,126);
        for (int i=0;i<4;i++)
        {
            g.DrawEllipse(outline,53,53,8,8);
            g.RotateTransform(90);
        }
        using var blade=new GraphicsPath();
        blade.AddBezier(-6,-12,-36,-51,-12,-69,16,-54);
        blade.AddBezier(16,-54,2,-37,7,-31,9,-13);
        blade.CloseFigure();
        for (int i=0;i<9;i++)
        {
            g.FillPath(paint,blade);
            g.RotateTransform(40);
        }
        g.FillEllipse(hub,-15,-15,30,30);
        g.Restore(state);
        Line(203,550,262,518,Violet);
        Line(262,518,337,518,Violet);
        LabelAt("FAN-80",261,485,185,16,Violet,true);
    }

    private void Meter(SparePart p,int x,int y,int w,int h)
    {
        int count=Inventory.Target(p);
        for(int j=0;j<count;j++)
            Box(x+j*w/count,y,w/count-4,h,j>=p.StockQuantity ? Rule :
                Inventory.Missing(p)==0 ? Gray : Violet,2);
    }

    private void Plan()
    {
        int missing=parts.Sum(Inventory.Missing);
        Heading(T("STOK KONTROLÜ","INVENTORY CONTROL"),T("İkmal planı","Restock plan"));
        Pages(parts.Length,592,156);
        if(missing>0)
            ButtonAt("fillAll",T("Tümünü tamamla","Restock all")+$"    +{missing}",822,149,284,49,()=>Receive(parts),true);
        else LabelAt(T("Stok tamam","Fully stocked"),818,155,288,20,Violet,true,StringAlignment.Far);
        LabelAt(T("PARÇA","PART"),54,217,300,14,Gray,true);
        LabelAt(T("DOLULUK","FILL LEVEL"),405,217,290,14,Gray,true);
        LabelAt(T("STOK  /  HEDEF","QTY  /  TARGET"),765,217,175,14,Gray,true);
        foreach(var p in parts.Skip(page*Rows).Take(Rows).Select((part,i)=>(part,i)))
        {
            int y=252+p.i*67;
            var part=p.part;
            int gap=Inventory.Missing(part);
            Line(54,y,1106,y,Rule);
            LabelAt(NameFor(part),54,y+4,331,19,Ink,true);
            LabelAt($"{Slot(part)}   /   {part.StockCode}",54,y+31,331,14,Gray);
            Meter(part,405,y+24,290,19);
            LabelAt($"{part.StockQuantity}   /   {Inventory.Target(part)}",765,y+18,180,19,
                part.StockQuantity<=Inventory.Low?Warn:Ink,true);
            if(gap>0) ButtonAt($"fill{part.Id}",$"+{gap}  "+T("ekle","add"),967,y+13,139,42,()=>Receive([part]),active:true);
            else LabelAt(T("Tam","Full"),967,y+18,139,16,Gray,true,StringAlignment.Center);
        }
    }

    private void History()
    {
        Heading(T("HAREKETLER   /   SON 120","ACTIVITY   /   LAST 120"),T("İşlem geçmişi","Activity history"));
        Pages(logs.Length,946,152);
        if(logs.Length==0) LabelAt(T("Henüz işlem yok.","No activity yet."),54,250,800,20,Gray);
        int y=228;
        foreach(var entry in logs.Skip(page*Rows).Take(Rows))
        {
            Line(54,y,1106,y,Rule);
            LabelAt(entry.Timestamp.ToString("dd.MM  HH:mm:ss"),54,y+19,173,16,Gray);
            LabelAt(entry.Action switch {
                "Service"=>T("İş emri","Work order"),"Issue"=>T("Çıkış","Issue"),
                "Restock"=>T("İkmal","Restock"),"Stock"=>T("Giriş","Stock in"),
                "Create"=>T("Kayıt","Created"),"Update"=>T("Güncelleme","Updated"),_=>Language.L(entry.Action)
            },247,y+19,175,17,Violet,true);
            LabelAt(Language.Detail(entry.Details),426,y+19,680,17,Ink);
            y+=70;
        }
    }

    private void AddPart()
    {
        using var form = new Form { Text=T("Parça girişi","Stock in"),ClientSize=new Size(430,384),
            BackColor=Paper, ForeColor=Ink, StartPosition=FormStartPosition.CenterParent,
            FormBorderStyle=FormBorderStyle.FixedDialog, MaximizeBox=false, MinimizeBox=false,
            Font=new Font("Segoe UI",11) };
        string[] labels=[T("Parça adı","Part name"),T("Stok kodu","Stock code"),T("Birim fiyat","Unit price"),T("Adet","Quantity")];
        TextBox[] boxes=new TextBox[4];
        for(int i=0;i<4;i++)
        {
            form.Controls.Add(new Label { Text=labels[i],Left=20, Top=25+i*59,Width=126 });
            boxes[i]=new TextBox { Left=150,Top=21+i*59,Width=251,BackColor=Panel,ForeColor=Ink,MaxLength=70 };
            form.Controls.Add(boxes[i]);
        }
        var info=new Label { Left=20,Top=251,Width=385,Height=55,ForeColor=Gray,
            Text=T("Mevcut kodda ad ve fiyat güncellenir, miktar eklenir.","Existing codes update name and price and add quantity.") };
        var save=new Button { Text=T("Kaydet","Save"), BackColor=Royal,ForeColor=Color.White,
            Left=20,Top=314,Width=381,Height=46,FlatStyle=FlatStyle.Flat };
        form.Controls.AddRange([info,save]);
        form.AcceptButton=save;
        save.Click+=(_,_)=>{
            if(!decimal.TryParse(boxes[2].Text,System.Globalization.NumberStyles.AllowDecimalPoint,
                System.Globalization.CultureInfo.CurrentCulture,out var price) || price<=0 ||
                !int.TryParse(boxes[3].Text,out var amount) || amount<=0 ||
                string.IsNullOrWhiteSpace(boxes[0].Text) || string.IsNullOrWhiteSpace(boxes[1].Text))
            {
                info.Text=T("Ad, kod, pozitif fiyat ve adet girin.","Enter name, code, positive price and quantity.");
                info.ForeColor=Warn;
                return;
            }
            try
            {
                var saved=inventory.AddOrUpdateStock(boxes[0].Text,boxes[1].Text,price,amount);
                Reload();
                index=Array.FindIndex(parts,p=>p.Id==saved.Id);
                Go("shelf");
                form.Close();
            }
            catch(Exception ex) when(ex is OverflowException or InvalidOperationException or Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                info.Text=T("Kaydedilemedi. Değerleri kontrol edin.","Could not save. Check the values.");
            }
        };
        form.ShowDialog(this);
    }
}
