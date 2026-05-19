# Inventory Management System / Stok ve Envanter Yönetim Sistemi

> 🇹🇷 Türkçe | 🇬🇧 English | .NET 8 | WPF | REST API | Background Sync

---

## 🇹🇷 Türkçe

### Proje Özeti

**InventoryManagement**, modern stok ve envanter yönetim ihtiyaçları için geliştirilmiş tam kapsamlı bir kurumsal uygulamadır. WPF masaüstü istemcisi, mobil entegrasyon için RESTful API, arka plan senkronizasyon hizmeti ve kapsamlı raporlama özellikleri sunar.

### Kullanım Senaryoları

- Perakende ve toptan satış mağazalarında stok takibi
- Depo ve lojistik yönetim sistemleri
- Tedarik zinciri yönetimi
- E-arşiv fatura entegrasyonu gerektiren işletmeler
- Çoklu şube veya cihaz arasında veri senkronizasyonu

### Kullanılan Teknolojiler

| Teknoloji | Sürüm | Amaç |
|-----------|-------|------|
| .NET | 8.0 | Ana framework |
| WPF + CommunityToolkit.Mvvm | .NET 8 | Masaüstü istemci (MVVM) |
| ASP.NET Core | 8.0 | REST API + JWT Authentication |
| Entity Framework Core | 8.0 | ORM / Veritabanı erişimi |
| ClosedXML | 0.102+ | Excel raporlama |
| QuestPDF | 2025.x | PDF raporlama |
| ZXing.Net | 0.16+ | Barkod okuma ve üretme |
| xUnit | 2.5+ | Birim ve entegrasyon testleri |

### Proje Yapısı

```
InventoryManagement/
├── InventoryManagement.Core/           # Domain, Repository, UoW, Services
│   ├── Entities/                       # Product, Category, Supplier, StockMovement
│   ├── Enums/                          # MovementType, ReportFormat, UserRole
│   ├── Interfaces/                     # IRepository<T>, IUnitOfWork, IReportService
│   ├── Repositories/                   # GenericRepository + Spesifik sorgular
│   └── Services/                       # BarcodeService, StockAlertService
│
├── InventoryManagement.WPF/            # Masaüstü İstemci (MVVM)
│   ├── Views/                          # MainWindow, ProductView, ReportView
│   ├── ViewModels/                     # MVVM mantığı, Commands, Bindings
│   ├── Services/                       # ApiClient, LocalizationService
│   └── Resources/                      # Styles, Icons, Strings (TR/EN)
│
├── InventoryManagement.API/            # REST API + JWT
│   ├── Controllers/                    # Products, Stock, Reports, Auth
│   ├── Middleware/                     # JWT doğrulama, Global Exception
│   └── DTOs/                           # Request/Response modelleri
│
├── InventoryManagement.SyncService/    # Arka plan çalışanı
│   ├── Workers/                        # SyncWorker, EArchiveWorker
│   └── BackgroundServices/             # Timer/Quartz.NET tabanlı işler
│
├── InventoryManagement.Tests/          # xUnit testleri
│   ├── UnitTests/                      # Servis mantığı testleri
│   └── IntegrationTests/               # API ve DB entegrasyon testleri
│
├── InventoryManagement.sln
├── README.md
└── .gitignore
```

### Özellikler

| Özellik | Açıklama |
|---------|-----------|
| ✅ **Çift Dilli Arayüz (TR/EN)** | Tüm UI ve raporlar çalışma anında dil değiştirebilir |
| ✅ **Gerçek Barkod Tarama** | Webcam desteği ile barkod okuma ve doğrulama (ZXing.Net) |
| ✅ **Akıllı Stok Yönetimi** | Otomatik stok uyarıları, yeniden sipariş seviyeleri |
| ✅ **Gelişmiş Raporlama** | Excel (ClosedXML) ve PDF (QuestPDF) ihracatı |
| ✅ **Tedarikçi Yönetimi** | CRUD işlemleri, ürün-tedarikçi ilişkisi |
| ✅ **Güvenli REST API** | JWT tabanlı kimlik doğrulama, mobil entegrasyon için hazır |
| ✅ **Repository + Unit of Work** | Test edilebilir ve sürdürülebilir veri erişim katmanı |
| ✅ **Arka Plan İşlemleri** | Veri senkronizasyonu ve e-arşiv entegrasyonu |

### Hızlı Başlangıç

#### 1. Projeyi Klonla

```bash
git clone https://github.com/omertarikbayir/InventoryManagement.git
cd InventoryManagement
```

#### 2. Bağımlılıkları Yükle ve Derle

```bash
dotnet restore
dotnet build InventoryManagement.sln -c Release
```

