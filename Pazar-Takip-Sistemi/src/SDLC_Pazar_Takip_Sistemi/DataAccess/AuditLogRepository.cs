using System;
using System.Collections.Generic;
using System.Data.SQLite;
using SDLC_Pazar_Takip_Sistemi.Entities;

namespace SDLC_Pazar_Takip_Sistemi.DataAccess;

public class AuditLogRepository
{
	public void LogEkle(string kullaniciAdi, string islemTipi, string aciklama)
	{
		using SQLiteConnection connection = DatabaseHelper.CreateConnection();
		using SQLiteCommand sQLiteCommand = new SQLiteCommand("INSERT INTO AuditLog (KullaniciAdi, IslemTipi, Aciklama, TarihSaat) VALUES (@k,@i,@a,@t)", connection);
		sQLiteCommand.Parameters.AddWithValue("@k", kullaniciAdi);
		sQLiteCommand.Parameters.AddWithValue("@i", islemTipi);
		sQLiteCommand.Parameters.AddWithValue("@a", aciklama);
		sQLiteCommand.Parameters.AddWithValue("@t", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
		sQLiteCommand.ExecuteNonQuery();
	}

	public List<AuditLog> SonKayitlariGetir(int adet = 50)
	{
		List<AuditLog> list = new List<AuditLog>();
		using SQLiteConnection connection = DatabaseHelper.CreateConnection();
		using SQLiteCommand sQLiteCommand = new SQLiteCommand("SELECT LogID, KullaniciAdi, IslemTipi, Aciklama, TarihSaat FROM AuditLog ORDER BY LogID DESC LIMIT @adet", connection);
		sQLiteCommand.Parameters.AddWithValue("@adet", adet);
		using SQLiteDataReader sQLiteDataReader = sQLiteCommand.ExecuteReader();
		while (sQLiteDataReader.Read())
		{
			list.Add(new AuditLog
			{
				LogID = sQLiteDataReader.GetInt32(0),
				KullaniciAdi = sQLiteDataReader.GetString(1),
				IslemTipi = sQLiteDataReader.GetString(2),
				Aciklama = sQLiteDataReader.GetString(3),
				TarihSaat = DateTime.Parse(sQLiteDataReader.GetString(4))
			});
		}
		return list;
	}
}
