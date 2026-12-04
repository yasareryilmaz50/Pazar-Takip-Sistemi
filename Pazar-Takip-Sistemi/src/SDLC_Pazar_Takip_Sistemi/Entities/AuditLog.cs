using System;

namespace SDLC_Pazar_Takip_Sistemi.Entities;

public class AuditLog
{
	public int LogID { get; set; }

	public string KullaniciAdi { get; set; } = string.Empty;

	public string IslemTipi { get; set; } = string.Empty;

	public string Aciklama { get; set; } = string.Empty;

	public DateTime TarihSaat { get; set; }
}
