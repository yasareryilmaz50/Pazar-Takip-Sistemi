using System;
using System.Data.SQLite;
using System.IO;
using System.Text;

namespace SDLC_Pazar_Takip_Sistemi.DataAccess;

public static class DatabaseHelper
{
	private static string? _connectionString;

	public static string ConnectionString
	{
		get
		{
			if (_connectionString != null)
			{
				return _connectionString;
			}
			_connectionString = VeritabaniBaglanti.BaglantiDizesiAl();
			return _connectionString;
		}
	}

	public static void InitializeDatabase()
	{
		string text2 = VeritabaniBaglanti.VeritabaniDosyaYoluAl();
		if (File.Exists(text2) && !SemayaUygunMu(text2))
		{
			SQLiteConnection.ClearAllPools();
			try
			{
				File.Delete(text2);
			}
			catch
			{
			}
		}
		if (File.Exists(text2) && SemayaUygunMu(text2))
		{
			return;
		}
		string text3 = VeritabaniBaglanti.KurulumScriptYoluAl();
		if (!File.Exists(text3))
		{
			throw new FileNotFoundException("pazar_takip_init.sql bulunamadi.", text3);
		}
		if (File.Exists(text2))
		{
			SQLiteConnection.ClearAllPools();
			File.Delete(text2);
		}
		string sql = File.ReadAllText(text3, Encoding.UTF8);
		using SQLiteConnection sQLiteConnection = new SQLiteConnection(ConnectionString);
		sQLiteConnection.Open();
		using (SQLiteCommand sQLiteCommand = new SQLiteCommand("PRAGMA foreign_keys = ON;", sQLiteConnection))
		{
			sQLiteCommand.ExecuteNonQuery();
		}
		SqlScriptCalistir(sQLiteConnection, sql);
	}

	private static bool SemayaUygunMu(string dbPath)
	{
		try
		{
			using SQLiteConnection sQLiteConnection = new SQLiteConnection("Data Source=" + dbPath + ";Version=3;");
			sQLiteConnection.Open();
			using SQLiteCommand sQLiteCommand = new SQLiteCommand("SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='UrunDepoKayit';", sQLiteConnection);
			if (Convert.ToInt64(sQLiteCommand.ExecuteScalar()) == 0L)
			{
				return false;
			}
			bool flag = false;
			bool flag2 = false;
			using SQLiteCommand sQLiteCommand2 = new SQLiteCommand("PRAGMA table_info(UrunDepoKayit);", sQLiteConnection);
			using SQLiteDataReader sQLiteDataReader = sQLiteCommand2.ExecuteReader();
			while (sQLiteDataReader.Read())
			{
				string text = sQLiteDataReader.GetString(1);
				if (text.Equals("UrunID", StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
				}
				if (text.Equals("UrunDepoID", StringComparison.OrdinalIgnoreCase))
				{
					flag2 = true;
				}
			}
			return flag && !flag2;
		}
		catch
		{
			return false;
		}
	}

	private static void SqlScriptCalistir(SQLiteConnection conn, string sql)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string[] array = sql.Replace("\r\n", "\n").Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (text.Length != 0 && !text.StartsWith("--", StringComparison.Ordinal))
			{
				int num = text.IndexOf("--", StringComparison.Ordinal);
				if (num >= 0)
				{
					text = text.Substring(0, num).Trim();
				}
				if (text.Length != 0)
				{
					stringBuilder.Append(text).Append(' ');
				}
			}
		}
		array = stringBuilder.ToString().Split(';', StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].Trim();
			if (text2.Length != 0)
			{
				using SQLiteCommand sQLiteCommand = new SQLiteCommand(text2, conn);
				sQLiteCommand.ExecuteNonQuery();
			}
		}
	}

	public static SQLiteConnection CreateConnection()
	{
		SQLiteConnection sQLiteConnection = new SQLiteConnection(ConnectionString);
		sQLiteConnection.Open();
		return sQLiteConnection;
	}
}
