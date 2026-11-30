using System.ComponentModel.DataAnnotations;

namespace Celebrate_EF.Models;

/// <summary>
/// Profil "Bilgilerim" formu — veritabanı tablosu DEĞİL.
/// Sadece AdSoyad değiştirilebilir. Kullanıcı adı sadece GÖSTERİLİR
/// (giriş anahtarı olduğu için değiştirilemez; formdan gelse bile kullanmıyoruz).
/// </summary>
public class ProfilViewModel
{
    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(255, MinimumLength = 3,
        ErrorMessage = "Ad soyad 3-255 karakter olmalıdır.")]
    [Display(Name = "Ad soyad")]
    public string AdSoyad { get; set; } = "";

    // ── Sadece ekranda gösterilecek bilgiler ──
    public string KullaniciAdi { get; set; } = "";
    public DateTime UyelikTarihi { get; set; }
    public int KisiSayisi { get; set; }
}

/// <summary>Şifre değiştirme formu.</summary>
public class SifreDegistirViewModel
{
    // ⭐ Neden mevcut şifreyi soruyoruz?
    //    Bilgisayar açık unutulursa, başkası oturumu kullanıp
    //    şifreyi değiştirerek hesabı ele geçiremesin.
    [Required(ErrorMessage = "Mevcut şifre gerekli.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mevcut şifre")]
    public string MevcutSifre { get; set; } = "";

    [Required(ErrorMessage = "Yeni şifre gerekli.")]
    [StringLength(100, MinimumLength = 6,
        ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "Yeni şifre")]
    public string YeniSifre { get; set; } = "";

    [Required(ErrorMessage = "Yeni şifre tekrarı gerekli.")]
    [Compare(nameof(YeniSifre), ErrorMessage = "Şifreler eşleşmiyor.")]
    [DataType(DataType.Password)]
    [Display(Name = "Yeni şifre (tekrar)")]
    public string YeniSifreTekrar { get; set; } = "";
}
