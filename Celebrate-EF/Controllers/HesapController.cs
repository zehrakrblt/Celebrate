using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Celebrate_EF.Data;
using Celebrate_EF.Models;

namespace Celebrate_EF.Controllers;

// ⭐ [AllowAnonymous] ŞART!
//    Program.cs'te tüm uygulama "giriş zorunlu".
//    Bu controller muaf olmazsa giriş sayfası da açılmaz → SONSUZ DÖNGÜ.
[AllowAnonymous]
public class HesapController : Controller
{
    private readonly CelebrateDbContext _db;

    public HesapController(CelebrateDbContext db)
    {
        _db = db;
    }

    // ══════════════════════════════════════════════════════
    //  GİRİŞ FORMU — GET: /Hesap/Giris
    // ══════════════════════════════════════════════════════
    [HttpGet]
    public IActionResult Giris(string? donusUrl = null)
    {
        // Zaten girmişse formu gösterme
        if (User.Identity != null && User.Identity.IsAuthenticated)
            return RedirectToAction("Index", "Home");

        ViewBag.DonusUrl = donusUrl;
        return View();
    }

    // ══════════════════════════════════════════════════════
    //  GİRİŞİ İŞLE — POST: /Hesap/Giris
    // ══════════════════════════════════════════════════════
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Giris(GirisViewModel model, string? donusUrl = null)
    {
        ViewBag.DonusUrl = donusUrl;

        if (!ModelState.IsValid)
            return View(model);

        // Karşılaştırma veritabanında: "bu ad VE bu hash'e sahip satır var mı?"
        string hash = SifreYardimcisi.Hashle(model.Sifre);

        Kullanici? kullanici = await _db.Kullanicilar
            .FirstOrDefaultAsync(k => k.KullaniciAdi == model.KullaniciAdi
                                   && k.SifreHash == hash);

        if (kullanici == null)
        {
            // ⚠️ "Kullanıcı yok" ile "şifre yanlış"ı AYIRMA (user enumeration).
            ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
            return View(model);
        }

        await OturumAcAsync(kullanici, model.BeniHatirla);

        // ⚠️ Url.IsLocalUrl kontrolü ŞART (open redirect koruması)
        if (!string.IsNullOrEmpty(donusUrl) && Url.IsLocalUrl(donusUrl))
            return Redirect(donusUrl);

        return RedirectToAction("Index", "Home");
    }

    // ══════════════════════════════════════════════════════
    //  KAYIT FORMU — GET: /Hesap/Kayit
    // ══════════════════════════════════════════════════════
    [HttpGet]
    public IActionResult Kayit()
    {
        if (User.Identity != null && User.Identity.IsAuthenticated)
            return RedirectToAction("Index", "Home");

        return View();
    }

    // ══════════════════════════════════════════════════════
    //  KAYDI İŞLE — POST: /Hesap/Kayit
    // ══════════════════════════════════════════════════════
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Kayit(KayitViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        string kullaniciAdi = model.KullaniciAdi.Trim();

        // ⚠️ IgnoreQueryFilters: pasif kullanıcıların adlarını da kontrol et
        bool adAlinmis = await _db.Kullanicilar
            .IgnoreQueryFilters()
            .AnyAsync(k => k.KullaniciAdi == kullaniciAdi);

        if (adAlinmis)
        {
            ModelState.AddModelError(nameof(KayitViewModel.KullaniciAdi),
                "Bu kullanıcı adı zaten alınmış. Başka bir tane deneyin.");
            return View(model);
        }

        var kullanici = new Kullanici
        {
            KullaniciAdi = kullaniciAdi,
            AdSoyad = model.AdSoyad.Trim(),
            SifreHash = SifreYardimcisi.Hashle(model.Sifre),   // ⭐ düz metin DEĞİL
            CreatedDate = DateTime.Now,
            AktifMi = true
        };

        try
        {
            _db.Kullanicilar.Add(kullanici);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Yarış koşulu: kontrolden sonra başka biri aynı adı almış olabilir
            ModelState.AddModelError(nameof(KayitViewModel.KullaniciAdi),
                "Bu kullanıcı adı az önce alındı. Başka bir tane deneyin.");
            return View(model);
        }

        // Kayıttan sonra otomatik giriş
        await OturumAcAsync(kullanici, beniHatirla: false);

        TempData["Basarili"] = $"Hoş geldiniz {kullanici.AdSoyad}! Hesabınız oluşturuldu.";
        return RedirectToAction("Index", "Home");
    }

    // ══════════════════════════════════════════════════════
    //  ÇIKIŞ — POST: /Hesap/Cikis
    //  ⚠️ POST: durumu değiştiren işlem GET olmamalı.
    // ══════════════════════════════════════════════════════
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cikis()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["Bilgi"] = "Oturumunuz kapatıldı.";
        return RedirectToAction(nameof(Giris));
    }

    // ══════════════════════════════════════════════════════
    //  YARDIMCI: çerezi oluştur (giriş + kayıt ortak kullanır)
    // ══════════════════════════════════════════════════════
    private async Task OturumAcAsync(Kullanici kullanici, bool beniHatirla)
    {
        var iddialar = new List<Claim>
        {
            // ⭐ DbContext'teki query filter tam olarak bunu okuyor
            new Claim(ClaimTypes.NameIdentifier, kullanici.KullaniciId.ToString()),
            new Claim(ClaimTypes.Name, kullanici.AdSoyad),
            new Claim("KullaniciAdi", kullanici.KullaniciAdi)
        };

        var kimlik = new ClaimsIdentity(iddialar,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var ozellikler = new AuthenticationProperties
        {
            IsPersistent = beniHatirla,
            AllowRefresh = true
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(kimlik),
            ozellikler);
    }
}