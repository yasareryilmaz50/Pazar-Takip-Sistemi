using System;
using System.Collections.Generic;
using System.Data.SQLite;
using SDLC_Pazar_Takip_Sistemi.Entities;

namespace SDLC_Pazar_Takip_Sistemi.DataAccess;

public class SevkiyatRepository
{
	public List<Sevkiyat> TumunuGetir(string? arama = null)
	{
		List<Sevkiyat> list = new List<Sevkiyat>();
		using SQLiteConnection connection = DatabaseHelper.CreateConnection();
		string text = "SELECT s.SevkiyatID, s.UrunID, s.HedefSehir, s.HedefMagaza, s.SevkMiktari, s.DurumKodu,\r\n                       s.PlanlananCikisTarihi, s.GercekCikisTarihi, s.TeslimTarihi, s.Aciklama, u.UrunAdi\r\n                       FROM Sevkiyat s LEFT JOIN UrunDepoKayit u ON s.UrunID = u.UrunID";
		if (!string.IsNullOrWhiteSpace(arama))
		{
			text += " WHERE s.HedefSehir LIKE @ara OR s.HedefMagaza LIKE @ara OR s.DurumKodu LIKE @ara";
		}
		text += " ORDER BY s.SevkiyatID DESC";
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

	public List<Sevkiyat> ListeleByUrun(int urunId)
	{
		List<Sevkiyat> list = new List<Sevkiyat>();
		using SQLiteConnection connection = DatabaseHelper.CreateConnection();
		using SQLiteCommand sQLiteCommand = new SQLiteCommand("SELECT s.SevkiyatID, s.UrunID, s.HedefSehir, s.HedefMagaza, s.SevkMiktari, s.DurumKodu,\r\n                       s.PlanlananCikisTarihi, s.GercekCikisTarihi, s.TeslimTarihi, s.Aciklama, u.UrunAdi\r\n                       FROM Sevkiyat s\r\n                       LEFT JOIN UrunDepoKayit u ON s.UrunID = u.UrunID\r\n                       WHERE s.UrunID=@id\r\n                       ORDER BY s.SevkiyatID DESC", connection);
		sQLiteCommand.Parameters.AddWithValue("@id", urunId);
		using SQLiteDataReader sQLiteDataReader = sQLiteCommand.ExecuteReader();
		while (sQLiteDataReader.Read())
		{
			list.Add(Map(sQLiteDataReader));
		}
		return list;
	}

	public void DurumGuncelle(int sevkiyatId, string durum)
	{
		using SQLiteConnection connection = DatabaseHelper.CreateConnection();
		using SQLiteCommand sQLiteCommand = new SQLiteCommand("UPDATE Sevkiyat SET DurumKodu=@durum WHERE SevkiyatID=@id", connection);
		sQLiteCommand.Parameters.AddWithValue("@durum", durum);
		sQLiteCommand.Parameters.AddWithValue("@id", sevkiyatId);
		sQLiteCommand.ExecuteNonQuery();
	}

	public int Ekle(Sevkiyat s)
	{
		using SQLiteConnection connection = DatabaseHelper.CreateConnection();
		using SQLiteCommand sQLiteCommand = new SQLiteCommand("INSERT INTO Sevkiyat (UrunID, HedefSehir, HedefMagaza, SevkMiktari, DurumKodu, PlanlananCikisTarihi, Aciklama)\r\n                       VALUES (@uid,@sehir,@magaza,@miktar,@durum,@plan,@acik); SELECT last_insert_rowid();", connection);
		sQLiteCommand.Parameters.AddWithValue("@uid", s.UrunID);
		sQLiteCommand.Parameters.AddWithValue("@sehir", s.HedefSehir);
		sQLiteCommand.Parameters.AddWithValue("@magaza", s.HedefMagaza);
		sQLiteCommand.Parameters.AddWithValue("@miktar", s.SevkMiktari);
		sQLiteCommand.Parameters.AddWithValue("@durum", s.DurumKodu);
		sQLiteCommand.Parameters.AddWithValue("@plan", s.PlanlananCikisTarihi.ToString("yyyy-MM-dd HH:mm:ss"));
		sQLiteCommand.Parameters.AddWithValue("@acik", ((object)s.Aciklama) ?? ((object)DBNull.Value));
		return Convert.ToInt32(sQLiteCommand.ExecuteScalar());
	}

	private static Sevkiyat Map(SQLiteDataReader r)
	{
		return new Sevkiyat
		{
			SevkiyatID = r.GetInt32(0),
			UrunID = r.GetInt32(1),
			HedefSehir = r.GetString(2),
			HedefMagaza = r.GetString(3),
			SevkMiktari = r.GetInt32(4),
			DurumKodu = r.GetString(5),
			PlanlananCikisTarihi = DateTime.Parse(r.GetString(6)),
			GercekCikisTarihi = (r.IsDBNull(7) ? ((DateTime?)null) : new DateTime?(DateTime.Parse(r.GetString(7)))),
			TeslimTarihi = (r.IsDBNull(8) ? ((DateTime?)null) : new DateTime?(DateTime.Parse(r.GetString(8)))),
			Aciklama = (r.IsDBNull(9) ? null : r.GetString(9)),
			UrunAdi = (r.IsDBNull(10) ? null : r.GetString(10))
		};
	}
}
