using System.Collections.Generic;
using SDLC_Pazar_Takip_Sistemi.DataAccess;
using SDLC_Pazar_Takip_Sistemi.Entities;

namespace SDLC_Pazar_Takip_Sistemi.Business;

public class SevkiyatService
{
	private readonly SevkiyatRepository _repo = new SevkiyatRepository();

	private readonly AuditLogRepository _audit = new AuditLogRepository();

	public List<Sevkiyat> Listele(string? arama = null)
	{
		return _repo.TumunuGetir(arama);
	}

	public List<Sevkiyat> ListeleByUrun(int urunId)
	{
		return _repo.ListeleByUrun(urunId);
	}

	public (bool Basarili, string Mesaj) TalepEt(Sevkiyat s)
	{
		if (!OturumBilgisi.SevkiyatTalepYetkisiVar)
		{
			return (Basarili: false, Mesaj: "Sevkiyat talep yetkiniz yok.");
		}
		string text = Dogrula(s);
		if (text != null)
		{
			return (Basarili: false, Mesaj: text);
		}
		s.DurumKodu = "Talep Edildi";
		int value = _repo.Ekle(s);
		_audit.LogEkle(OturumBilgisi.KullaniciAdi, "Ekleme", $"Sevkiyat talebi olusturuldu (#{value}, {s.HedefMagaza}, {s.SevkMiktari} adet).");
		return (Basarili: true, Mesaj: "Sevkiyat talebiniz depoya iletildi.");
	}

	public (bool Basarili, string Mesaj) Olustur(Sevkiyat s)
	{
		if (!OturumBilgisi.SevkiyatOlusturmaYetkisiVar)
		{
			return (Basarili: false, Mesaj: "Sevkiyat olusturma yetkiniz yok.");
		}
		string text = Dogrula(s);
		if (text != null)
		{
			return (Basarili: false, Mesaj: text);
		}
		s.DurumKodu = "Beklemede";
		int value = _repo.Ekle(s);
		_audit.LogEkle(OturumBilgisi.KullaniciAdi, "Ekleme", $"Sevkiyat olusturuldu (#{value}, {s.HedefSehir}/{s.HedefMagaza}).");
		return (Basarili: true, Mesaj: "Sevkiyat basariyla olusturuldu.");
	}

	public (bool Basarili, string Mesaj) DurumGuncelle(int sevkiyatId, string durum)
	{
		if (!OturumBilgisi.SevkiyatDurumGuncellemeYetkisiVar)
		{
			return (Basarili: false, Mesaj: "Durum guncelleme yetkiniz yok.");
		}
		if (string.IsNullOrWhiteSpace(durum))
		{
			return (Basarili: false, Mesaj: "Durum secilmelidir.");
		}
		_repo.DurumGuncelle(sevkiyatId, durum);
		_audit.LogEkle(OturumBilgisi.KullaniciAdi, "Guncelleme", $"Sevkiyat #{sevkiyatId} durumu '{durum}' olarak guncellendi.");
		return (Basarili: true, Mesaj: "Durum guncellendi.");
	}

	private static string? Dogrula(Sevkiyat s)
	{
		if (s.UrunID <= 0)
		{
			return "Urun secilmelidir.";
		}
		if (string.IsNullOrWhiteSpace(s.HedefSehir))
		{
			return "Hedef sehir bos olamaz.";
		}
		if (string.IsNullOrWhiteSpace(s.HedefMagaza))
		{
			return "Hedef magaza bos olamaz.";
		}
		if (s.SevkMiktari <= 0)
		{
			return "Sevk miktari sifirdan buyuk olmalidir.";
		}
		return null;
	}
}
