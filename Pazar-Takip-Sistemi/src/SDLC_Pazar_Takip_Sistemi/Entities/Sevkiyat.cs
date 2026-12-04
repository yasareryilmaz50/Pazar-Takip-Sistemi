using System;

namespace SDLC_Pazar_Takip_Sistemi.Entities;

public class Sevkiyat
{
	public int SevkiyatID { get; set; }

	public int UrunID { get; set; }

	public string HedefSehir { get; set; } = string.Empty;

	public string HedefMagaza { get; set; } = string.Empty;

	public int SevkMiktari { get; set; }

	public string DurumKodu { get; set; } = string.Empty;

	public DateTime PlanlananCikisTarihi { get; set; }

	public DateTime? GercekCikisTarihi { get; set; }

	public DateTime? TeslimTarihi { get; set; }

	public string? Aciklama { get; set; }

	public string? UrunAdi { get; set; }
}
