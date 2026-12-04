using System.Collections.Generic;
using System.Data.SQLite;
using SDLC_Pazar_Takip_Sistemi.DataAccess;
using SDLC_Pazar_Takip_Sistemi.Entities;

namespace SDLC_Pazar_Takip_Sistemi.Business;

public class UrunDepoService
{
	private readonly UrunDepoRepository _repo = new UrunDepoRepository();

	private readonly DepoRepository _depoRepo = new DepoRepository();

	private readonly AuditLogRepository _audit = new AuditLogRepository();

	public List<UrunDepoKayit> Listele(string? arama = null)
	{
		return _repo.TumunuGetir(arama);
	}

	public UrunDepoKayit? Getir(int id)
	{
		return _repo.IdIleGetir(id);
	}

	public List<DashboardVeri> TalepAnalizi()
	{
		return _repo.TalepAnaliziGetir();
	}

	public int SonrakiUrunIdOner()
	{
		return _repo.SonrakiOnerilenUrunId();
	}

	public (bool Basarili, string Mesaj) Ekle(UrunDepoKayit k)
	{
		string text = Dogrula(k, yeniKayit: true);
		if (text != null)
		{
			return (Basarili: false, Mesaj: text);
		}
		if (_repo.UrunIdVarMi(k.UrunID))
		{
			return (Basarili: false, Mesaj: "Bu Urun ID zaten kayitli. Farkli bir ID girin.");
		}
		if (!_depoRepo.DepoVarMi(k.DepoID))
		{
			return (Basarili: false, Mesaj: "Gecersiz Depo ID. Kayitli bir depo secin.");
		}
		try
		{
			int value = _repo.Ekle(k);
			_audit.LogEkle(OturumBilgisi.KullaniciAdi, "Ekleme", $"Urun kaydi eklendi (ID:{value}, Urun:{k.UrunAdi}).");
			return (Basarili: true, Mesaj: "Kayit basariyla eklendi.");
		}
		catch (SQLiteException ex)
		{
			return (Basarili: false, Mesaj: "Veritabani hatasi: " + SQLiteHataMesaji(ex));
		}
	}

	public (bool Basarili, string Mesaj) Guncelle(UrunDepoKayit k)
	{
		string text = Dogrula(k, yeniKayit: false);
		if (text != null)
		{
			return (Basarili: false, Mesaj: text);
		}
		if (_repo.IdIleGetir(k.UrunID) == null)
		{
			return (Basarili: false, Mesaj: "Guncellenecek kayit bulunamadi.");
		}
		if (!_depoRepo.DepoVarMi(k.DepoID))
		{
			return (Basarili: false, Mesaj: "Gecersiz Depo ID. Kayitli bir depo secin.");
		}
		try
		{
			_repo.Guncelle(k);
			_audit.LogEkle(OturumBilgisi.KullaniciAdi, "Guncelleme", $"Urun kaydi guncellendi (PK:{k.UrunID}, Urun:{k.UrunAdi}).");
			return (Basarili: true, Mesaj: "Kayit basariyla guncellendi.");
		}
		catch (SQLiteException ex)
		{
			return (Basarili: false, Mesaj: "Veritabani hatasi: " + SQLiteHataMesaji(ex));
		}
	}

	public (bool Basarili, string Mesaj) Sil(int urunId)
	{
		try
		{
			UrunDepoKayit urunDepoKayit = _repo.IdIleGetir(urunId);
			if (urunDepoKayit == null)
			{
				return (Basarili: false, Mesaj: "Silinecek kayit bulunamadi.");
			}
			_repo.Sil(urunId);
			_audit.LogEkle(OturumBilgisi.KullaniciAdi, "Silme", $"Urun kaydi silindi (PK:{urunId}, Urun:{urunDepoKayit.UrunAdi}).");
			return (Basarili: true, Mesaj: "Kayit silindi.");
		}
		catch (SQLiteException ex)
		{
			return (Basarili: false, Mesaj: "Silme basarisiz: Bu urune bagli sevkiyat kaydi olabilir. " + SQLiteHataMesaji(ex));
		}
	}

	private static string? Dogrula(UrunDepoKayit k, bool yeniKayit)
	{
		if (k.UrunID <= 0)
		{
			return "Urun ID gecerli olmalidir (ornek: 1013).";
		}
		if (string.IsNullOrWhiteSpace(k.UrunAdi))
		{
			return "Urun adi bos olamaz.";
		}
		if (k.StokMiktari < 0)
		{
			return "Stok miktari negatif olamaz.";
		}
		if (k.DepoID <= 0)
		{
			return "Depo ID secilmelidir.";
		}
		if (string.IsNullOrWhiteSpace(k.Sehir))
		{
			return "Sehir bos olamaz.";
		}
		if (k.TalepOrani < 0.0 || k.TalepOrani > 1.0)
		{
			return "Talep orani 0 ile 1 arasinda olmalidir.";
		}
		if (k.SevkMiktari < 0)
		{
			return "Sevk miktari negatif olamaz.";
		}
		if (k.BirimFiyat < 0m)
		{
			return "Birim fiyat negatif olamaz.";
		}
		return null;
	}

	private static string SQLiteHataMesaji(SQLiteException ex)
	{
		if (ex.ResultCode == SQLiteErrorCode.Constraint)
		{
			return "Kayit kurallarina uygun degil (tekrar eden ID veya gecersiz depo).";
		}
		return ex.Message;
	}
}
