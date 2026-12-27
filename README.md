# Teknik Servis ve Stok Yönetimi

[English](README.en.md)

Depo rafından bir yedek parça seçin, iş emrine ekleyin ve stok hareketini geçmişte inceleyin. İkmal ekranı eksik parçaları hedef miktara tamamlar. Ana ekran Türkçe ve siyah temayla açılır. Üst çubuktan İngilizceye veya açık temaya geçebilirsiniz. Kayıt yönetimindeki müşteri, iş emri ve parça formları aynı dil ve temayı kullanır. Kullanıcının yazdığı alanlar özgün dilinde saklanır.


![Örnek depoda yedek parça rafı](screenshot.png)

## Örnek verilerle deneyin

Windows için .NET 9 Desktop Runtime kurulu olmalıdır. İnceleme paketindeki ZIP dosyasının tamamını yazılabilir bir klasöre çıkarın. `demo.mode` dosyasını uygulamanın yanında bırakın ve `TechnicalServiceManagement.UI.exe` dosyasını çalıştırın. Örnek veriler ve değişiklikler `AppData/demo.db` içinde kalır.

## Kaynak koddan çalıştırın

.NET 9 SDK ile proje kökünde aşağıdaki komutları ayrı ayrı çalıştırabilirsiniz.

```powershell
dotnet build -c Release
dotnet run --project TechnicalServiceManagement.UI -- --demo
dotnet run --project TechnicalServiceManagement.UI -- --verify
```

Son komut geçici bir SQLite veritabanında son parçanın iki kez tüketilmesini, eşzamanlı yazma çakışmasını, ikmali ve işlem geçmişini sınar. Fiyat değişirse her kullanımın kendi birim fiyatıyla hesaplandığını ve işlem eklemenin kapalı iş emrini yeniden açmadığını doğrular. Dört kayıt formunu iki dilde açar. Başarı durumunda çıkış kodu 0 olur. Normal kullanımda demo işareti ve parametresi olmadan açılan uygulama `AppData/technical-service-management.db` dosyasını kullanır.

## Örnek akış

B-01 rafındaki tek SSD modülünü açık iş emrine ekleyin. İkinci denemede stok sıfır kalır ve geçmişe yeni işlem eklenmez. İkmal ekranından stoğu 6 adede tamamlayın. Üç veya daha az parça kaldığında düşük stok uyarısı çıkar. Yeni stok kodlarının varsayılan hedefi 10 adettir.

[Proje planı](docs/TechnicalServiceManagement_ProjectPlanning.md) · [Kullanım senaryoları](docs/use-case-diagram.svg) · [Formlar](docs/form-navigation-diagram.svg)

## Lisans

Kod ve belgeler [MIT Lisansı](LICENSE) kapsamındadır. Üçüncü taraf bileşenlerin kendi lisansları geçerlidir.