#### 3. Veritabanını Oluştur (EF Core Migration)

```bash
dotnet ef database update -p InventoryManagement.Core -s InventoryManagement.API
```

#### 4. Uygulamayı Başlat

**WPF İstemcisi:**
```bash
dotnet run --project InventoryManagement.WPF
```

**API Sunucusu:**
```bash
dotnet run --project InventoryManagement.API
```

**Arka Plan Senkronizasyon Servisi:**
```bash
dotnet run --project InventoryManagement.SyncService
```

### API Endpoint'leri (Örnek)

| Metot | Endpoint | Açıklama |
|-------|----------|----------|
| POST | `/api/auth/login` | Kullanıcı girişi, JWT token döner |
| GET | `/api/products` | Ürün listesi (sayfalama + filtreleme) |
| POST | `/api/stock/movement` | Stok giriş/çıkış hareketi ekleme |
| GET | `/api/reports/stock` | Stok durum raporu (Excel/PDF) |

### Kullanım Örneği (C# - Service Layer)

```csharp
// Repository + Unit of Work kullanımı
public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    
    public async Task<IEnumerable<Product>> GetLowStockProductsAsync()
    {
        var repo = _unitOfWork.GetRepository<Product>();
        return await repo.GetAsync(p => p.StockQuantity <= p.ReorderLevel);
    }
}

// Barkod doğrulama
var barcodeService = new BarcodeService();
bool isValid = barcodeService.Validate("8691234567890");
var product = await _unitOfWork.Products.GetByBarcodeAsync(barcode);
```

---

## 🇬🇧 English

### Project Summary

**InventoryManagement** is a comprehensive enterprise application for modern stock and inventory management needs. It features a WPF desktop client, RESTful API for mobile integration, background synchronization service, and extensive reporting capabilities.

### Use Cases

- Inventory tracking for retail and wholesale stores
- Warehouse and logistics management systems
- Supply chain management
- Businesses requiring e-archive invoice integration
- Data synchronization between multiple branches or devices

### Technologies Used

| Technology | Version | Purpose |
|------------|---------|---------|
| .NET | 8.0 | Main framework |
| WPF + CommunityToolkit.Mvvm | .NET 8 | Desktop client (MVVM) |
| ASP.NET Core | 8.0 | REST API + JWT Authentication |
| Entity Framework Core | 8.0 | ORM / Data access |
| ClosedXML | 0.102+ | Excel reporting |
| QuestPDF | 2025.x | PDF reporting |
| ZXing.Net | 0.16+ | Barcode scanning and generation |
| xUnit | 2.5+ | Unit and integration tests |

### Project Structure

```
InventoryManagement/
├── InventoryManagement.Core/           # Domain, Repository, UoW, Services
├── InventoryManagement.WPF/            # Desktop Client (MVVM)
├── InventoryManagement.API/            # REST API + JWT
├── InventoryManagement.SyncService/    # Background worker
├── InventoryManagement.Tests/          # xUnit tests
├── InventoryManagement.sln
├── README.md
└── .gitignore
```

### Features

| Feature | Description |
|---------|-------------|
| ✅ **Bilingual UI (TR/EN)** | Runtime-switchable UI and reports |
| ✅ **Real Barcode Scanning** | Webcam-based barcode reading (ZXing.Net) |
| ✅ **Smart Inventory** | Auto stock alerts, reorder levels |
| ✅ **Advanced Reporting** | Excel (ClosedXML) and PDF (QuestPDF) export |
| ✅ **Supplier Management** | CRUD operations, product-supplier relations |
| ✅ **Secure REST API** | JWT authentication, ready for mobile clients |
| ✅ **Repository + Unit of Work** | Testable and maintainable data layer |
| ✅ **Background Jobs** | Data sync and e-archive integration |

### Quick Start

```bash
git clone https://github.com/omertarikbayir/InventoryManagement.git
cd InventoryManagement
dotnet restore
dotnet build InventoryManagement.sln -c Release

# Run WPF
dotnet run --project InventoryManagement.WPF

# Run API
dotnet run --project InventoryManagement.API
```

---

## 📝 Notlar / Notes

- Bu proje **kurumsal kullanıma hazır** bir şablon olarak tasarlanmıştır | This project is designed as a **production-ready enterprise template**
- Gerçek e-arşiv entegrasyonu için GİB sertifikaları gereklidir | GİB certificates required for real e-archive integration
- Barkod tarama için webcam erişim izni gereklidir | Webcam access required for barcode scanning

---

## 📄 Lisans / License

MIT License - detaylar için [LICENSE](LICENSE) dosyasına bakın | See [LICENSE](LICENSE) file for details.

---

**Production-grade, senior-level codebase ready for extension and team onboarding.**