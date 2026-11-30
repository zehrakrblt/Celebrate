using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Celebrate_EF.Models;

namespace Celebrate_EF.Data;

/// <summary>
/// Oturum çerezini oluşturur.
/// ⭐ Giriş, kayıt VE profil (ad değişince) aynı kodu kullanıyor → tek yerde.
/// </summary>
public static class OturumYardimcisi
{
    public static async Task OturumAcAsync(HttpContext httpContext, Kullanici kullanici, bool beniHatirla)
    {
        var iddialar = new List<Claim>
        {
            // ⭐ DbContext'teki query filter tam olarak bunu okuyor
            new Claim(ClaimTypes.NameIdentifier, kullanici.KullaniciId.ToString()),
            new Claim(ClaimTypes.Name, kullanici.AdSoyad),   // menüde görünen ad
            new Claim("KullaniciAdi", kullanici.KullaniciAdi)
        };

        var kimlik = new ClaimsIdentity(iddialar,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var ozellikler = new AuthenticationProperties
        {
            IsPersistent = beniHatirla,
            AllowRefresh = true
        };

        await httpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(kimlik),
            ozellikler);
    }
}
