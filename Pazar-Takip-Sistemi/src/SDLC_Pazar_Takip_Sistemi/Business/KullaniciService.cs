using System.Collections.Generic;
using SDLC_Pazar_Takip_Sistemi.DataAccess;
using SDLC_Pazar_Takip_Sistemi.Entities;

namespace SDLC_Pazar_Takip_Sistemi.Business;

public class KullaniciService
{
	private readonly KullaniciRepository _repo = new KullaniciRepository();

	private readonly AuditLogRepository _audit = new AuditLogRepository();

	public List<Kullanici> Listele()
	{
		return _repo.TumunuGetir();
	}

	public (bool Basarili, string Mesaj) Ekle(Kullanici k)
	{
		if (!OturumBilgisi.AdminMi)
		{
			return (Basarili: false, Mesaj: "Bu islem sadece yonetici icindir.");
		}
		string text = Dogrula(k, sifreZorunlu: true);
		if (text != null)
		{
			return (Basarili: false, Mesaj: text);
		}
		if (_repo.KullaniciAdiVarMi(k.KullaniciAdi))
		{
			return (Basarili: false, Mesaj: "Bu kullanici adi zaten kayitli.");
		}
		_repo.Ekle(k);
		_audit.LogEkle(OturumBilgisi.KullaniciAdi, "Ekleme", $"Yeni kullanici eklendi: {k.KullaniciAdi} ({RolAdi(k.Rol)}).");
		return (Basarili: true, Mesaj: "Kullanici basariyla eklendi.");
	}

	public (bool Basarili, string Mesaj) SifreGuncelle(int kullaniciId, string yeniSifre)
	{
		if (!OturumBilgisi.AdminMi)
		{
			return (Basarili: false, Mesaj: "Bu islem sadece yonetici icindir.");
		}
		if (string.IsNullOrWhiteSpace(yeniSifre) || yeniSifre.Length < 3)
		{
			return (Basarili: false, Mesaj: "Sifre en az 3 karakter olmalidir.");
		}
		Kullanici kullanici = _repo.IdIleGetir(kullaniciId);
		if (kullanici == null)
		{
			return (Basarili: false, Mesaj: "Kullanici bulunamadi.");
		}
		_repo.SifreGuncelle(kullaniciId, yeniSifre.Trim());
		_audit.LogEkle(OturumBilgisi.KullaniciAdi, "Guncelleme", "Kullanici sifresi guncellendi: " + kullanici.KullaniciAdi + ".");
		return (Basarili: true, Mesaj: "Sifre guncellendi.");
	}

	public (bool Basarili, string Mesaj) AktiflikGuncelle(int kullaniciId, bool aktif)
	{
		if (!OturumBilgisi.AdminMi)
		{
			return (Basarili: false, Mesaj: "Bu islem sadece yonetici icindir.");
		}
		Kullanici kullanici = _repo.IdIleGetir(kullaniciId);
		if (kullanici == null)
		{
			return (Basarili: false, Mesaj: "Kullanici bulunamadi.");
		}
		if (kullanici.KullaniciAdi == OturumBilgisi.KullaniciAdi && !aktif)
		{
			return (Basarili: false, Mesaj: "Kendi hesabinizi pasif yapamazsiniz.");
		}
		_repo.AktiflikGuncelle(kullaniciId, aktif);
		_audit.LogEkle(OturumBilgisi.KullaniciAdi, "Guncelleme", $"Kullanici {(aktif ? "aktif" : "pasif")} yapildi: {kullanici.KullaniciAdi}.");
		return (Basarili: true, Mesaj: aktif ? "Kullanici aktif edildi." : "Kullanici pasif edildi.");
	}

	private static string? Dogrula(Kullanici k, bool sifreZorunlu)
	{
		if (string.IsNullOrWhiteSpace(k.KullaniciAdi))
		{
			return "Kullanici adi bos olamaz.";
		}
		if (k.KullaniciAdi.Length < 3)
		{
			return "Kullanici adi en az 3 karakter olmalidir.";
		}
		if (sifreZorunlu && (string.IsNullOrWhiteSpace(k.SifreHash) || k.SifreHash.Length < 3))
		{
			return "Sifre en az 3 karakter olmalidir.";
		}
		if (string.IsNullOrWhiteSpace(k.AdSoyad))
		{
			return "Ad soyad bos olamaz.";
		}
		if (k.Rol != "A" && k.Rol != "D" && k.Rol != "M")
		{
			return "Gecersiz rol secildi.";
		}
		return null;
	}

	public static string RolAdi(string rol)
	{
		if (!(rol == "A"))
		{
			if (rol == "D")
			{
				return "Depo Sorumlusu";
			}
			return "Magaza Yetkilisi";
		}
		return "Yonetici";
	}
}
