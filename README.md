# 🎁 Celebrate — Doğum Günü Hatırlatıcısı

Sevdiklerinin doğum günlerini kaydedip takip edebileceğin bir web uygulaması.
Ana sayfada bugün ve önümüzdeki 30 gün içinde doğum günü olanları, yıllık takvimde ise tüm yılı görebilirsin.

> Bitirme projesi — ASP.NET Core MVC ve Entity Framework Core ile geliştirilmiştir.

---

## ✨ Özellikler

| Özellik | Açıklama |
|---|---|
| **Kullanıcı hesapları** | Kayıt olma, giriş/çıkış, "beni hatırla". Her kullanıcı yalnızca kendi kişilerini görür. |
| **Kişi yönetimi (CRUD)** | Kişi ekleme, listeleme, düzenleme ve silme (soft delete) |
| **Arama ve filtreleme** | İsimle arama, yakınlığa göre filtre (Aile, Arkadaş, Sınıf arkadaşı...) |
| **Ana sayfa paneli** | Bugünkü doğum günleri, önümüzdeki 30 gün, istatistik kartları |
| **Doğum günü hesapları** | Kalan gün, gireceği yaş; 29 Şubat doğumlular için özel kural |
| **Yıllık takvim** | 12 ay, her ayda o ay doğanlar |
| **Profil** | Ad soyad güncelleme, mevcut şifre doğrulamalı şifre değiştirme |
| **Duyarlı tasarım** | Telefon, tablet ve bilgisayarda uyumlu arayüz |

---

## 🛠️ Kullanılan Teknolojiler

- **Backend:** ASP.NET Core MVC (.NET 10), C#
- **Veritabanı:** SQL Server Express, Entity Framework Core 10 (Code First + Migrations)
- **Frontend:** HTML5, CSS3 (CSS değişkenleri), Bootstrap 5, Bootstrap Icons
- **Doğrulama:** Data Annotations + jQuery Validation (hem sunucu hem tarayıcı tarafı)
- **Kimlik doğrulama:** Cookie Authentication

---

## 🚀 Kurulum ve Çalıştırma

### Gereksinimler
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server Express (`.\SQLEXPRESS`)

### Adımlar

```bash
git clone https://github.com/zehrakrblt/Celebrate.git
cd Celebrate/Celebrate-EF
dotnet run
```

Tarayıcıda `http://localhost:5190` adresini aç.

- **Veritabanı otomatik oluşturulur.** Uygulama açılırken bekleyen migration'lar kendiliğinden uygulanır, `Update-Database` çalıştırmaya gerek yoktur.
- **Bağlantı ayarı:** Farklı bir SQL Server kullanıyorsan `Celebrate-EF/appsettings.json` içindeki `CelebrateDb` bağlantı dizesini değiştir.

### Demo hesabı

Geliştirme ortamında `admin` hesabına **12 örnek kişi** otomatik eklenir. Doğum tarihleri uygulamanın açıldığı güne göre hesaplandığı için panel her zaman dolu görünür.

| Kullanıcı adı | Şifre |
|---|---|
| `admin` | `celebrate123` |

---

## 📁 Proje Yapısı

```
Celebrate-EF/
├── Controllers/
│   ├── HesapController.cs     → Giriş, kayıt, çıkış
│   ├── HomeController.cs      → Ana sayfa paneli
│   ├── KisiController.cs      → Kişi CRUD, arama/filtre, takvim
│   └── ProfilController.cs    → Profil ve şifre değiştirme
├── Data/
│   ├── CelebrateDbContext.cs  → EF Core bağlamı, ilişkiler, global query filter
│   ├── OturumYardimcisi.cs    → Oturum çerezi oluşturma
│   ├── SifreYardimcisi.cs     → Şifre hash'leme
│   └── VeriTohumlayici.cs     → Örnek veriler
├── Models/
│   ├── Kisi.cs, Kullanici.cs  → Veritabanı tabloları
│   ├── DogumGunuHesap.cs      → Doğum günü hesapları
│   └── *ViewModel.cs          → Form modelleri
├── Migrations/                → Veritabanı şema geçmişi
├── Views/                     → Razor sayfaları (HTML)
└── wwwroot/
    ├── css/site.css           → Tema ve özel stiller
    └── js/site.js             → Silme onayı
```

---

## 🗄️ Veritabanı

```
Kullanicilar (1) ────< (N) Kisiler
```

| Tablo | Önemli alanlar |
|---|---|
| **Kullanicilar** | KullaniciId, KullaniciAdi (benzersiz), SifreHash, AdSoyad, AktifMi |
| **Kisiler** | KisiId, KullaniciId (FK), AdSoyad, DogumTarihi, Yakinlik, Not, AktifMi |

---

## 🔒 Güvenlik Önlemleri

- **Varsayılan olarak kapalı:** Global yetkilendirme filtresi sayesinde giriş yapmadan hiçbir sayfa açılmaz.
- **Veri izolasyonu:** EF Core *global query filter* ile her sorgu otomatik olarak yalnızca giriş yapan kullanıcının kayıtlarını getirir. Başka kullanıcının kişisine adres çubuğundan erişilemez (404).
- **Overposting koruması:** Formlar ViewModel kullanır; kullanıcı `KullaniciId` gibi alanları gönderemez.
- **CSRF koruması:** Tüm POST formlarında AntiForgery token.
- **Açık yönlendirme koruması:** Girişten sonra yalnızca site içi adreslere yönlendirme.
- **Şifreler hash'lenir:** Veritabanında düz metin şifre tutulmaz.
- **Güvenli çerez:** HttpOnly ve SameSite=Lax.
- **Soft delete:** Silinen kayıtlar kaybolmaz, pasif işaretlenir.

> ⚠️ Şifre hash'leme eğitim amaçlı SHA-256 ile yapılmıştır. Gerçek bir üründe BCrypt veya Argon2 gibi tuzlu (salt) ve yavaş algoritmalar kullanılmalıdır.

---

## 📄 Lisans

MIT — ayrıntılar için [LICENSE](LICENSE) dosyasına bakın.
