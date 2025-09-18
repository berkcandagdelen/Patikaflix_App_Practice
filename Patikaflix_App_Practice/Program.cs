using PatikaDiziler;
using System.Globalization;

InputHelper.Hazirla();

// 1) Ana liste
List<Dizi> diziler = new();

// 1.a) Kullanıcıdan dizi ekleme döngüsü
while (true)
{
    Console.WriteLine("\n=== Yeni Dizi Ekle ===");

    var d = new Dizi
    {
        Ad = InputHelper.ReadNonEmpty("Dizi Adı: "),
        YapimYili = InputHelper.ReadInt("Yapım Yılı: ", 1900, DateTime.Now.Year),
        Tur = InputHelper.ReadNonEmpty("Dizi Türü: "),
        BaslamaYili = InputHelper.ReadInt("Yayınlanmaya Başlama Yılı: ", 1900, DateTime.Now.Year),
        Yonetmen = InputHelper.ReadNonEmpty("Yönetmen: "),
        Platform = InputHelper.ReadNonEmpty("Yayınlandığı İlk Platform: ")
    };

    diziler.Add(d);

    if (!InputHelper.ReadEvetHayir("Yeni bir dizi eklemek ister misiniz?"))
        break;
}

// 2) Komedi dizilerinden yeni liste
var komediDiziler = diziler
    .Where(d => d.Tur.Contains("komedi", StringComparison.OrdinalIgnoreCase))
    .Select(d => new KomediDizi { Ad = d.Ad, Tur = d.Tur, Yonetmen = d.Yonetmen })
    .OrderBy(k => k.Ad, StringComparer.CurrentCultureIgnoreCase)        // önce dizi adı
    .ThenBy(k => k.Yonetmen, StringComparer.CurrentCultureIgnoreCase)   // sonra yönetmen
    .ToList();

// 3) Sonuçları yazdır
Console.WriteLine("\n--- Komedi Dizileri (Ad → Yönetmen sıralı) ---");
if (komediDiziler.Count == 0)
{
    Console.WriteLine("Komedi türünde dizi bulunamadı.");
}
else
{
    YazdirTablo(komediDiziler);
}

static void YazdirTablo(List<KomediDizi> liste)
{
    // Basit tablo hizalaması
    int wAd = Math.Max("Dizi Adı".Length, liste.Max(x => x.Ad.Length));
    int wTur = Math.Max("Dizi Türü".Length, liste.Max(x => x.Tur.Length));
    int wYon = Math.Max("Yönetmen".Length, liste.Max(x => x.Yonetmen.Length));

    Console.WriteLine($"{Pad("Dizi Adı", wAd)} | {Pad("Dizi Türü", wTur)} | {Pad("Yönetmen", wYon)}");
    Console.WriteLine(new string('-', wAd + wTur + wYon + 6));
    foreach (var k in liste)
        Console.WriteLine($"{Pad(k.Ad, wAd)} | {Pad(k.Tur, wTur)} | {Pad(k.Yonetmen, wYon)}");

    static string Pad(string s, int w) => s.PadRight(w);
}
