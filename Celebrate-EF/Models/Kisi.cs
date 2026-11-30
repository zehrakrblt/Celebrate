using System.ComponentModel.DataAnnotations;

namespace Celebrate_EF.Models;

public class Kisi
{
    // "<SınıfAdı>Id" → EF bunu birincil anahtar kabul eder
    public long KisiId { get; set; }

    // Bu kişiyi ekleyen kullanıcı (yabancı anahtar)
    public long KullaniciId { get; set; }

    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(100, ErrorMessage = "En fazla 100 karakter olabilir.")]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = "";

    [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Doğum tarihi")]
    public DateTime DogumTarihi { get; set; }

    // ⭐ enum — int olarak saklanacak
    [Display(Name = "Yakınlık")]
    public Yakinlik Yakinlik { get; set; } = Yakinlik.Arkadas;

    [StringLength(500, ErrorMessage = "En fazla 500 karakter olabilir.")]
    [Display(Name = "Not")]
    public string? Not { get; set; }

    [Display(Name = "Kayıt tarihi")]
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    [Display(Name = "Güncelleme tarihi")]
    public DateTime? UpdatedDate { get; set; }

    public bool AktifMi { get; set; } = true;

    // ── Navigasyon ───────────────────────────────────────────
    // Bu kişiyi ekleyen kullanıcı
    public Kullanici? Kullanici { get; set; }
}