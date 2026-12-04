// UrunDepoKayit.cs - Urun/depo kayit varlik sinifi (en az 8 farkli veri turu)
namespace SDLC_Pazar_Takip_Sistemi.Entities;

// UrunDepoKayit: veri tabani UrunDepoKayit tablosunun C# karsiligi
public class UrunDepoKayit
{
    // Primary Key - benzersiz tamsayi (int)
    public int UrunID { get; set; }

    // Urun adi - metin (string)
    public string UrunAdi { get; set; } = string.Empty;

    // Stok miktari - tamsayi (int)
    public int StokMiktari { get; set; }

    // Bagli depo kimligi - tamsayi (int)
    public int DepoID { get; set; }

    // Sehir bilgisi - metin (string)
    public string Sehir { get; set; } = string.Empty;

    // Sevk miktari - tamsayi (int)
    public int SevkMiktari { get; set; }

    // Talep orani - ondalik (double)
    public double TalepOrani { get; set; }

    // Kayit zamani - tarih/saat (DateTime)
    public DateTime KayitTarihi { get; set; }

    // Kritik stok esigi - tamsayi (int)
    public int KritikStokSeviyesi { get; set; }

    // Birim fiyat - para (decimal)
    public decimal BirimFiyat { get; set; }

    // Para birimi kodu - metin (string)
    public string ParaBirimi { get; set; } = "TRY";

    // Aktif kayit mi - mantiksal (bool)
    public bool AktifMi { get; set; } = true;

    // Oncelik seviyesi - tek karakter/metin (string)
    public string OncelikSeviyesi { get; set; } = "H";

    // Ek aciklama - metin (string, istege bagli)
    public string? Aciklama { get; set; }
}
