using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Celebrate_EF.Data;
using Celebrate_EF.Models;

namespace Celebrate_EF.Controllers;

// ⭐ [Authorize] yazmadık ama bu controller yine de giriş ister:
//    Program.cs'teki global filtre her yeri varsayılan olarak kilitliyor.
public class KisiController : Controller
{
    private readonly CelebrateDbContext _db;

    public KisiController(CelebrateDbContext db)
    {
        _db = db;
    }

    // ══════════════════════════════════════════════════════
    //  LİSTE — GET: /Kisi  veya  /Kisi?ara=ayşe&yakinlik=1
    //  ara ve yakinlik boşsa → filtre yok, herkes listelenir.
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> Index(string? ara, Yakinlik? yakinlik)
    {
        // ⭐ "Where KullaniciId == ..." yazmadık!
        //    DbContext'teki global query filter her sorguya otomatik ekliyor:
        //    sadece silinmemiş VE giriş yapan kullanıcıya ait kişiler gelir.

        // ⭐ IQueryable: sorgu henüz ÇALIŞMADI, sadece hazırlanıyor.
        //    Aşağıdaki if'ler koşula göre Where ekler; ToListAsync'te
        //    hepsi TEK bir SQL sorgusuna dönüşüp veritabanında çalışır.
        IQueryable<Kisi> sorgu = _db.Kisiler;

        if (!string.IsNullOrWhiteSpace(ara))
        {
            string aranan = ara.Trim();
            sorgu = sorgu.Where(k => k.AdSoyad.Contains(aranan));   // SQL: LIKE '%ayşe%'
        }

        if (yakinlik.HasValue)
        {
            sorgu = sorgu.Where(k => k.Yakinlik == yakinlik.Value);
        }

        List<Kisi> kisiler = await sorgu.ToListAsync();

        // Görünüm için: form kutularında seçilenler kalsın + "hiç kişi yok" ile "sonuç yok"u ayırabilelim
        ViewBag.Ara = ara;
        ViewBag.Yakinlik = yakinlik;
        ViewBag.FiltreVar = !string.IsNullOrWhiteSpace(ara) || yakinlik.HasValue;
        ViewBag.ToplamKisi = await _db.Kisiler.CountAsync();

        // Yaş, kalan gün hesapla + en yakın doğum günü en üstte olacak şekilde sırala
        List<DogumGunuSatiri> satirlar = DogumGunuSatiri.Olustur(kisiler, DateTime.Today);

        return View(satirlar);
    }

    // ══════════════════════════════════════════════════════
    //  YILLIK TAKVİM — GET: /Kisi/Takvim
    //  12 ay, her ayda o ay doğanlar (gün sırasıyla).
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> Takvim()
    {
        List<Kisi> kisiler = await _db.Kisiler.ToListAsync();

        // ⭐ ToLookup: "ay numarası → o ayın kişileri" şeklinde gruplar.
        //    aylar[3] → Mart'ta doğanlar. O ayda kimse yoksa boş liste döner (hata değil).
        ILookup<int, Kisi> aylar = kisiler
            .OrderBy(k => k.DogumTarihi.Day)
            .ThenBy(k => k.AdSoyad)
            .ToLookup(k => k.DogumTarihi.Month);

        return View(aylar);
    }

    // ══════════════════════════════════════════════════════
    //  EKLEME FORMU — GET: /Kisi/Ekle
    // ══════════════════════════════════════════════════════
    [HttpGet]
    public IActionResult Ekle()
    {
        return View(new KisiFormViewModel());
    }

    // ══════════════════════════════════════════════════════
    //  EKLEMEYİ İŞLE — POST: /Kisi/Ekle
    // ══════════════════════════════════════════════════════
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(KisiFormViewModel model)
    {
        TarihiKontrolEt(model);

        if (!ModelState.IsValid)
            return View(model);   // hataları göstermek için formu tekrar aç

        // Formdan gelen alanları kopyala, gerisini BİZ dolduruyoruz.
        var kisi = new Kisi
        {
            AdSoyad = model.AdSoyad.Trim(),
            DogumTarihi = model.DogumTarihi!.Value.Date,   // saat kısmını at
            Yakinlik = model.Yakinlik,
            Not = string.IsNullOrWhiteSpace(model.Not) ? null : model.Not.Trim(),

            KullaniciId = _db.AktifKullaniciId,   // ⭐ formdan DEĞİL, çerezden
            CreatedDate = DateTime.Now,
            AktifMi = true
        };

        _db.Kisiler.Add(kisi);
        await _db.SaveChangesAsync();

        TempData["Basarili"] = $"{kisi.AdSoyad} eklendi.";

        // ⭐ POST'tan sonra yönlendir (Post-Redirect-Get).
        //    Yönlendirmezsek kullanıcı F5'e basınca form tekrar gönderilir → aynı kişi iki kez eklenir.
        return RedirectToAction(nameof(Index));
    }

