using System;

namespace SDLC_Pazar_Takip_Sistemi.Entities;

public class Kullanici
{
	public int KullaniciID { get; set; }

	public string KullaniciAdi { get; set; } = string.Empty;

	public string SifreHash { get; set; } = string.Empty;

	public string Rol { get; set; } = string.Empty;

	public string AdSoyad { get; set; } = string.Empty;

	public bool AktifMi { get; set; }

	public DateTime OlusturmaTarihi { get; set; }
}
