namespace Celebrate_EF.Models;

/// <summary>
/// Doğum günüyle ilgili TÜM hesaplar burada.
///
/// ⭐ Neden ayrı bir sınıf?
///    Bu hesapları hem ana sayfa hem Kişilerim listesi kullanıyor.
///    Tek yerde olursa: bir hata olursa tek yerde düzeltilir.
///
/// ⭐ Neden "bugun" parametre olarak geliyor, içeride DateTime.Today yazmıyoruz?
///    Böylece "29 Şubat 2027'de ne olur?" gibi durumları istediğimiz tarihle deneyebiliriz.
/// </summary>
public static class DogumGunuHesap
{
    /// <summary>
    /// Bugünden itibaren (bugün dahil) gelecek ilk doğum günü tarihi.
    /// Örnek: bugün 30 Kasım 2026, doğum 5 Mart 1999 → 5 Mart 2027
    /// </summary>
    public static DateTime SonrakiDogumGunu(DateTime dogumTarihi, DateTime bugun)
    {
        bugun = bugun.Date;

        DateTime buYilki = BuYildakiTarih(dogumTarihi, bugun.Year);

        // Bu yılki geçtiyse → seneye.
        // ⚠️ Bu yıl doğduysa da → seneye. Doğduğu gün "doğum günü" değildir;
        //    ilk doğum günü 1 yaşına girdiği gündür. (Yoksa "0 yaşına girecek" yazardı.)
        if (buYilki < bugun || buYilki.Year == dogumTarihi.Year)
            return BuYildakiTarih(dogumTarihi, bugun.Year + 1);

        return buYilki;
    }

    /// <summary>Doğum gününe kaç gün kaldı? Bugünse 0.</summary>
    public static int KalanGun(DateTime dogumTarihi, DateTime bugun)
    {
        return (SonrakiDogumGunu(dogumTarihi, bugun) - bugun.Date).Days;
    }

    /// <summary>Sonraki doğum gününde kaç yaşına girecek? (Bugünse: bugün girdiği yaş)</summary>
    public static int GirecegiYas(DateTime dogumTarihi, DateTime bugun)
    {
        return SonrakiDogumGunu(dogumTarihi, bugun).Year - dogumTarihi.Year;
    }

    /// <summary>
    /// Doğum gününün verilen yıldaki tarihi.
    /// ⚠️ 29 Şubat doğumlular: artık yıl değilse 28 Şubat sayılır.
    ///    (new DateTime(2027, 2, 29) HATA verirdi — o gün yok!)
    /// </summary>
    private static DateTime BuYildakiTarih(DateTime dogumTarihi, int yil)
    {
        int gun = dogumTarihi.Day;

        if (dogumTarihi.Month == 2 && gun == 29 && !DateTime.IsLeapYear(yil))
            gun = 28;

        return new DateTime(yil, dogumTarihi.Month, gun);
    }
}

/// <summary>
/// Ekranda gösterilecek bir satır: kişi + hesaplanmış bilgiler.
/// Veritabanı tablosu DEĞİL; hesaplanan değerler her seferinde yeniden üretilir.
/// (Kalan gün her gün değişir → veritabanına yazmak anlamsız olurdu.)
/// </summary>
public class DogumGunuSatiri
{
    public Kisi Kisi { get; set; } = null!;
    public DateTime SonrakiTarih { get; set; }
    public int KalanGun { get; set; }
    public int GirecegiYas { get; set; }

    public bool BugunMu => KalanGun == 0;

    /// <summary>Ekranda: "Bugün!", "Yarın", "5 gün sonra"</summary>
    public string KalanGunMetni => KalanGun switch
    {
        0 => "Bugün!",
        1 => "Yarın",
        _ => $"{KalanGun} gün sonra"
    };

    /// <summary>Kişi listesini → yakından uzağa sıralı satırlara çevirir.</summary>
    public static List<DogumGunuSatiri> Olustur(IEnumerable<Kisi> kisiler, DateTime bugun)
    {
        return kisiler
            .Select(k => new DogumGunuSatiri
            {
                Kisi = k,
                SonrakiTarih = DogumGunuHesap.SonrakiDogumGunu(k.DogumTarihi, bugun),
                KalanGun = DogumGunuHesap.KalanGun(k.DogumTarihi, bugun),
                GirecegiYas = DogumGunuHesap.GirecegiYas(k.DogumTarihi, bugun)
            })
            .OrderBy(s => s.KalanGun)
            .ThenBy(s => s.Kisi.AdSoyad)
            .ToList();
    }
}

/// <summary>Ana sayfanın (panel) ihtiyaç duyduğu her şey.</summary>
public class AnaSayfaViewModel
{
    public int ToplamKisi { get; set; }
    public int BuAyki { get; set; }
    public int YediGunIcinde { get; set; }

    public List<DogumGunuSatiri> Bugunkuler { get; set; } = new();
    public List<DogumGunuSatiri> Yaklasanlar { get; set; } = new();   // 1-30 gün
}
