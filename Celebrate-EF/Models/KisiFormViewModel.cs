using System.ComponentModel.DataAnnotations;

namespace Celebrate_EF.Models;

/// <summary>
/// Kişi ekleme (ve ileride düzenleme) formunun taşıyıcısı — veritabanı tablosu DEĞİL.
///
/// ⭐ Neden Kisi sınıfını doğrudan forma bağlamıyoruz?
///    Kisi'de KullaniciId ve AktifMi var. Forma bağlasaydık, kötü niyetli biri
///    F12 ile KullaniciId=5 göndererek kişiyi BAŞKASININ listesine ekleyebilirdi.
///    (Buna "overposting" denir — KayitViewModel'deki kuralın aynısı.)
///    KURAL: Kullanıcıdan gelen modele SADECE gereken alanları koy.
/// </summary>
public class KisiFormViewModel
{
    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(100, ErrorMessage = "En fazla 100 karakter olabilir.")]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = "";

    // ⭐ Neden DateTime? (soru işaretli)?
    //    DateTime boş olamaz; boş bırakılırsa 01.01.0001 olur ve [Required] bunu YAKALAYAMAZ.
    //    DateTime? boş olabilir → boş bırakılırsa [Required] hatayı gösterir.
    [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Doğum tarihi")]
    public DateTime? DogumTarihi { get; set; }

    [Display(Name = "Yakınlık")]
    public Yakinlik Yakinlik { get; set; } = Yakinlik.Arkadas;

    [StringLength(500, ErrorMessage = "En fazla 500 karakter olabilir.")]
    [Display(Name = "Not")]
    public string? Not { get; set; }
}
