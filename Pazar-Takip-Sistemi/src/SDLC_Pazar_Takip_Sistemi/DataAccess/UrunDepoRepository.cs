using System;
using System.Collections.Generic;
using System.Data.SQLite;
using SDLC_Pazar_Takip_Sistemi.Entities;

namespace SDLC_Pazar_Takip_Sistemi.DataAccess;

public class UrunDepoRepository
{
	public List<UrunDepoKayit> TumunuGetir(string? arama = null)
	{
		List<UrunDepoKayit> list = new List<UrunDepoKayit>();
		using SQLiteConnection connection = DatabaseHelper.CreateConnection();
		string text = "SELECT UrunID, UrunAdi, StokMiktari, DepoID, Sehir, SevkMiktari,\r\n                       TalepOrani, KayitTarihi, KritikStokSeviyesi, BirimFiyat, ParaBirimi, AktifMi, OncelikSeviyesi, Aciklama\r\n                       FROM UrunDepoKayit";
		if (!string.IsNullOrWhiteSpace(arama))
		{
			text += " WHERE UrunAdi LIKE @ara OR Sehir LIKE @ara OR CAST(UrunID AS TEXT) LIKE @ara";
		}
		text += " ORDER BY UrunID";
		using SQLiteCommand sQLiteCommand = new SQLiteCommand(text, connection);
		if (!string.IsNullOrWhiteSpace(arama))
		{
			sQLiteCommand.Parameters.AddWithValue("@ara", "%" + arama + "%");
		}
		using SQLiteDataReader sQLiteDataReader = sQLiteCommand.ExecuteReader();
		while (sQLiteDataReader.Read())
		{
			list.Add(Map(sQLiteDataReader));
		}
		return list;
	}

	public UrunDepoKayit? IdIleGetir(int urunId)
	{
		using SQLiteConnection connection = DatabaseHelper.CreateConnection();
		using SQLiteCommand sQLiteCommand = new SQLiteCommand("SELECT UrunID, UrunAdi, StokMiktari, DepoID, Sehir, SevkMiktari,\r\n                       TalepOrani, KayitTarihi, KritikStokSeviyesi, BirimFiyat, ParaBirimi, AktifMi, OncelikSeviyesi, Aciklama\r\n                       FROM UrunDepoKayit WHERE UrunID=@id", connection);
		sQLiteCommand.Parameters.AddWithValue("@id", urunId);
		using SQLiteDataReader sQLiteDataReader = sQLiteCommand.ExecuteReader();
		return sQLiteDataReader.Read() ? Map(sQLiteDataReader) : null;
	}

	public int Ekle(UrunDepoKayit k)
	{
		using SQLiteConnection connection = DatabaseHelper.CreateConnection();
		using SQLiteCommand sQLiteCommand = new SQLiteCommand("INSERT INTO UrunDepoKayit (UrunID, UrunAdi, StokMiktari, DepoID, Sehir, SevkMiktari, TalepOrani,\r\n                       KayitTarihi, KritikStokSeviyesi, BirimFiyat, ParaBirimi, AktifMi, OncelikSeviyesi, Aciklama)\r\n                       VALUES (@UrunID,@UrunAdi,@Stok,@Depo,@Sehir,@Sevk,@Talep,@Kayit,@Kritik,@Fiyat,@Para,@Aktif,@Onc,@Acik);", connection);
		Bind(sQLiteCommand, k);
		sQLiteCommand.ExecuteNonQuery();
		return k.UrunID;
	}

	public void Guncelle(UrunDepoKayit k)
	{
		using SQLiteConnection connection = DatabaseHelper.CreateConnection();
		using SQLiteCommand sQLiteCommand = new SQLiteCommand("UPDATE UrunDepoKayit SET UrunAdi=@UrunAdi, StokMiktari=@Stok, DepoID=@Depo,\r\n                       Sehir=@Sehir, SevkMiktari=@Sevk, TalepOrani=@Talep, KayitTarihi=@Kayit, KritikStokSeviyesi=@Kritik,\r\n                       BirimFiyat=@Fiyat, ParaBirimi=@Para, AktifMi=@Aktif, OncelikSeviyesi=@Onc, Aciklama=@Acik\r\n                       WHERE UrunID=@UrunID", connection);
		Bind(sQLiteCommand, k);
		sQLiteCommand.ExecuteNonQuery();
	}

