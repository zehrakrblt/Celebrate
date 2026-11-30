using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Celebrate_EF.Data;
using Celebrate_EF.Models;

namespace Celebrate_EF.Controllers;

// ⭐ Neden HesapController'a eklemedik?
//    HesapController'ın tamamı [AllowAnonymous] (giriş sayfası herkese açık olmalı).
//    Profil ise SADECE giriş yapanlara açık olmalı → ayrı controller,
//    global filtre sayesinde otomatik olarak giriş zorunlu.
public class ProfilController : Controller
{
    private readonly CelebrateDbContext _db;

    public ProfilController(CelebrateDbContext db)
    {
        _db = db;
    }

    // ══════════════════════════════════════════════════════
    //  BİLGİLERİM — GET: /Profil
    // ══════════════════════════════════════════════════════
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        Kullanici? kullanici = await AktifKullaniciyiGetirAsync();
        if (kullanici == null)
            return NotFound();

        var model = new ProfilViewModel { AdSoyad = kullanici.AdSoyad };
        await GosterimBilgileriniDoldurAsync(model, kullanici);

        return View(model);
    }

    // ══════════════════════════════════════════════════════
    //  BİLGİLERİ KAYDET — POST: /Profil
    // ══════════════════════════════════════════════════════
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ProfilViewModel model)
    {
        Kullanici? kullanici = await AktifKullaniciyiGetirAsync();
        if (kullanici == null)
            return NotFound();

        if (!ModelState.IsValid)
        {
            await GosterimBilgileriniDoldurAsync(model, kullanici);
            return View(model);
        }

        // ⭐ Sadece AdSoyad'ı alıyoruz. Formda KullaniciAdi gönderilse bile YOK SAYILIR.
        kullanici.AdSoyad = model.AdSoyad.Trim();
        await _db.SaveChangesAsync();

        // ⭐ Menüdeki isim çerezden (claim) okunuyor. Çerez eski adı taşıyor →
        //    yeni adla oturumu yeniliyoruz. "Beni hatırla" seçimini de koruyoruz.
        var mevcut = await HttpContext.AuthenticateAsync();
        bool beniHatirla = mevcut.Properties?.IsPersistent ?? false;
        await OturumYardimcisi.OturumAcAsync(HttpContext, kullanici, beniHatirla);

        TempData["Basarili"] = "Bilgileriniz güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // ══════════════════════════════════════════════════════
    //  ŞİFRE DEĞİŞTİR — GET: /Profil/Sifre
    // ══════════════════════════════════════════════════════
    [HttpGet]
    public IActionResult Sifre()
    {
        return View(new SifreDegistirViewModel());
    }

    // ══════════════════════════════════════════════════════
    //  ŞİFREYİ KAYDET — POST: /Profil/Sifre
    // ══════════════════════════════════════════════════════
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sifre(SifreDegistirViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        Kullanici? kullanici = await AktifKullaniciyiGetirAsync();
        if (kullanici == null)
            return NotFound();

        // 1) Mevcut şifre doğru mu? (Girişteki gibi: hash'leri karşılaştır)
        if (kullanici.SifreHash != SifreYardimcisi.Hashle(model.MevcutSifre))
        {
            ModelState.AddModelError(nameof(SifreDegistirViewModel.MevcutSifre),
                "Mevcut şifre hatalı.");
            return View(model);
        }

        // 2) Yeni şifre eskisiyle aynı olmasın
        if (model.YeniSifre == model.MevcutSifre)
        {
            ModelState.AddModelError(nameof(SifreDegistirViewModel.YeniSifre),
                "Yeni şifre eskisiyle aynı olamaz.");
            return View(model);
        }

        // 3) Kaydet — düz metin DEĞİL, hash
        kullanici.SifreHash = SifreYardimcisi.Hashle(model.YeniSifre);
        await _db.SaveChangesAsync();

        TempData["Basarili"] = "Şifreniz değiştirildi.";
        return RedirectToAction(nameof(Index));
    }

    // ══════════════════════════════════════════════════════
    //  YARDIMCILAR
    // ══════════════════════════════════════════════════════

    /// <summary>Giriş yapan kullanıcının veritabanı kaydı.</summary>
    private Task<Kullanici?> AktifKullaniciyiGetirAsync()
    {
        // Id çerezden geliyor (DbContext okuyor) → kişi sadece KENDİ profilini görebilir.
        long id = _db.AktifKullaniciId;
        return _db.Kullanicilar.FirstOrDefaultAsync(k => k.KullaniciId == id);
    }

    /// <summary>Formda değişmeyen, sadece gösterilen bilgiler.</summary>
    private async Task GosterimBilgileriniDoldurAsync(ProfilViewModel model, Kullanici kullanici)
    {
        model.KullaniciAdi = kullanici.KullaniciAdi;
        model.UyelikTarihi = kullanici.CreatedDate;
        model.KisiSayisi = await _db.Kisiler.CountAsync();   // query filter → sadece kendi kişileri
    }
}
