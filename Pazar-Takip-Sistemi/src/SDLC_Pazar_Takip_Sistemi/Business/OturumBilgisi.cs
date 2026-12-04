namespace SDLC_Pazar_Takip_Sistemi.Business;

public static class OturumBilgisi
{
	public static string KullaniciAdi { get; set; } = string.Empty;

	public static string Rol { get; set; } = string.Empty;

	public static string AdSoyad { get; set; } = string.Empty;

	public static bool AdminMi => Rol == "A";

	public static bool DepoSorumlusuMu => Rol == "D";

	public static bool MagazaYetkilisiMi => Rol == "M";

	public static bool UrunEklemeGuncellemeYetkisiVar
	{
		get
		{
			if (!AdminMi && !DepoSorumlusuMu)
			{
				return MagazaYetkilisiMi;
			}
			return true;
		}
	}

	public static bool UrunSilmeYetkisiVar
	{
		get
		{
			if (!AdminMi && !DepoSorumlusuMu)
			{
				return MagazaYetkilisiMi;
			}
			return true;
		}
	}

	public static bool EklemeGuncellemeYetkisiVar => UrunEklemeGuncellemeYetkisiVar;

	public static bool SilmeYetkisiVar => UrunSilmeYetkisiVar;

	public static bool SevkiyatTalepYetkisiVar
	{
		get
		{
			if (!AdminMi)
			{
				return MagazaYetkilisiMi;
			}
			return true;
		}
	}

	public static bool SevkiyatOlusturmaYetkisiVar
	{
		get
		{
			if (!AdminMi)
			{
				return DepoSorumlusuMu;
			}
			return true;
		}
	}

	public static bool SevkiyatDurumGuncellemeYetkisiVar
	{
		get
		{
			if (!AdminMi)
			{
				return DepoSorumlusuMu;
			}
			return true;
		}
	}
}
