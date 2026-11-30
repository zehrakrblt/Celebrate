using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Celebrate_EF.Data;
using Celebrate_EF.Models;

namespace Celebrate_EF.Controllers;

public class HomeController : Controller
{
    private readonly CelebrateDbContext _db;

    public HomeController(CelebrateDbContext db)
    {
        _db = db;
    }

    // ══════════════════════════════════════════════════════
    //  ANA SAYFA (PANEL) — GET: /
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> Index()
    {
        DateTime bugun = DateTime.Today;

        // ⭐ Neden önce hepsini çekip hesabı C#'ta yapıyoruz?
        //    "Sonraki doğum günü" hesabı (29 Şubat kuralı vb.) SQL'e çevrilemez.
        //    Bir kullanıcının kişi sayısı az olduğu için (yüzlerce) bu sorun değil.
        //    Query filter yine sadece BU kullanıcının kişilerini getiriyor.
        List<Kisi> kisiler = await _db.Kisiler.ToListAsync();

        List<DogumGunuSatiri> satirlar = DogumGunuSatiri.Olustur(kisiler, bugun);

        var model = new AnaSayfaViewModel
        {
            ToplamKisi = kisiler.Count,
            BuAyki = kisiler.Count(k => k.DogumTarihi.Month == bugun.Month),
            YediGunIcinde = satirlar.Count(s => s.KalanGun <= 7),

            Bugunkuler = satirlar.Where(s => s.BugunMu).ToList(),
            Yaklasanlar = satirlar.Where(s => s.KalanGun >= 1 && s.KalanGun <= 30).ToList()
        };

        return View(model);
    }

    // Hata sayfası giriş yapmamış kişilere de açık olmalı
    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
