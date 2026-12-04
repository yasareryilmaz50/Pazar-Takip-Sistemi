using SDLC_Pazar_Takip_Sistemi.DataAccess;
using SDLC_Pazar_Takip_Sistemi.Entities;

namespace SDLC_Pazar_Takip_Sistemi.Business;

public class AuthService
{
	private readonly KullaniciRepository _repo = new KullaniciRepository();
	private readonly AuditLogRepository _audit = new AuditLogRepository();

	/// <summary>
	/// Giriş doğrular; başarı/hata durumunda açıklayıcı mesaj döner.
	/// </summary>
	public (bool Basarili, string Mesaj) GirisYap(string kullaniciAdi, string sifre, string rol)
	{
		if (string.IsNullOrWhiteSpace(kullaniciAdi))
			return (false, "Kullanıcı adı boş bırakılamaz.");

		if (string.IsNullOrEmpty(sifre))
			return (false, "Şifre boş bırakılamaz.");

		Kullanici? kullanici = _repo.KullaniciAdiIleGetir(kullaniciAdi.Trim());
		if (kullanici == null)
			return (false, "Kullanıcı adı hatalı. Böyle bir kullanıcı bulunamadı.");

		if (!kullanici.AktifMi)
			return (false, "Bu kullanıcı hesabı pasif. Yöneticinize başvurun.");

		if (!string.Equals(kullanici.SifreHash, sifre, StringComparison.Ordinal))
			return (false, "Şifre hatalı. Lütfen şifrenizi kontrol edin.");

		if (!string.Equals(kullanici.Rol, rol, StringComparison.OrdinalIgnoreCase))
			return (false, $"Rol hatalı. Bu kullanıcı için doğru rol: {RolAdi(kullanici.Rol)}");

		OturumBilgisi.KullaniciAdi = kullanici.KullaniciAdi;
		OturumBilgisi.Rol = kullanici.Rol;
		OturumBilgisi.AdSoyad = kullanici.AdSoyad;
		_audit.LogEkle(kullanici.KullaniciAdi, "Giriş", kullanici.AdSoyad + " sisteme giriş yaptı.");
		return (true, $"Giriş başarılı! Hoş geldiniz, {kullanici.AdSoyad}.");
	}

	private static string RolAdi(string rol) => rol switch
	{
		"A" => "Yönetici (Admin)",
		"D" => "Depo Sorumlusu",
		"M" => "Mağaza Yetkilisi",
		_ => rol
	};
}
