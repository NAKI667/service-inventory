using TechnicalServiceManagement.Data.Entities;

namespace TechnicalServiceManagement.UI;

internal static class Language
{
    public static bool English { get; set; }
    public static bool Light { get; set; }
    public static bool DemoMode { get; set; }

    private static readonly Dictionary<string,string> Turkish = new()
    {
        ["Create Customer"] = "Yeni müşteri",
        ["Customer Management"] = "Müşteri yönetimi",
        ["Customer Save Error"] = "Müşteri kaydedilemedi",
        ["Email"] = "E-posta",
        ["Full Name"] = "Ad soyad",
        ["Phone"] = "Telefon",
        ["Refresh List"] = "Listeyi yenile",
        ["Registered Customers"] = "Kayıtlı müşteriler",
        ["Save Customer"] = "Müşteriyi kaydet",
        ["Active Jobs"] = "Açık işler",
        ["All registered technical service records"] = "Tüm servis kayıtları",
        ["Audit Log Load Error"] = "Geçmiş yüklenemedi",
        ["Completed or delivered requests"] = "Tamamlanan ve teslim edilenler",
        ["Customers"] = "Müşteriler",
        ["Dashboard Summary Error"] = "Özet alınamadı",
        ["Finished Jobs"] = "Biten işler",
        ["Latest Service Requests"] = "Son iş emirleri",
        ["Low Stock Parts"] = "Düşük stok",
        ["Manage customers, service requests, spare parts, and delivery workflow from one desktop application."] = "Müşteri, iş emri, yedek parça ve teslim kayıtlarını yönetin.",
        ["Parts with stock quantity less than or equal to 3"] = "En fazla 3 adet kalan parçalar",
        ["Received, in progress, or waiting for part"] = "Teslim alınan ve süren işler",
        ["Recent Activity Log"] = "Son işlemler",
        ["Refresh Dashboard"] = "Yenile",
        ["Service Requests"] = "İş emirleri",
        ["Service Requests Load Error"] = "İş emirleri yüklenemedi",
        ["Spare Parts"] = "Yedek parçalar",
        ["Technical Service Management Dashboard"] = "Kayıt yönetimi",
        ["Technical Service Management with Spare Parts Tracking"] = "Servis ve stok kayıtları",
        ["Total Requests"] = "Tüm iş emirleri",
        ["Add a customer before creating a service request."] = "Önce bir müşteri ekleyin.",
        ["Add Operation"] = "İşlem ekle",
        ["Add Service Operation"] = "Servis işlemi ekle",
        ["Add spare parts to inventory before using them."] = "Önce stoğa parça ekleyin.",
        ["Assign Part"] = "Parça ekle",
        ["Assign Spare Part"] = "Yedek parça ekle",
        ["Cost"] = "Maliyet",
        ["Create Request"] = "Kaydet",
        ["Create Service Request"] = "Yeni iş emri",
        ["Current Total Cost: -"] = "Toplam tutar: -",
        ["Customer"] = "Müşteri",
        ["Description"] = "Açıklama",
        ["Detail Load Error"] = "Ayrıntılar yüklenemedi",
        ["Device Brand"] = "Cihaz markası",
        ["Device Model"] = "Cihaz modeli",
        ["No service request selected."] = "İş emri seçilmedi.",
        ["Operation Error"] = "İşlem hatası",
        ["Operation Log"] = "İşlem kaydı",
        ["Operations and Part Usage"] = "İşlemler ve parça kullanımı",
        ["Part Usage Error"] = "Parça eklenemedi",
        ["Problem Description"] = "Arıza açıklaması",
        ["Problem: -"] = "Arıza: -",
        ["Quantity"] = "Adet",
        ["Reload Data"] = "Yenile",
        ["Request Create Error"] = "İş emri oluşturulamadı",
        ["Select a request first."] = "Önce bir iş emri seçin.",
        ["Select a status."] = "Durum seçin.",
        ["Selected Request Details"] = "İş emri ayrıntıları",
        ["Serial Number"] = "Seri numarası",
        ["Service Request List"] = "İş emirleri",
        ["Service Request Management"] = "İş emri yönetimi",
        ["Spare Part"] = "Yedek parça",
        ["Status Update Error"] = "Durum güncellenemedi",
        ["Update Status"] = "Durumu güncelle",
        ["Used Parts"] = "Kullanılan parçalar",
        ["Add or Refill Spare Part"] = "Parça ve stok girişi",
        ["Available"] = "Mevcut",
        ["Current Inventory"] = "Güncel stok",
        ["Inventory"] = "Depo",
        ["Inventory Error"] = "Stok hatası",
        ["Low Stock"] = "Düşük stok",
        ["Part Name"] = "Parça adı",
        ["Save Stock"] = "Stoğa ekle",
        ["Spare part saved successfully."] = "Parça kaydedildi.",
        ["Spare Parts Inventory"] = "Yedek parça stoğu",
        ["Stock Code"] = "Stok kodu",
        ["Unit Price"] = "Birim fiyat",
        ["Id"] = "No",
        ["FullName"] = "Ad soyad",
        ["RegisteredAt"] = "Kayıt tarihi",
        ["Name"] = "Parça adı",
        ["StockCode"] = "Stok kodu",
        ["UnitPrice"] = "Birim fiyat",
        ["StockQuantity"] = "Adet",
        ["StockState"] = "Stok durumu",
        ["CustomerName"] = "Müşteri",
        ["DeviceName"] = "Cihaz",
        ["Status"] = "Durum",
        ["IntakeDate"] = "Kabul tarihi",
        ["TotalCost"] = "Tutar",
        ["Timestamp"] = "Zaman",
        ["Action"] = "İşlem",
        ["Entity"] = "Kayıt türü",
        ["Details"] = "Ayrıntılar",
        ["Received"] = "Teslim alındı",
        ["InProgress"] = "İşlemde",
        ["WaitingForPart"] = "Parça bekliyor",
        ["Completed"] = "Tamamlandı",
        ["Delivered"] = "Teslim edildi",
        ["ServiceRequest"] = "İş emri",
        ["ServiceOperation"] = "Servis işlemi",
        ["SparePart"] = "Yedek parça",
        ["PartUsage"] = "Parça kullanımı",
        ["Create"] = "Oluşturma",
        ["Update"] = "Güncelleme",
        ["Stock"] = "Stok",
        ["Issue"] = "Çıkış",
        ["Restock"] = "İkmal",
        ["Service"] = "Servis",
        ["Request"] = "İş emri",
        ["Problem"] = "Arıza",
        ["Current Total Cost"] = "Toplam tutar",
        ["Phone number"] = "Telefon numarası",
        ["Customer name"] = "Müşteri adı",
        ["Customer selection"] = "Müşteri seçimi",
        ["Device brand"] = "Cihaz markası",
        ["Device model"] = "Cihaz modeli",
        ["Serial number"] = "Seri numarası",
        ["Problem description"] = "Arıza açıklaması",
        ["Service request selection"] = "İş emri seçimi",
        ["Operation description"] = "İşlem açıklaması",
        ["Operation cost"] = "İşlem tutarı",
        ["Spare part selection"] = "Parça seçimi",
        ["Part name"] = "Parça adı",
        ["Stock code"] = "Stok kodu",
        ["Unit price"] = "Birim fiyat",
        ["Email format is invalid. Example: user@example.com"] = "Geçerli bir e-posta adresi girin.",
        ["Phone number can only contain digits."] = "Telefon numarası yalnızca rakamlardan oluşmalıdır.",
        ["Phone number must be between 7 and 15 digits."] = "Telefon numarası 7 ile 15 rakam arasında olmalıdır.",
        ["This customer already exists."] = "Bu müşteri zaten kayıtlı.",
        ["Selected customer could not be found."] = "Seçilen müşteri bulunamadı.",
        ["This serial number is already registered for another customer."] = "Bu seri numarası başka bir müşteriye kayıtlı.",
        ["Selected status is invalid."] = "Seçilen durum geçersiz.",
        ["Service request not found."] = "İş emri bulunamadı.",
        ["Spare part not found."] = "Yedek parça bulunamadı.",
        ["Closed service request."] = "İş emri kapalı.",
        ["Not enough stock for the selected spare part."] = "Seçilen parçanın stoğu yetersiz.",
        ["An unexpected error occurred. Please try again."] = "İşlem tamamlanamadı. Lütfen yeniden deneyin.",
    };

