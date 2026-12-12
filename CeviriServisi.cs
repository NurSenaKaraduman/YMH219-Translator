using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Translator;

// API ile ilgili her şey bu sınıfta; form yalnızca CevirAsync'i çağırır.
public class CeviriServisi
{
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(10) };

    public async Task<string> CevirAsync(string metin, string kaynak, string hedef, string anahtar)
    {
        if (string.IsNullOrWhiteSpace(metin))
            throw new ArgumentException("Lütfen çevrilecek bir metin girin.");
        if (kaynak == hedef)
            throw new ArgumentException("Kaynak ve hedef dil aynı olamaz.");
        if (metin.Length > 5000)
            throw new ArgumentException("Metin çok uzun (en fazla 5000 karakter).");

        if (string.IsNullOrWhiteSpace(anahtar) || anahtar.Any(c => c < 33 || c > 126))
            throw new ArgumentException("Lecto panelindeki API anahtarını kontrol edin.");

        using var istek = new HttpRequestMessage(HttpMethod.Post, "https://api.lecto.ai/v1/translate/text");
        istek.Headers.Add("X-API-Key", anahtar);
        istek.Content = JsonContent.Create(new { texts = new[] { metin }, from = kaynak, to = new[] { hedef } });
        using var cevap = await _http.SendAsync(istek);
        if (cevap.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            throw new InvalidOperationException("Lecto erişimi reddetti. Anahtarınızı ve hesap durumunu kontrol edin.");
        if (cevap.StatusCode == HttpStatusCode.TooManyRequests)
            throw new InvalidOperationException("Lecto istek sınırına ulaşıldı. Bir süre sonra tekrar deneyin.");
        if (!cevap.IsSuccessStatusCode)
            throw new InvalidOperationException($"Lecto isteği tamamlayamadı (HTTP {(int)cevap.StatusCode}).");

        return CevabiOku(await cevap.Content.ReadAsStringAsync());
    }

    internal static string CevabiOku(string veri)
    {
        using var belge = JsonDocument.Parse(veri);
        var kok = belge.RootElement;
        if (kok.ValueKind != JsonValueKind.Object ||
            !kok.TryGetProperty("translations", out var diller) ||
            diller.ValueKind != JsonValueKind.Array || diller.GetArrayLength() == 0 ||
            diller[0].ValueKind != JsonValueKind.Object ||
            !diller[0].TryGetProperty("translated", out var metinler) ||
            metinler.ValueKind != JsonValueKind.Array || metinler.GetArrayLength() == 0 ||
            metinler[0].ValueKind != JsonValueKind.String)
            throw new JsonException();

        string? sonuc = metinler[0].GetString();
        if (string.IsNullOrWhiteSpace(sonuc))
            throw new InvalidOperationException("Servis boş cevap döndürdü.");
        return sonuc;
    }
}