    // ══════════════════════════════════════════════════════
    //  DÜZENLEME FORMU — GET: /Kisi/Duzenle/5
    // ══════════════════════════════════════════════════════
    [HttpGet]
    public async Task<IActionResult> Duzenle(long id)
    {
        // ⭐ GÜVENLİK: Biri adres çubuğuna /Kisi/Duzenle/99 yazıp
        //    başkasının kişisini açmaya çalışırsa ne olur?
        //    Query filter sadece BU kullanıcının kişilerini aradığı için
        //    kişi bulunamaz → 404. Ekstra kontrol yazmamıza gerek yok.
        Kisi? kisi = await _db.Kisiler.FirstOrDefaultAsync(k => k.KisiId == id);

        if (kisi == null)
            return NotFound();

        // Veritabanı nesnesini → form modeline kopyala
        var model = new KisiFormViewModel
        {
            AdSoyad = kisi.AdSoyad,
            DogumTarihi = kisi.DogumTarihi,
            Yakinlik = kisi.Yakinlik,
            Not = kisi.Not
        };

        ViewBag.KisiId = id;
        return View(model);
    }

    // ══════════════════════════════════════════════════════
    //  DÜZENLEMEYİ İŞLE — POST: /Kisi/Duzenle/5
    // ══════════════════════════════════════════════════════
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(long id, KisiFormViewModel model)
    {
        TarihiKontrolEt(model);

        if (!ModelState.IsValid)
        {
            ViewBag.KisiId = id;
            return View(model);
        }

        Kisi? kisi = await _db.Kisiler.FirstOrDefaultAsync(k => k.KisiId == id);

        if (kisi == null)
            return NotFound();

        // ⭐ Sadece formdaki alanları güncelliyoruz.
        //    KullaniciId, CreatedDate, AktifMi'ye DOKUNMUYORUZ.
        kisi.AdSoyad = model.AdSoyad.Trim();
        kisi.DogumTarihi = model.DogumTarihi!.Value.Date;
        kisi.Yakinlik = model.Yakinlik;
        kisi.Not = string.IsNullOrWhiteSpace(model.Not) ? null : model.Not.Trim();
        kisi.UpdatedDate = DateTime.Now;

        // EF değişiklikleri kendisi fark eder (change tracking) → sadece UPDATE çalışır.
        await _db.SaveChangesAsync();

        TempData["Basarili"] = $"{kisi.AdSoyad} güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // ══════════════════════════════════════════════════════
    //  SİL — POST: /Kisi/Sil/5
    //  ⚠️ Sadece POST. Silme bir link (GET) olsaydı, bir resim etiketi
    //     veya tarayıcının ön yüklemesi bile kişiyi silebilirdi.
    // ══════════════════════════════════════════════════════
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(long id)
    {
        Kisi? kisi = await _db.Kisiler.FirstOrDefaultAsync(k => k.KisiId == id);

        if (kisi == null)
            return NotFound();

        // ⭐ SOFT DELETE: satırı silmiyoruz, pasif yapıyoruz.
        //    Query filter (AktifMi == true) sayesinde artık hiçbir listede görünmez,
        //    ama veri kaybolmaz — gerekirse geri getirilebilir.
        kisi.AktifMi = false;
        kisi.UpdatedDate = DateTime.Now;
        await _db.SaveChangesAsync();

        TempData["Bilgi"] = $"{kisi.AdSoyad} silindi.";
        return RedirectToAction(nameof(Index));
    }

    // ══════════════════════════════════════════════════════
    //  YARDIMCI: Ekle ve Duzenle ortak kuralı
    //  Data annotation'larla yazılamayan kuralları burada kontrol ederiz.
    // ══════════════════════════════════════════════════════
    private void TarihiKontrolEt(KisiFormViewModel model)
    {
        if (model.DogumTarihi.HasValue && model.DogumTarihi.Value.Date > DateTime.Today)
        {
            ModelState.AddModelError(nameof(KisiFormViewModel.DogumTarihi),
                "Doğum tarihi gelecekte olamaz.");
        }
    }
}