    private static readonly Dictionary<string,string> Labels = new()
    {
        ["InProgress"]="In progress", ["WaitingForPart"]="Waiting for part",
        ["ServiceOperation"]="Service operation", ["PartUsage"]="Part usage",
        ["ServiceRequest"]="Work order", ["SparePart"]="Spare part",
        ["FullName"]="Full name", ["RegisteredAt"]="Registered at", ["StockCode"]="Stock code",
        ["UnitPrice"]="Unit price", ["StockQuantity"]="Quantity", ["StockState"]="Stock state",
        ["CustomerName"]="Customer", ["DeviceName"]="Device", ["IntakeDate"]="Intake date",
        ["TotalCost"]="Total cost"
    };

    public static string L(string key) => (English ? Labels : Turkish).GetValueOrDefault(key,key);
    public static string PartName(SparePart part) => English && DemoMode ? Demo.Translate(part) : part.Name;
    public static string Device(int requestId, string value) =>
        (DemoMode, English, requestId, value) switch
        {
            (true, false, 1, "Demo PC") => "Masaüstü bilgisayar",
            (true, false, 2, "Demo Laptop") => "Dizüstü bilgisayar",
            _ => value
        };

    public static string Problem(string value) => English && DemoMode ? value switch
    {
        "Fan değişimi"=>"Fan replacement", "Bellek yükseltme"=>"Memory upgrade", _=>value
    } : value;