	public void Sil(int urunId)
	{
		using SQLiteConnection connection = DatabaseHelper.CreateConnection();
		using SQLiteCommand sQLiteCommand = new SQLiteCommand("DELETE FROM UrunDepoKayit WHERE UrunID=@id", connection);
		sQLiteCommand.Parameters.AddWithValue("@id", urunId);
		sQLiteCommand.ExecuteNonQuery();
	}

	public bool UrunIdVarMi(int urunId)
	{
		using SQLiteConnection connection = DatabaseHelper.CreateConnection();
		using SQLiteCommand sQLiteCommand = new SQLiteCommand("SELECT COUNT(*) FROM UrunDepoKayit WHERE UrunID=@id", connection);
		sQLiteCommand.Parameters.AddWithValue("@id", urunId);
		return Convert.ToInt64(sQLiteCommand.ExecuteScalar()) > 0;
	}

	public int SonrakiOnerilenUrunId()
	{
		using SQLiteConnection connection = DatabaseHelper.CreateConnection();
		using SQLiteCommand sQLiteCommand = new SQLiteCommand("SELECT IFNULL(MAX(UrunID), 1000) + 1 FROM UrunDepoKayit", connection);
		return Convert.ToInt32(sQLiteCommand.ExecuteScalar());
	}

	public List<DashboardVeri> TalepAnaliziGetir()
	{
		List<DashboardVeri> list = new List<DashboardVeri>();
		using SQLiteConnection connection = DatabaseHelper.CreateConnection();
		using SQLiteCommand sQLiteCommand = new SQLiteCommand("SELECT UrunAdi, TalepOrani FROM UrunDepoKayit ORDER BY TalepOrani DESC LIMIT 5", connection);
		using SQLiteDataReader sQLiteDataReader = sQLiteCommand.ExecuteReader();
		while (sQLiteDataReader.Read())
		{
			list.Add(new DashboardVeri
			{
				Etiket = sQLiteDataReader.GetString(0),
				Deger = sQLiteDataReader.GetDouble(1) * 100.0
			});
		}
		return list;
	}

	private static void Bind(SQLiteCommand cmd, UrunDepoKayit k)
	{
		cmd.Parameters.AddWithValue("@UrunID", k.UrunID);
		cmd.Parameters.AddWithValue("@UrunAdi", k.UrunAdi);
		cmd.Parameters.AddWithValue("@Stok", k.StokMiktari);
		cmd.Parameters.AddWithValue("@Depo", k.DepoID);
		cmd.Parameters.AddWithValue("@Sehir", k.Sehir);
		cmd.Parameters.AddWithValue("@Sevk", k.SevkMiktari);
		cmd.Parameters.AddWithValue("@Talep", k.TalepOrani);
		cmd.Parameters.AddWithValue("@Kayit", k.KayitTarihi.ToString("yyyy-MM-dd HH:mm:ss"));
		cmd.Parameters.AddWithValue("@Kritik", k.KritikStokSeviyesi);
		cmd.Parameters.AddWithValue("@Fiyat", k.BirimFiyat);
		cmd.Parameters.AddWithValue("@Para", k.ParaBirimi);
		cmd.Parameters.AddWithValue("@Aktif", k.AktifMi ? 1 : 0);
		cmd.Parameters.AddWithValue("@Onc", k.OncelikSeviyesi);
		cmd.Parameters.AddWithValue("@Acik", ((object)k.Aciklama) ?? ((object)DBNull.Value));
	}

	private static UrunDepoKayit Map(SQLiteDataReader r)
	{
		return new UrunDepoKayit
		{
			UrunID = r.GetInt32(0),
			UrunAdi = r.GetString(1),
			StokMiktari = r.GetInt32(2),
			DepoID = r.GetInt32(3),
			Sehir = r.GetString(4),
			SevkMiktari = r.GetInt32(5),
			TalepOrani = r.GetDouble(6),
			KayitTarihi = DateTime.Parse(r.GetString(7)),
			KritikStokSeviyesi = r.GetInt32(8),
			BirimFiyat = r.GetDecimal(9),
			ParaBirimi = r.GetString(10),
			AktifMi = (r.GetInt32(11) == 1),
			OncelikSeviyesi = r.GetString(12),
			Aciklama = (r.IsDBNull(13) ? null : r.GetString(13))
		};
	}
}
