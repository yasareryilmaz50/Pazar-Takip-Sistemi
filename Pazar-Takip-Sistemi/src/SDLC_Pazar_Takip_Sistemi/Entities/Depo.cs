using System;

namespace SDLC_Pazar_Takip_Sistemi.Entities;

public class Depo
{
	public int DepoID { get; set; }

	public string DepoAdi { get; set; } = string.Empty;

	public string Sehir { get; set; } = string.Empty;

	public double Kapasite { get; set; }

	public double MevcutDoluluk { get; set; }

	public decimal DepoDolulukOrani { get; set; }

	public bool AktifMi { get; set; }

	public DateTime KayitTarihi { get; set; }
}
