# Dosya Portalı

Dosya Portalı, kullanıcıların dosyalarını merkezi bir ortamda yükleyip yönetebildiği, kategorilere ayırabildiği ve diğer kullanıcılarla paylaşabildiği ASP.NET Core MVC tabanlı bir web uygulamasıdır. Proje; kullanıcı ve rol yönetimi, dosya erişim kontrolleri, paylaşım bağlantıları ve yönetici paneli gibi özellikler sunar.

## Özellikler

### Kullanıcı işlemleri
- Üyelik oluşturma, giriş ve çıkış yapma
- Profil bilgilerini görüntüleme ve güncelleme
- Parola değiştirme
- Kullanıcıya ait dosyaları listeleme ve yönetme

### Dosya yönetimi
- Dosya yükleme, düzenleme, önizleme, indirme ve silme
- Dosyaları kategorilere göre düzenleme
- Dosyaları herkese açık veya gizli olarak belirleme
- Kullanıcının kendi depolama alanı kullanımını görüntüleme
- Dosya boyutu sınırı ve engellenen uzantı kontrolleri
- Dosya indirme sayısını takip etme

### Paylaşım
- Dosyaları belirli kullanıcılarla paylaşma
- Herkese açık dosyalara erişim
- Süreli paylaşım bağlantısı oluşturma (7 gün)
- Paylaşım bağlantısını iptal etme

### Yönetim paneli
- Yönetici panelinde dosya, kategori ve kullanıcı istatistikleri
- En çok indirilen dosyaları görüntüleme
- Kullanıcı ekleme, düzenleme, silme ve rol atama
- Rol yönetimi
- Kategori ekleme, düzenleme ve silme
- Dosyaları yönetme
- Maksimum dosya boyutu, kullanıcı depolama kotası ve engellenen uzantıları yapılandırma
- Son 100 etkinlik kaydını görüntüleme
- SignalR ile canlı bildirimler ve etkinlik günlüğü güncellemeleri

## Kullanılan Teknolojiler

| Teknoloji | Kullanım amacı |
|---|---|
| C# / ASP.NET Core MVC (.NET 7) | Web uygulaması ve MVC mimarisi |
| Microsoft SQL Server | İlişkisel veritabanı |
| Entity Framework Core 7 | ORM ve veritabanı işlemleri |
| ASP.NET Core Identity | Kullanıcı kimlik doğrulama ve rol yönetimi |
| SignalR | Gerçek zamanlı bildirimler |
| AutoMapper | Model ve ViewModel dönüşümleri |
| AspNetCoreHero.ToastNotification | Kullanıcı bildirimleri |
| Bootstrap / SB Admin | Yönetim paneli arayüzü |

## Proje Yapısı

```text
DosyaPortali/
├── DosyaPortali/
│   ├── Controllers/      # MVC controller sınıfları
│   ├── Helpers/          # Yardımcı sınıflar
│   ├── Hubs/             # SignalR hub sınıfları
│   ├── Mapping/          # AutoMapper profilleri
│   ├── Migrations/       # EF Core veritabanı migration dosyaları
│   ├── Models/           # Veritabanı modelleri ve DbContext
│   ├── Repositories/     # Veri erişim katmanı
│   ├── Services/         # Uygulama servisleri
│   ├── ViewModels/       # ViewModel sınıfları
│   ├── Views/            # Razor view dosyaları
│   ├── wwwroot/          # CSS, JavaScript ve statik dosyalar
│   ├── Program.cs        # Uygulama başlangıç ve servis yapılandırması
│   └── appsettings.json  # Uygulama yapılandırması
├── veritabani.sql        # Veritabanı oluşturma betiği
└── DosyaPortali.sln      # Visual Studio çözüm dosyası
```

## Kurulum ve Çalıştırma

### Gereksinimler
- .NET 7 SDK
- Microsoft SQL Server
- Visual Studio 2022 veya .NET CLI

### 1. Projeyi klonlayın

```bash
git clone https://github.com/hakans2004/DosyaPortali.git
cd DosyaPortali
```

### 2. Veritabanı bağlantısını yapılandırın

`DosyaPortali/appsettings.json` dosyasındaki `ConnectionStrings` bölümünde bulunan `sqlCon` bağlantı dizesini kendi SQL Server ortamınıza göre düzenleyin.

Örnek bağlantı dizesi:

```json
{
  "ConnectionStrings": {
    "sqlCon": "Server=SUNUCU_ADI;Database=DosyaPortaliDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

> Gerçek ortamınıza ait parola veya bağlantı bilgilerini herkese açık depoya eklemeyin.

### 3. Veritabanını oluşturun

Visual Studio Package Manager Console üzerinden:

```powershell
Update-Database
```

Alternatif olarak .NET CLI ile:

```bash
dotnet ef database update --project DosyaPortali/DosyaPortali.csproj
```

Projede Entity Framework Core migration dosyaları bulunmaktadır. `veritabani.sql` dosyası SQL Server üzerinde kullanılabilecek veritabanı betiğidir; migration yaklaşımıyla kurulum yapıyorsanız ayrıca SQL betiğini çalıştırmanız gerekmez.

### 4. Uygulamayı çalıştırın

Çözüm dosyasını Visual Studio ile açıp `DosyaPortali` projesini başlangıç projesi olarak çalıştırabilir veya terminalden:

```bash
dotnet run --project DosyaPortali/DosyaPortali.csproj
```

Uygulama başlatıldığında terminalde/Visual Studio çıktısında belirtilen yerel adresi tarayıcıda açın.

## Dosya Depolama

Yüklenen dosyalar uygulamanın çalışma dizininde oluşturulan `Uploads` klasöründe saklanır. Veritabanında dosyanın adı, boyutu, içerik türü, kategorisi, sahibi ve erişim bilgileri tutulur. Uygulamayı başka bir ortama taşırken veritabanıyla birlikte `Uploads` klasörünün de yedeklenmesi gerekir.

## Veritabanı Modelleri

Uygulamanın temel veri modelleri:

- `AppUser` ve `AppRole`: Identity tabanlı kullanıcı ve rol kayıtları
- `FileItem`: Dosya bilgileri, sahibi, kategorisi, görünürlüğü ve indirme sayısı
- `Category`: Dosya kategorileri
- `UserFile`: Kullanıcılarla paylaşılan dosyalar arasındaki ilişki
- `SiteSetting`: Depolama kotası, dosya boyutu sınırı ve engellenen uzantı ayarları
- `ActivityLog`: Kullanıcı etkinlik kayıtları

## Yetkilendirme

Uygulamada `Admin` ve `User` rolleri tanımlıdır. Yönetim işlemleri yönetici rolüyle sınırlandırılmıştır. Kullanıcılar kendi dosyalarını yönetebilir; erişim kurallarına göre herkese açık veya kendileriyle paylaşılmış dosyalara erişebilir.

---

**Not:** Bu proje bir final projesi kapsamında geliştirilmiştir.
