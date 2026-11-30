using Microsoft.EntityFrameworkCore;
using Celebrate_EF.Models;
using System.Security.Claims;

namespace Celebrate_EF.Data;

public class CelebrateDbContext : DbContext
{
    // ══════════════════════════════════════════════════════
    //  AKTİF KULLANICI
    //  Her HTTP isteğinde yeni bir DbContext oluşur;
    //  bu alan o isteği yapan kullanıcının id'siyle dolar.
    // ══════════════════════════════════════════════════════
    private readonly long _aktifKullaniciId;

    /// <summary>
    /// Controller'lar yeni kişi eklerken bunu kullanır.
    /// Giriş yapılmamışsa 0 döner.
    /// </summary>
    public long AktifKullaniciId => _aktifKullaniciId;

    public CelebrateDbContext(DbContextOptions<CelebrateDbContext> options,
                              IHttpContextAccessor httpContextAccessor)
        : base(options)
    {
        // Giriş yapan kullanıcının id'si çerezde claim olarak duruyor.
        var claim = httpContextAccessor.HttpContext?.User
                        ?.FindFirst(ClaimTypes.NameIdentifier);

        if (claim != null && long.TryParse(claim.Value, out long id))
            _aktifKullaniciId = id;
        else
            _aktifKullaniciId = 0;   // giriş yok → boş liste
    }

    public DbSet<Kisi> Kisiler { get; set; }
    public DbSet<Kullanici> Kullanicilar { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ══════════════════════════════════════════════════════
        //  1) BENZERSİZLİK
        //  Aynı kullanıcı adıyla iki hesap açılamaz.
        // ══════════════════════════════════════════════════════
        modelBuilder.Entity<Kullanici>()
            .HasIndex(k => k.KullaniciAdi)
            .IsUnique();

        // ══════════════════════════════════════════════════════
        //  2) İNDEKS
        //  Kişileri doğum tarihine göre sürekli sıralayacağız.
        // ══════════════════════════════════════════════════════
        modelBuilder.Entity<Kisi>()
            .HasIndex(k => k.DogumTarihi);

        // ══════════════════════════════════════════════════════
        //  3) SAHİPLİK İLİŞKİSİ
        //  Her kişi bir kullanıcıya aittir.
        //  Kullanıcı silinirse kişileri silinmesin (soft delete var).
        // ══════════════════════════════════════════════════════
        modelBuilder.Entity<Kisi>()
            .HasOne(k => k.Kullanici)
            .WithMany(u => u.Kisiler)
            .HasForeignKey(k => k.KullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        // ══════════════════════════════════════════════════════
        //  4) GLOBAL QUERY FILTER
        //  Her sorguya otomatik: silinmemiş VE bu kullanıcıya ait
        // ══════════════════════════════════════════════════════
        modelBuilder.Entity<Kisi>()
            .HasQueryFilter(k => k.AktifMi && k.KullaniciId == _aktifKullaniciId);

        modelBuilder.Entity<Kullanici>()
            .HasQueryFilter(k => k.AktifMi);

        // ══════════════════════════════════════════════════════
        //  SABİT BAŞLANGIÇ VERİSİ
        //  ⚠️ DateTime.Now KULLANILAMAZ — sabit tarih zorunlu.
        // ══════════════════════════════════════════════════════
        var sabitTarih = new DateTime(2026, 1, 1, 9, 0, 0);

        // Admin hesabı — şifre: celebrate123
        modelBuilder.Entity<Kullanici>().HasData(
            new Kullanici
            {
                KullaniciId = 1,
                KullaniciAdi = "admin",
                SifreHash = SifreYardimcisi.Hashle("celebrate123"),
                AdSoyad = "Sistem Yöneticisi",
                CreatedDate = sabitTarih,
                AktifMi = true
            }
        );
    }
}