    public static string Usage(string value)
    {
        if (English && DemoMode) value = Demo.TranslateUsage(value);
        if (English) return value;
        if (value.StartsWith("Unknown x")) value = "Bilinmiyor" + value[7..];
        return value.EndsWith(" each)") ? value[..^6] + " / adet)" : value;
    }

    public static string Detail(string value)
    {
        if (value.StartsWith("Status changed: "))
            return (English ? "Status changed: " : "Durum değişti: ") +
                string.Join(" → ",value[16..].Split(" -> ").Select(L));
        if (English) return value;
        if (DemoMode && value == "New request for DEMO: Demo PC (TEST-001)") return "Yeni iş emri: Masaüstü bilgisayar (TEST-001)";
        if (DemoMode && value == "New request for DEMO: Demo Laptop (TEST-002)") return "Yeni iş emri: Dizüstü bilgisayar (TEST-002)";
        foreach (var (prefix, translated) in new[] {
            ("Registered customer: ", "Müşteri kaydı: "), ("New request for ", "Yeni iş emri: "),
            ("Operation added: ", "İşlem eklendi: "), ("Stock updated: ", "Stok güncellendi: "),
            ("Part assigned: ", "Parça eklendi: ") })
        {
            if (!value.StartsWith(prefix,StringComparison.Ordinal)) continue;
            return translated + value[prefix.Length..].Replace(" (cost: "," (tutar: ")
                .Replace(" (stock remaining: "," (kalan stok: ").Replace(" qty +"," adet +")
                .Replace(", price ",", fiyat ");
        }
        return value;
    }

    public static string Error(Exception ex)
    {
        const string fallback="An unexpected error occurred. Please try again.";
        if (ex is not InvalidOperationException) return L(fallback);
        if (Turkish.ContainsKey(ex.Message)) return L(ex.Message);
        foreach(var (suffix,translation) in new[] {
            (" is required.", " alanı zorunludur."),
            (" exceeds maximum allowed length (500 characters)."," en fazla 500 karakter olabilir."),
            (" must be greater than zero."," sıfırdan büyük olmalıdır."),
            (" cannot be negative."," negatif olamaz.") })
        {
            if(!ex.Message.EndsWith(suffix,StringComparison.Ordinal)) continue;
            string key = ex.Message[..^suffix.Length];
            if(Turkish.ContainsKey(key)) return English ? ex.Message : L(key)+translation;
        }
        return L(fallback);
    }

    public static void Alert(Exception ex, string title) =>
        MessageBox.Show(Error(ex), title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
