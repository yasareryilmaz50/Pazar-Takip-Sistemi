// VeritabaniBaglanti.cs - Veri tabani baglanti bilgilerini tek merkezden yonetir
namespace SDLC_Pazar_Takip_Sistemi.DataAccess;

// VeritabaniBaglanti sinifi: baglanti dizesi ve dosya yolu ayarlarini tutar
public static class VeritabaniBaglanti
{
    // Veritabani dosya adi sabiti
    public const string VeritabaniDosyaAdi = "pazar_takip.db";

    // SQL kurulum script dosya adi sabiti
    public const string KurulumScriptAdi = "pazar_takip_init.sql";

    // Veritabani klasor adi sabiti
    public const string VeriKlasoru = "Data";

    // Baglanti dizesini olusturup dondurur
    public static string BaglantiDizesiAl()
    {
        // Uygulamanin calistigi klasor yolunu al
        string uygulamaKok = AppDomain.CurrentDomain.BaseDirectory;
        // Data klasorunun tam yolunu birlestir
        string veriKlasorYolu = Path.Combine(uygulamaKok, VeriKlasoru);
        // Data klasoru yoksa olustur
        Directory.CreateDirectory(veriKlasorYolu);
        // Veritabani dosyasinin tam yolunu birlestir
        string veritabaniDosyaYolu = Path.Combine(veriKlasorYolu, VeritabaniDosyaAdi);
        // SQLite baglanti dizesini olustur ve dondur
        return $"Data Source={veritabaniDosyaYolu};Version=3;";
    }

    // Veritabani dosyasinin tam yolunu dondurur
    public static string VeritabaniDosyaYoluAl()
    {
        // Uygulamanin calistigi klasor yolunu al
        string uygulamaKok = AppDomain.CurrentDomain.BaseDirectory;
        // Data klasor yolunu birlestir
        string veriKlasorYolu = Path.Combine(uygulamaKok, VeriKlasoru);
        // Data klasoru yoksa olustur
        Directory.CreateDirectory(veriKlasorYolu);
        // Veritabani dosya yolunu dondur
        return Path.Combine(veriKlasorYolu, VeritabaniDosyaAdi);
    }

    // Kurulum SQL dosyasinin tam yolunu dondurur
    public static string KurulumScriptYoluAl()
    {
        // Uygulamanin calistigi klasor yolunu al
        string uygulamaKok = AppDomain.CurrentDomain.BaseDirectory;
        // Once Data altindaki script yolunu dene
        string scriptYolu = Path.Combine(uygulamaKok, VeriKlasoru, KurulumScriptAdi);
        // Script dosyasi varsa yolu dondur
        if (File.Exists(scriptYolu))
            return scriptYolu;
        // Alternatif yol: kok/Data alti
        return Path.Combine(uygulamaKok, VeriKlasoru, KurulumScriptAdi);
    }
}
