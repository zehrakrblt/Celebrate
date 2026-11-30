using Microsoft.EntityFrameworkCore;
using Celebrate_EF.Models;

namespace Celebrate_EF.Data;

/// <summary>
/// Geliştirme/sunum için örnek kişiler ("seed data" = tohum veri).
/// Sadece Development ortamında çalışır (Program.cs'te kontrol ediliyor).
/// </summary>
public static class VeriTohumlayici
{
    private const long AdminId = 1;   // CelebrateDbContext'te HasData ile eklenen admin

    public static async Task KisileriEkleAsync(CelebrateDbContext db)
    {
        // ⚠️ IgnoreQueryFilters ŞART!
        //    Uygulama açılırken kimse giriş yapmamış → AktifKullaniciId = 0.
        //    Query filter "KullaniciId == 0" arardı ve hep boş dönerdi.
        //    Burada filtreyi kapatıp örnekler daha önce eklenmiş mi diye doğrudan bakıyoruz.
        //    (İlk örnek kişi varsa → hepsi eklenmiş demektir. Silinmiş olsa bile
        //     IgnoreQueryFilters onu bulur → silinen örnekler geri gelmez.)
        bool zatenVar = await db.Kisiler
            .IgnoreQueryFilters()
            .AnyAsync(k => k.KullaniciId == AdminId && k.AdSoyad == "Ayşe Yılmaz");

        // Daha önce eklendiyse tekrar ekleme (her açılışta çoğalmasın)
        if (zatenVar)
            return;

        DateTime bugun = DateTime.Today;

        // ⭐ Tarihler BUGÜNE GÖRE hesaplanıyor:
        //    (bugünden kaç gün sonra doğum günü, kaç yaşına girecek)
        //    Böylece demo hangi gün yapılırsa yapılsın panel dolu görünür.
        var ornekler = new (string Ad, int GunSonra, int Yas, Yakinlik Yakinlik, string? Not)[]
        {
            ("Ayşe Yılmaz",     0, 24, Yakinlik.Arkadas,       "Çikolatalı pastayı çok sever"),
            ("Mehmet Kaya",     1, 52, Yakinlik.Aile,          "Babam — saat hediye edilebilir"),
            ("Elif Demir",      3, 23, Yakinlik.SinifArkadasi, null),
            ("Can Öztürk",      6, 31, Yakinlik.IsArkadasi,    "Kahve tutkunu"),
            ("Zeynep Arslan",  12, 27, Yakinlik.Arkadas,       null),
            ("Fatma Kaya",     19, 49, Yakinlik.Aile,          "Annem — çiçek almayı unutma!"),
            ("Burak Şahin",    27, 22, Yakinlik.SinifArkadasi, "Proje grubundan"),
            ("Selin Aydın",    45, 26, Yakinlik.Arkadas,       null),
            ("Emre Çelik",     80, 35, Yakinlik.IsArkadasi,    null),
            ("Deniz Koç",     130, 18, Yakinlik.Aile,          "Kuzenim"),
            ("Gizem Polat",   200, 24, Yakinlik.SinifArkadasi, null),
            ("Ahmet Yıldız",  290, 64, Yakinlik.Diger,         "Komşumuz"),
        };

        foreach (var o in ornekler)
        {
            // Doğum günü = bugün + GunSonra; doğum yılı = o yıl - Yaş
            DateTime dogumGunu = bugun.AddDays(o.GunSonra);

            db.Kisiler.Add(new Kisi
            {
                KullaniciId = AdminId,
                AdSoyad = o.Ad,
                DogumTarihi = dogumGunu.AddYears(-o.Yas),
                Yakinlik = o.Yakinlik,
                Not = o.Not,
                CreatedDate = DateTime.Now,
                AktifMi = true
            });
        }

        await db.SaveChangesAsync();
    }
}
