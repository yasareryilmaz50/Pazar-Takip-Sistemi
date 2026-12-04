using System;
using System.Collections.Generic;
using System.Data.SQLite;
using SDLC_Pazar_Takip_Sistemi.Entities;

namespace SDLC_Pazar_Takip_Sistemi.DataAccess;

public class KullaniciRepository
{
	/// <summary>
	/// Kullanıcı adına göre kayıt getirir (giriş doğrulaması için).
	/// </summary>
	public Kullanici? KullaniciAdiIleGetir(string kullaniciAdi)
	{
		using SQLiteConnection connection = DatabaseHelper.CreateConnection();
		using SQLiteCommand cmd = new SQLiteCommand(
			"SELECT KullaniciID, KullaniciAdi, SifreHash, Rol, AdSoyad, AktifMi, OlusturmaTarihi " +
			"FROM Kullanici WHERE KullaniciAdi=@ad", connection);
		cmd.Parameters.AddWithValue("@ad", kullaniciAdi);
		using SQLiteDataReader reader = cmd.ExecuteReader();
		return reader.Read() ? Map(reader) : null;
	}

	public List<Kullanici> TumunuGetir()
	{
		List<Kullanici> list = new List<Kullanici>();
		using SQLiteConnection connection = DatabaseHelper.CreateConnection();
		using SQLiteCommand sQLiteCommand = new SQLiteCommand("SELECT KullaniciID, KullaniciAdi, SifreHash, Rol, AdSoyad, AktifMi, OlusturmaTarihi FROM Kullanici ORDER BY KullaniciID", connection);
		using SQLiteDataReader sQLiteDataReader = sQLiteCommand.ExecuteReader();
		while (sQLiteDataReader.Read())
		{
			list.Add(Map(sQLiteDataReader));
		}
		return list;
	}

	public Kullanici? IdIleGetir(int id)
	{
		using SQLiteConnection connection = DatabaseHelper.CreateConnection();
		using SQLiteCommand sQLiteCommand = new SQLiteCommand("SELECT KullaniciID, KullaniciAdi, SifreHash, Rol, AdSoyad, AktifMi, OlusturmaTarihi FROM Kullanici WHERE KullaniciID=@id", connection);
		sQLiteCommand.Parameters.AddWithValue("@id", id);
		using SQLiteDataReader sQLiteDataReader = sQLiteCommand.ExecuteReader();
		return sQLiteDataReader.Read() ? Map(sQLiteDataReader) : null;
	}

	public bool KullaniciAdiVarMi(string kullaniciAdi)
	{
		using SQLiteConnection connection = DatabaseHelper.CreateConnection();
		using SQLiteCommand sQLiteCommand = new SQLiteCommand("SELECT COUNT(*) FROM Kullanici WHERE LOWER(KullaniciAdi)=LOWER(@ad)", connection);
		sQLiteCommand.Parameters.AddWithValue("@ad", kullaniciAdi.Trim());
		return Convert.ToInt64(sQLiteCommand.ExecuteScalar()) > 0;
	}

	public void Ekle(Kullanici k)
	{
		using SQLiteConnection connection = DatabaseHelper.CreateConnection();
		using SQLiteCommand sQLiteCommand = new SQLiteCommand("INSERT INTO Kullanici (KullaniciAdi, SifreHash, Rol, AdSoyad, AktifMi, OlusturmaTarihi)\r\n                       VALUES (@ad, @sifre, @rol, @adsoyad, @aktif, @tarih)", connection);
		sQLiteCommand.Parameters.AddWithValue("@ad", k.KullaniciAdi.Trim());
		sQLiteCommand.Parameters.AddWithValue("@sifre", k.SifreHash);
		sQLiteCommand.Parameters.AddWithValue("@rol", k.Rol);
		sQLiteCommand.Parameters.AddWithValue("@adsoyad", k.AdSoyad.Trim());
		sQLiteCommand.Parameters.AddWithValue("@aktif", k.AktifMi ? 1 : 0);
		sQLiteCommand.Parameters.AddWithValue("@tarih", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
		sQLiteCommand.ExecuteNonQuery();
	}

	public void SifreGuncelle(int kullaniciId, string yeniSifre)
	{
		using SQLiteConnection connection = DatabaseHelper.CreateConnection();
		using SQLiteCommand sQLiteCommand = new SQLiteCommand("UPDATE Kullanici SET SifreHash=@sifre WHERE KullaniciID=@id", connection);
		sQLiteCommand.Parameters.AddWithValue("@sifre", yeniSifre);
		sQLiteCommand.Parameters.AddWithValue("@id", kullaniciId);
		sQLiteCommand.ExecuteNonQuery();
	}

	public void AktiflikGuncelle(int kullaniciId, bool aktif)
	{
		using SQLiteConnection connection = DatabaseHelper.CreateConnection();
		using SQLiteCommand sQLiteCommand = new SQLiteCommand("UPDATE Kullanici SET AktifMi=@aktif WHERE KullaniciID=@id", connection);
		sQLiteCommand.Parameters.AddWithValue("@aktif", aktif ? 1 : 0);
		sQLiteCommand.Parameters.AddWithValue("@id", kullaniciId);
		sQLiteCommand.ExecuteNonQuery();
	}

	private static Kullanici Map(SQLiteDataReader reader)
	{
		return new Kullanici
		{
			KullaniciID = reader.GetInt32(0),
			KullaniciAdi = reader.GetString(1),
			SifreHash = reader.GetString(2),
			Rol = reader.GetString(3),
			AdSoyad = reader.GetString(4),
			AktifMi = (reader.GetInt32(5) == 1),
			OlusturmaTarihi = DateTime.Parse(reader.GetString(6))
		};
	}
}
