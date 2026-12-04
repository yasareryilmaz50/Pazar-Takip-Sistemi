using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SDLC_Pazar_Takip_Sistemi.Presentation;

public static class UiTheme
{
	public static readonly Color ArkaPlan = Color.FromArgb(241, 245, 249);

	public static readonly Color BaslikRenk = Color.FromArgb(30, 58, 138);

	public static readonly Color Kart = Color.White;

	public static readonly Color Birincil = Color.FromArgb(37, 99, 235);

	public static readonly Color Basari = Color.FromArgb(22, 163, 74);

	public static readonly Color Tehlike = Color.FromArgb(220, 38, 38);

	public static readonly Color Ikincil = Color.FromArgb(71, 85, 105);

	public static readonly Color Kenar = Color.FromArgb(226, 232, 240);

	public static readonly Color MenuSecili = Color.FromArgb(59, 130, 246);

	public static readonly Font BaslikFont = new Font("Segoe UI", 14f, FontStyle.Bold);

	public static readonly Font AltBaslikFont = new Font("Segoe UI", 10f, FontStyle.Bold);

	public static readonly Font NormalFont = new Font("Segoe UI", 9.5f);

	private static Icon? _uygulamaIconu;

	public static Icon? UygulamaIconu
	{
		get
		{
			if (_uygulamaIconu != null)
			{
				return _uygulamaIconu;
			}
			try
			{
				string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "app.ico");
				if (File.Exists(text))
				{
					_uygulamaIconu = new Icon(text);
				}
			}
			catch
			{
			}
			return _uygulamaIconu;
		}
	}

	public static void FormuHazirla(Form form)
	{
		form.BackColor = ArkaPlan;
		form.Font = NormalFont;
		form.ForeColor = Color.FromArgb(15, 23, 42);
		if (UygulamaIconu != null)
		{
			form.Icon = UygulamaIconu;
		}
	}

	public static Panel KartPanel(int yukseklik = 0)
	{
		Panel panel = new Panel
		{
			BackColor = Kart,
			Padding = new Padding(16),
			Margin = new Padding(8)
		};
		if (yukseklik > 0)
		{
			panel.Height = yukseklik;
		}
		return panel;
	}

	public static void Menu(MenuStrip menu)
	{
		menu.BackColor = BaslikRenk;
		menu.ForeColor = Color.White;
		menu.Font = AltBaslikFont;
		foreach (ToolStripItem item in menu.Items)
		{
			AltMenuOge(item);
		}
	}

	private static void AltMenuOge(ToolStripItem item)
	{
		item.ForeColor = Color.White;
		if (!(item is ToolStripMenuItem toolStripMenuItem))
		{
			return;
		}
		foreach (ToolStripItem dropDownItem in toolStripMenuItem.DropDownItems)
		{
			AltMenuOge(dropDownItem);
		}
	}

	public static Button MenuButonu(string metin, int y)
	{
		Button button = new Button();
		button.Text = metin;
		button.Location = new Point(10, y);
		button.Size = new Size(200, 42);
		button.FlatStyle = FlatStyle.Flat;
		button.TextAlign = ContentAlignment.MiddleLeft;
		button.Padding = new Padding(12, 0, 0, 0);
		button.BackColor = Color.FromArgb(51, 65, 85);
		button.ForeColor = Color.White;
		button.Font = AltBaslikFont;
		button.Cursor = Cursors.Hand;
		button.FlatAppearance.BorderSize = 0;
		return button;
	}

	public static void MenuButonSecili(Button btn, bool secili)
	{
		btn.BackColor = (secili ? MenuSecili : Color.FromArgb(51, 65, 85));
		btn.ForeColor = Color.White;
	}

	public static void Grid(DataGridView grid)
	{
		grid.BackgroundColor = Kart;
		grid.BorderStyle = BorderStyle.None;
		grid.EnableHeadersVisualStyles = false;
		grid.ColumnHeadersDefaultCellStyle.BackColor = BaslikRenk;
		grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
		grid.ColumnHeadersDefaultCellStyle.Font = AltBaslikFont;
		grid.ColumnHeadersHeight = 36;
		grid.DefaultCellStyle.BackColor = Kart;
		grid.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
		grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(191, 219, 254);
		grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 41, 59);
		grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
		grid.RowTemplate.Height = 32;
		grid.GridColor = Kenar;
	}

	public static void MetinKutusu(TextBox tb)
	{
		tb.BorderStyle = BorderStyle.FixedSingle;
		tb.BackColor = Color.White;
		tb.Font = NormalFont;
	}

	public static void BirincilButon(Button btn)
	{
		btn.FlatStyle = FlatStyle.Flat;
		btn.FlatAppearance.BorderSize = 0;
		btn.BackColor = Birincil;
		btn.ForeColor = Color.White;
		btn.Font = AltBaslikFont;
		btn.Cursor = Cursors.Hand;
		btn.Height = 34;
	}

	public static void BasariButon(Button btn)
	{
		btn.FlatStyle = FlatStyle.Flat;
		btn.FlatAppearance.BorderSize = 0;
		btn.BackColor = Basari;
		btn.ForeColor = Color.White;
		btn.Font = AltBaslikFont;
		btn.Cursor = Cursors.Hand;
		btn.Height = 34;
	}

	public static void TehlikeButon(Button btn)
	{
		btn.FlatStyle = FlatStyle.Flat;
		btn.FlatAppearance.BorderSize = 0;
		btn.BackColor = Tehlike;
		btn.ForeColor = Color.White;
		btn.Font = AltBaslikFont;
		btn.Cursor = Cursors.Hand;
		btn.Height = 34;
	}

	public static void IkincilButon(Button btn)
	{
		btn.FlatStyle = FlatStyle.Flat;
		btn.FlatAppearance.BorderColor = Kenar;
		btn.BackColor = Color.White;
		btn.ForeColor = Ikincil;
		btn.Font = NormalFont;
		btn.Cursor = Cursors.Hand;
		btn.Height = 34;
	}

	public static Label Baslik(string metin)
	{
		return new Label
		{
			Text = metin,
			Font = BaslikFont,
			ForeColor = BaslikRenk,
			AutoSize = true
		};
	}
}
