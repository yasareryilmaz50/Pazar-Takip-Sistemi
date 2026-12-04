using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using SDLC_Pazar_Takip_Sistemi.Entities;

namespace SDLC_Pazar_Takip_Sistemi.DataAccess;

public class DepoRepository
{
	public List<Depo> TumunuGetir()
	{
		List<Depo> list = new List<Depo>();
		using SQLiteConnection connection = DatabaseHelper.CreateConnection();
		using SQLiteCommand sQLiteCommand = new SQLiteCommand("SELECT DepoID, DepoAdi, Sehir, Kapasite, MevcutDoluluk, DepoDolulukOrani, AktifMi, KayitTarihi FROM Depo", connection);
		using SQLiteDataReader sQLiteDataReader = sQLiteCommand.ExecuteReader();
		while (sQLiteDataReader.Read())
		{
			list.Add(new Depo
			{
				DepoID = sQLiteDataReader.GetInt32(0),
				DepoAdi = sQLiteDataReader.GetString(1),
				Sehir = sQLiteDataReader.GetString(2),
				Kapasite = sQLiteDataReader.GetDouble(3),
				MevcutDoluluk = sQLiteDataReader.GetDouble(4),
				DepoDolulukOrani = sQLiteDataReader.GetDecimal(5),
				AktifMi = (sQLiteDataReader.GetInt32(6) == 1),
				KayitTarihi = DateTime.Parse(sQLiteDataReader.GetString(7))
			});
		}
		return list;
	}

	public List<DashboardVeri> DolulukAnaliziGetir()
	{
		return (from d in TumunuGetir()
			select new DashboardVeri
			{
				Etiket = d.DepoAdi,
				Deger = (double)d.DepoDolulukOrani
			}).ToList();
	}

	public bool DepoVarMi(int depoId)
	{
		using SQLiteConnection connection = DatabaseHelper.CreateConnection();
		using SQLiteCommand sQLiteCommand = new SQLiteCommand("SELECT COUNT(*) FROM Depo WHERE DepoID=@id", connection);
		sQLiteCommand.Parameters.AddWithValue("@id", depoId);
		return Convert.ToInt64(sQLiteCommand.ExecuteScalar()) > 0;
	}
}
