// ══════════════════════════════════════════════════════
//  SİLMEDEN ÖNCE ONAY
//  class="sil-formu" olan her form gönderilmeden önce sorar.
//
//  ⭐ Neden HTML'e onsubmit="return confirm('@kisi.AdSoyad ...')" yazmadık?
//     İsimde tırnak (') olursa (örn. "D'Angelo") JavaScript bozulur,
//     hatta kötü niyetli bir isimle kod çalıştırılabilir (XSS).
//     İsmi data-ad özelliğinde taşıyıp burada okumak güvenli.
// ══════════════════════════════════════════════════════
document.querySelectorAll("form.sil-formu").forEach(function (form) {
    form.addEventListener("submit", function (olay) {
        var ad = form.dataset.ad || "Bu kişi";
        if (!confirm(ad + " silinsin mi?")) {
            olay.preventDefault();   // "İptal" → formu gönderme
        }
    });
});
