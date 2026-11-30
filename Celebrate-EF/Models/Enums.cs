using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Celebrate_EF.Models;

public enum Yakinlik
{
    // ⭐ [Display] → ekranda görünecek Türkçe ad.
    //    Kodda "SinifArkadasi" yazarız, kullanıcı "Sınıf arkadaşı" görür.
    [Display(Name = "Aile")]           Aile = 1,
    [Display(Name = "Arkadaş")]        Arkadas = 2,
    [Display(Name = "Sınıf arkadaşı")] SinifArkadasi = 3,
    [Display(Name = "İş arkadaşı")]    IsArkadasi = 4,
    [Display(Name = "Diğer")]          Diger = 5,
}

public static class EnumYardimcisi
{
    /// <summary>
    /// Bir enum değerinin [Display(Name = "...")] ile verilen adını döner.
    /// Örnek: Yakinlik.SinifArkadasi.GorunenAd() → "Sınıf arkadaşı"
    /// [Display] yoksa kod adını döner.
    /// </summary>
    public static string GorunenAd(this Enum deger)
    {
        return deger.GetType()
                    .GetMember(deger.ToString())
                    .FirstOrDefault()?
                    .GetCustomAttribute<DisplayAttribute>()?
                    .GetName()
               ?? deger.ToString();
    }
}
