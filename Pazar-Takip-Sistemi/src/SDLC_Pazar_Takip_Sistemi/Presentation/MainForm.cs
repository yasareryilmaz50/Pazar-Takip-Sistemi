using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using SDLC_Pazar_Takip_Sistemi.Business;
using SDLC_Pazar_Takip_Sistemi.Entities;
using SDLC_Pazar_Takip_Sistemi.Helpers;

namespace SDLC_Pazar_Takip_Sistemi.Presentation;

public class MainForm : Form
{
	private readonly string _rol;

	private readonly UrunDepoService _urunSvc = new UrunDepoService();

	private readonly DepoService _depoSvc = new DepoService();

	private readonly SevkiyatService _sevkiyatSvc = new SevkiyatService();

	private readonly AuditLogService _auditSvc = new AuditLogService();

	private readonly KullaniciService _kullaniciSvc = new KullaniciService();

	private Panel pnlIcerik;

	private Panel pnlAnaSayfa;

	private Panel pnlUrun;

	private Panel pnlSevkiyat;

	private Panel pnlAudit;

	private Panel pnlKullanici;

	private Button btnMenuAna;

	private Button btnMenuUrun;

	private Button btnMenuSevkiyat;

	private Button btnMenuAudit;

	private Button btnMenuKullanici;

	private DataGridView dgvUrun;

	private DataGridView dgvSevkiyat;

	private DataGridView dgvAudit;

	private TextBox txtArama;

	private Chart chartDoluluk;

	private Chart chartTalep;

	private NumericUpDown numUrunId;

	private NumericUpDown numStok;

	private NumericUpDown numDepo;

	private NumericUpDown numSevk;

	private NumericUpDown numKritik;

	private TextBox txtUrunAdi;

	private TextBox txtSehir;

	private TextBox txtAciklama;

	private TextBox txtPara;

	private NumericUpDown numTalep;

	private NumericUpDown numFiyat;

	private ComboBox cmbOncelik;

	private CheckBox chkAktif;

	private DateTimePicker dtpKayit;

	private Label lblSeciliPk;

	private RichTextBox _rtbUrunDetay = null!;

	private Button btnEkle;

	private Button btnGuncelle;

	private Button btnSil;

	private Button btnRapor;

	private Button btnTemizle;

	private DataGridView dgvKullanici;

	private TextBox txtKulAdi;

	private TextBox txtKulSifre;

	private TextBox txtKulAdSoyad;

	private TextBox txtKulYeniSifre;

	private ComboBox cmbKulRol;

	private Label lblSeciliKul;

	private Button btnKulEkle;

	private Button btnKulSifre;

	private Button btnKulAktif;

	private Button btnKulTemizle;

	private ComboBox cmbSevUrun;

	private ComboBox cmbSevDurum;

	private TextBox txtSevSehir;

	private TextBox txtSevMagaza;

	private TextBox txtSevAciklama;

	private NumericUpDown numSevMiktar;

	private DateTimePicker dtpSevPlan;

	private Button btnSevTalep;

	private Button btnSevOlustur;

	private Button btnSevDurum;

	private Button btnSevYenile;

	private Button btnSevTemizle;

	public MainForm(string kullaniciAdi, string rol)
	{
		_rol = rol;
		Text = $"Pazar Depo Takip - {OturumBilgisi.AdSoyad} ({RolAdi()})";
		base.WindowState = FormWindowState.Maximized;
		MinimumSize = new Size(1100, 720);
		base.StartPosition = FormStartPosition.CenterScreen;
		UiTheme.FormuHazirla(this);
		Panel panel = new Panel
		{
			Dock = DockStyle.Top,
			Height = 56,
			BackColor = UiTheme.BaslikRenk
		};
		panel.Controls.Add(new Label
		{
			Text = "  Pazar Depo ve Dagitim Takip  |  " + OturumBilgisi.AdSoyad + "  |  " + RolAdi(),
			Dock = DockStyle.Fill,
			ForeColor = Color.White,
			Font = UiTheme.AltBaslikFont,
			TextAlign = ContentAlignment.MiddleLeft
		});
		MenuStrip menuStrip = new MenuStrip();
		ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem("Dosya");
		ToolStripMenuItem toolStripMenuItem2 = new ToolStripMenuItem("Hakkinda");
		toolStripMenuItem2.Click += delegate
		{
			new AboutForm().ShowDialog(this);
		};
		ToolStripMenuItem toolStripMenuItem3 = new ToolStripMenuItem("Cikis");
		toolStripMenuItem3.Click += delegate
		{
			Close();
		};
		ToolStripMenuItem menuCrud = new ToolStripMenuItem("SDLC Urun CRUD");
		menuCrud.Click += delegate
		{
			using UrunYonetimForm frm = new UrunYonetimForm();
			frm.ShowDialog(this);
		};
		toolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[4]
		{
			menuCrud,
			toolStripMenuItem2,
			new ToolStripSeparator(),
			toolStripMenuItem3
		});
		menuStrip.Items.Add(toolStripMenuItem);
		base.MainMenuStrip = menuStrip;
		UiTheme.Menu(menuStrip);
		Panel panel2 = new Panel
		{
			Dock = DockStyle.Left,
			Width = 220,
			BackColor = Color.FromArgb(30, 41, 59),
			Padding = new Padding(0, 12, 0, 0)
		};
		Label label = new Label
		{
			Text = "  MENU",
			ForeColor = Color.FromArgb(148, 163, 184),
			Font = UiTheme.AltBaslikFont,
			Location = new Point(10, 8),
			AutoSize = true
		};
		btnMenuAna = UiTheme.MenuButonu("Ana Sayfa", 45);
		btnMenuUrun = UiTheme.MenuButonu("Urun / Depo", 95);
		btnMenuSevkiyat = UiTheme.MenuButonu("Sevkiyat Takibi", 145);
		btnMenuAudit = UiTheme.MenuButonu("Islem Gunlugu", 195);
		btnMenuKullanici = UiTheme.MenuButonu("Kullanici Yonetimi", 245);
		btnMenuAna.Click += delegate
		{
			SayfaGoster("ana");
		};
		btnMenuUrun.Click += delegate
		{
			SayfaGoster("urun");
		};
		btnMenuSevkiyat.Click += delegate
		{
			SayfaGoster("sevkiyat");
		};
		btnMenuAudit.Click += delegate
		{
			SayfaGoster("audit");
		};
		btnMenuKullanici.Click += delegate
		{
			SayfaGoster("kullanici");
		};
		if (!OturumBilgisi.AdminMi)
		{
			btnMenuAudit.Enabled = false;
			btnMenuKullanici.Visible = false;
		}
		panel2.Controls.AddRange(new Control[6] { label, btnMenuAna, btnMenuUrun, btnMenuSevkiyat, btnMenuAudit, btnMenuKullanici });
		pnlIcerik = new Panel
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(12)
		};
		pnlAnaSayfa = OlusturAnaSayfa();
		pnlUrun = OlusturUrunPanel();
		pnlSevkiyat = OlusturSevkiyatPanel();
		pnlAudit = OlusturAuditPanel();
		pnlKullanici = OlusturKullaniciPanel();
		pnlIcerik.Controls.AddRange(new Control[5] { pnlAnaSayfa, pnlUrun, pnlSevkiyat, pnlAudit, pnlKullanici });
		base.Controls.Add(pnlIcerik);
		base.Controls.Add(panel2);
		base.Controls.Add(panel);
		base.Controls.Add(menuStrip);
		ModernTemaUygula();
		RolKisitlamalariUygula();
		UrunListesiniYenile();
		SevkiyatListesiniYenile();
		AuditListesiniYenile();
		DashboardGrafikleriniYenile();
		FormuTemizle();
		SayfaGoster("ana");
	}

	private void SayfaGoster(string sayfa)
	{
		pnlAnaSayfa.Visible = sayfa == "ana";
		pnlUrun.Visible = sayfa == "urun";
		pnlSevkiyat.Visible = sayfa == "sevkiyat";
		pnlAudit.Visible = sayfa == "audit";
		pnlKullanici.Visible = sayfa == "kullanici";
		UiTheme.MenuButonSecili(btnMenuAna, sayfa == "ana");
		UiTheme.MenuButonSecili(btnMenuUrun, sayfa == "urun");
		UiTheme.MenuButonSecili(btnMenuSevkiyat, sayfa == "sevkiyat");
		UiTheme.MenuButonSecili(btnMenuAudit, sayfa == "audit");
		UiTheme.MenuButonSecili(btnMenuKullanici, sayfa == "kullanici");
		if (sayfa == "ana")
		{
			DashboardGrafikleriniYenile();
		}
		if (sayfa == "sevkiyat")
		{
			SevkiyatUrunListesiniYukle();
			SevkiyatListesiniYenile();
		}
		if (sayfa == "kullanici")
		{
			KulFormuTemizle();
			KullaniciListesiniYenile();
		}
	}

	private void ModernTemaUygula()
	{
		UiTheme.Grid(dgvUrun);
		UiTheme.Grid(dgvSevkiyat);
		UiTheme.Grid(dgvAudit);
		UiTheme.MetinKutusu(txtArama);
		UiTheme.MetinKutusu(txtUrunAdi);
		UiTheme.MetinKutusu(txtSehir);
		UiTheme.MetinKutusu(txtAciklama);
		UiTheme.MetinKutusu(txtPara);
		UiTheme.BasariButon(btnEkle);
		UiTheme.BirincilButon(btnGuncelle);
		UiTheme.TehlikeButon(btnSil);
		UiTheme.IkincilButon(btnRapor);
		UiTheme.IkincilButon(btnTemizle);
		if (cmbSevUrun != null)
		{
			UiTheme.MetinKutusu(txtSevSehir);
			UiTheme.MetinKutusu(txtSevMagaza);
			UiTheme.MetinKutusu(txtSevAciklama);
			UiTheme.BasariButon(btnSevTalep);
			UiTheme.BirincilButon(btnSevOlustur);
			UiTheme.BirincilButon(btnSevDurum);
			UiTheme.IkincilButon(btnSevYenile);
			UiTheme.IkincilButon(btnSevTemizle);
		}
		if (dgvKullanici != null)
		{
			UiTheme.Grid(dgvKullanici);
			UiTheme.MetinKutusu(txtKulAdi);
			UiTheme.MetinKutusu(txtKulSifre);
			UiTheme.MetinKutusu(txtKulAdSoyad);
			UiTheme.MetinKutusu(txtKulYeniSifre);
			UiTheme.BasariButon(btnKulEkle);
			UiTheme.BirincilButon(btnKulSifre);
			UiTheme.TehlikeButon(btnKulAktif);
			UiTheme.IkincilButon(btnKulTemizle);
		}
	}

	private string RolAdi()
	{
		string rol = _rol;
		if (!(rol == "A"))
		{
			if (rol == "D")
			{
				return "Depo Sorumlusu";
			}
			return "Magaza Yetkilisi";
		}
		return "Yonetici";
	}

	private void RolKisitlamalariUygula()
	{
		btnEkle.Enabled = OturumBilgisi.UrunEklemeGuncellemeYetkisiVar;
		btnGuncelle.Enabled = OturumBilgisi.UrunEklemeGuncellemeYetkisiVar;
		btnSil.Enabled = OturumBilgisi.UrunSilmeYetkisiVar;
		if (btnSevTalep != null)
		{
			btnSevTalep.Visible = OturumBilgisi.SevkiyatTalepYetkisiVar;
			btnSevOlustur.Visible = OturumBilgisi.SevkiyatOlusturmaYetkisiVar;
			btnSevDurum.Enabled = OturumBilgisi.SevkiyatDurumGuncellemeYetkisiVar;
			cmbSevDurum.Enabled = OturumBilgisi.SevkiyatDurumGuncellemeYetkisiVar;
		}
	}

	private Panel OlusturAnaSayfa()
	{
		Panel panel = new Panel
		{
			Dock = DockStyle.Fill,
			Visible = false
		};
		Label label = UiTheme.Baslik("Ana Sayfa - Gosterge Paneli");
		label.Location = new Point(0, 0);
		Label value = new Label
		{
			Text = "Depo doluluk orani ve en cok talep edilen urunler analizi",
			Location = new Point(2, 32),
			AutoSize = true,
			ForeColor = UiTheme.Ikincil,
			Font = UiTheme.NormalFont
		};
		FlowLayoutPanel flowLayoutPanel = new FlowLayoutPanel
		{
			Location = new Point(0, 60),
			Size = new Size(900, 50),
			WrapContents = false
		};
		Button button = new Button
		{
			Text = "Urun Kayitlari",
			Width = 140,
			Height = 36
		};
		Button button2 = new Button
		{
			Text = "Sevkiyat",
			Width = 120,
			Height = 36
		};
		Button button3 = new Button
		{
			Text = "Yenile",
			Width = 100,
			Height = 36
		};
		UiTheme.BirincilButon(button);
		UiTheme.BirincilButon(button2);
		UiTheme.IkincilButon(button3);
		button.Click += delegate
		{
			SayfaGoster("urun");
		};
		button2.Click += delegate
		{
			SayfaGoster("sevkiyat");
		};
		button3.Click += delegate
		{
			DashboardGrafikleriniYenile();
		};
		flowLayoutPanel.Controls.AddRange(new Control[3] { button, button2, button3 });
		chartDoluluk = OlusturChart("Depo Doluluk Orani (%)", "DolulukSeri");
		chartTalep = OlusturChart("En Cok Talep Edilen Urunler (%)", "TalepSeri");
		TableLayoutPanel grafikPanel = new TableLayoutPanel
		{
			Location = new Point(0, 120),
			Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right),
			ColumnCount = 2,
			RowCount = 1,
			BackColor = UiTheme.ArkaPlan
		};
		grafikPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
		grafikPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
		grafikPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		Panel panel2 = UiTheme.KartPanel();
		panel2.Dock = DockStyle.Fill;
		panel2.Margin = new Padding(0, 0, 6, 0);
		chartDoluluk.Dock = DockStyle.Fill;
		panel2.Controls.Add(chartDoluluk);
		Panel panel3 = UiTheme.KartPanel();
		panel3.Dock = DockStyle.Fill;
		panel3.Margin = new Padding(6, 0, 0, 0);
		chartTalep.Dock = DockStyle.Fill;
		panel3.Controls.Add(chartTalep);
		grafikPanel.Controls.Add(panel2, 0, 0);
		grafikPanel.Controls.Add(panel3, 1, 0);
		panel.Controls.Add(grafikPanel);
		panel.Controls.Add(flowLayoutPanel);
		panel.Controls.Add(value);
		panel.Controls.Add(label);
		panel.Resize += delegate
		{
			grafikPanel.Width = panel.ClientSize.Width;
			grafikPanel.Height = panel.ClientSize.Height - 130;
		};
		return panel;
	}

	private static Chart OlusturChart(string baslik, string seriAdi)
	{
		Chart obj = new Chart
		{
			Dock = DockStyle.Fill,
			BackColor = Color.White,
			Tag = seriAdi
		};
		ChartArea chartArea = new ChartArea("Alan_" + seriAdi)
		{
			AxisX = 
			{
				LabelStyle = 
				{
					Angle = -45
				},
				Interval = 1.0
			},
			AxisY = 
			{
				Minimum = 0.0,
				Maximum = 100.0,
				Interval = 20.0,
				LabelStyle = 
				{
					Format = "{0}%"
				},
				MajorGrid = 
				{
					LineColor = Color.FromArgb(226, 232, 240)
				}
			}
		};
		obj.ChartAreas.Add(chartArea);
		obj.Titles.Add(new Title(baslik)
		{
			Font = UiTheme.AltBaslikFont,
			ForeColor = UiTheme.BaslikRenk,
			Alignment = ContentAlignment.TopLeft,
			Docking = Docking.Top
		});
		Series series = new Series(seriAdi)
		{
			ChartType = SeriesChartType.Column,
			IsValueShownAsLabel = false,
			ChartArea = chartArea.Name,
			Color = UiTheme.Birincil
		};
		series["PointWidth"] = "0.62";
		obj.Series.Add(series);
		obj.PostPaint += GrafikYuzdeEtiketCiz;
		return obj;
	}

	private static void GrafikYuzdeEtiketCiz(object? sender, ChartPaintEventArgs e)
	{
		if (!(sender is Chart { Tag: string tag } chart) || !(e.ChartElement is ChartArea chartArea) || chartArea.Name != "Alan_" + tag)
		{
			return;
		}
		Series series = chart.Series[tag];
		if (series.Points.Count == 0)
		{
			return;
		}
		using Font font = new Font("Segoe UI", 8.25f, FontStyle.Bold);
		using SolidBrush solidBrush = new SolidBrush(Color.White);
		using SolidBrush solidBrush2 = new SolidBrush(Color.FromArgb(15, 23, 42));
		Graphics graphics = e.ChartGraphics.Graphics;
		for (int i = 0; i < series.Points.Count; i++)
		{
			double num = series.Points[i].YValues[0];
			if (!(num <= 0.0))
			{
				float val = (float)chartArea.AxisX.GetPosition((double)i + 0.68);
				float val2 = (float)chartArea.AxisX.GetPosition((double)i + 1.32);
				float x = Math.Min(val, val2) + 4f;
				float num2 = (float)chartArea.AxisY.GetPosition(0.0);
				float num3 = (float)chartArea.AxisY.GetPosition(num);
				string text = num.ToString("0.#") + "%";
				SizeF sizeF = graphics.MeasureString(text, font);
				float num4 = num3 + 5f;
				if (num4 + sizeF.Height > num2 - 2f)
				{
					num4 = num2 - sizeF.Height - 4f;
				}
				SolidBrush brush = ((num >= 15.0) ? solidBrush : solidBrush2);
				if (num < 15.0)
				{
					num4 = num3 - sizeF.Height - 2f;
				}
				graphics.DrawString(text, font, brush, x, num4);
			}
		}
	}

	private void DashboardGrafikleriniYenile()
	{
		if (chartDoluluk == null || chartTalep == null)
		{
			return;
		}
		chartDoluluk.Series["DolulukSeri"].Points.Clear();
		foreach (DashboardVeri item in _depoSvc.DolulukAnalizi())
		{
			chartDoluluk.Series["DolulukSeri"].Points.AddXY(item.Etiket, item.Deger);
		}
		chartTalep.Series["TalepSeri"].Points.Clear();
		chartTalep.Series["TalepSeri"].Color = UiTheme.Basari;
		foreach (DashboardVeri item2 in _urunSvc.TalepAnalizi())
		{
			string xValue = ((item2.Etiket.Length > 18) ? (item2.Etiket.Substring(0, 18) + "...") : item2.Etiket);
			chartTalep.Series["TalepSeri"].Points.AddXY(xValue, item2.Deger);
		}
		chartDoluluk.Invalidate();
		chartTalep.Invalidate();
	}

	private Panel OlusturUrunPanel()
	{
		Panel panel = new Panel
		{
			Dock = DockStyle.Fill,
			Visible = false
		};
		SplitContainer splitContainer = new SplitContainer
		{
			Dock = DockStyle.Fill,
			Orientation = Orientation.Vertical,
			SplitterDistance = 650
		};
		dgvUrun = new DataGridView
		{
			Dock = DockStyle.Fill,
			ReadOnly = true,
			SelectionMode = DataGridViewSelectionMode.FullRowSelect,
			AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
			AllowUserToAddRows = false,
			MultiSelect = false
		};
		dgvUrun.CellDoubleClick += delegate { RaporGoster(); };
		dgvUrun.SelectionChanged += delegate
		{
			SeciliKaydiFormaYukle();
		};
		Panel panel2 = new Panel
		{
			Dock = DockStyle.Top,
			Height = 44,
			BackColor = UiTheme.Kart
		};
		txtArama = new TextBox
		{
			Location = new Point(80, 10),
			Size = new Size(250, 25),
			PlaceholderText = "Urun adi, sehir veya ID ara..."
		};
		Button button = new Button
		{
			Text = "Ara",
			Location = new Point(340, 8),
			Size = new Size(70, 28)
		};
		UiTheme.BirincilButon(button);
		button.Click += delegate
		{
			UrunListesiniYenile();
		};
		txtArama.KeyDown += delegate(object? _, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				UrunListesiniYenile();
			}
		};
		panel2.Controls.Add(new Label
		{
			Text = "Arama:",
			Location = new Point(10, 13),
			AutoSize = true
		});
		panel2.Controls.Add(txtArama);
		panel2.Controls.Add(button);
		splitContainer.Panel1.Controls.Add(dgvUrun);
		splitContainer.Panel1.Controls.Add(panel2);
		Panel panel3 = new Panel
		{
			Dock = DockStyle.Fill,
			AutoScroll = true,
			Padding = new Padding(10),
			BackColor = UiTheme.Kart
		};
		int num = 10;
		lblSeciliPk = new Label
		{
			Text = "Secili PK: -",
			Location = new Point(10, num),
			AutoSize = true,
			Font = UiTheme.AltBaslikFont
		};
		num += 30;
		panel3.Controls.Add(lblSeciliPk);
		panel3.Controls.Add(Etiket("Urun ID:", 10, num + 25));
		numUrunId = new NumericUpDown
		{
			Location = new Point(120, num + 22),
			Size = new Size(120, 25),
			Maximum = 999999m
		};
		panel3.Controls.Add(Etiket("Urun Adi:", 260, num + 25));
		txtUrunAdi = new TextBox
		{
			Location = new Point(350, num + 22),
			Size = new Size(200, 25)
		};
		num += 55;
		panel3.Controls.Add(numUrunId);
		panel3.Controls.Add(txtUrunAdi);
		panel3.Controls.Add(Etiket("Stok:", 10, num + 25));
		numStok = new NumericUpDown
		{
			Location = new Point(120, num + 22),
			Size = new Size(120, 25),
			Maximum = 999999m
		};
		panel3.Controls.Add(Etiket("Depo ID:", 260, num + 25));
		numDepo = new NumericUpDown
		{
			Location = new Point(350, num + 22),
			Size = new Size(120, 25),
			Minimum = 1m,
			Maximum = 99m
		};
		num += 55;
		panel3.Controls.Add(numStok);
		panel3.Controls.Add(numDepo);
		panel3.Controls.Add(Etiket("Sehir:", 10, num + 25));
		txtSehir = new TextBox
		{
			Location = new Point(120, num + 22),
			Size = new Size(150, 25)
		};
		panel3.Controls.Add(Etiket("Sevk Miktari:", 280, num + 25));
		numSevk = new NumericUpDown
		{
			Location = new Point(380, num + 22),
			Size = new Size(100, 25),
			Maximum = 999999m
		};
		num += 55;
		panel3.Controls.Add(txtSehir);
		panel3.Controls.Add(numSevk);
		panel3.Controls.Add(Etiket("Talep Orani (0-1):", 10, num + 25));
		numTalep = new NumericUpDown
		{
			Location = new Point(140, num + 22),
			Size = new Size(80, 25),
			DecimalPlaces = 2,
			Increment = 0.05m,
			Maximum = 1m,
			Minimum = 0m
		};
		panel3.Controls.Add(Etiket("Birim Fiyat:", 240, num + 25));
		numFiyat = new NumericUpDown
		{
			Location = new Point(330, num + 22),
			Size = new Size(100, 25),
			Maximum = 999999m,
			DecimalPlaces = 2
		};
		num += 55;
		panel3.Controls.Add(numTalep);
		panel3.Controls.Add(numFiyat);
		panel3.Controls.Add(Etiket("Para Birimi:", 10, num + 25));
		txtPara = new TextBox
		{
			Location = new Point(120, num + 22),
			Size = new Size(60, 25),
			Text = "TRY"
		};
		panel3.Controls.Add(Etiket("Kritik Stok:", 200, num + 25));
		numKritik = new NumericUpDown
		{
			Location = new Point(300, num + 22),
			Size = new Size(80, 25),
			Maximum = 999999m
		};
		panel3.Controls.Add(Etiket("Oncelik:", 400, num + 25));
		cmbOncelik = new ComboBox
		{
			Location = new Point(460, num + 22),
			Size = new Size(60, 25),
			DropDownStyle = ComboBoxStyle.DropDownList
		};
		cmbOncelik.Items.AddRange(new object[3] { "H", "Y", "D" });
		cmbOncelik.SelectedIndex = 0;
		num += 55;
		panel3.Controls.Add(txtPara);
		panel3.Controls.Add(numKritik);
		panel3.Controls.Add(cmbOncelik);
		panel3.Controls.Add(Etiket("Kayit Tarihi:", 10, num + 25));
		dtpKayit = new DateTimePicker
		{
			Location = new Point(120, num + 22),
			Size = new Size(200, 25)
		};
		chkAktif = new CheckBox
		{
			Text = "Aktif",
			Location = new Point(340, num + 24),
			Checked = true
		};
		num += 55;
		panel3.Controls.Add(dtpKayit);
		panel3.Controls.Add(chkAktif);
		panel3.Controls.Add(Etiket("Aciklama:", 10, num + 25));
		txtAciklama = new TextBox
		{
			Location = new Point(120, num + 22),
			Size = new Size(400, 50),
			Multiline = true
		};
		num += 80;
		panel3.Controls.Add(txtAciklama);
		btnEkle = new Button
		{
			Text = "Ekle",
			Location = new Point(10, num),
			Size = new Size(100, 34)
		};
		btnGuncelle = new Button
		{
			Text = "Guncelle",
			Location = new Point(120, num),
			Size = new Size(100, 34)
		};
		btnSil = new Button
		{
			Text = "Sil",
			Location = new Point(230, num),
			Size = new Size(80, 34)
		};
		btnRapor = new Button
		{
			Text = "Raporla",
			Location = new Point(320, num),
			Size = new Size(100, 34)
		};
		btnTemizle = new Button
		{
			Text = "Temizle",
			Location = new Point(430, num),
			Size = new Size(90, 34)
		};
		btnEkle.Click += BtnEkle_Click;
		btnGuncelle.Click += BtnGuncelle_Click;
		btnSil.Click += BtnSil_Click;
		btnRapor.Click += delegate { RaporGoster(); };
		btnTemizle.Click += delegate
		{
			FormuTemizle();
		};
		panel3.Controls.AddRange(new Control[5] { btnEkle, btnGuncelle, btnSil, btnRapor, btnTemizle });
		splitContainer.Panel2.Controls.Add(panel3);

		var splitUrunAna = new SplitContainer
		{
			Dock = DockStyle.Fill,
			Orientation = Orientation.Horizontal,
			SplitterDistance = 400
		};
		splitUrunAna.Panel1.Controls.Add(splitContainer);
		_rtbUrunDetay = UrunRaporlama.AyniPencerePaneliOlustur(splitUrunAna.Panel2);
		panel.Controls.Add(splitUrunAna);
		return panel;
	}

	private static Label Etiket(string text, int x, int y)
	{
		return new Label
		{
			Text = text,
			Location = new Point(x, y),
			AutoSize = true
		};
	}

	private Panel OlusturSevkiyatPanel()
	{
		Panel panel = new Panel
		{
			Dock = DockStyle.Fill,
			Visible = false
		};
		SplitContainer splitContainer = new SplitContainer
		{
			Dock = DockStyle.Fill,
			Orientation = Orientation.Vertical,
			SplitterDistance = 640
		};
		dgvSevkiyat = new DataGridView
		{
			Dock = DockStyle.Fill,
			ReadOnly = true,
			SelectionMode = DataGridViewSelectionMode.FullRowSelect,
			AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
			AllowUserToAddRows = false
		};
		dgvSevkiyat.SelectionChanged += delegate
		{
			SeciliSevkiyatiFormaYukle();
		};
		splitContainer.Panel1.Controls.Add(dgvSevkiyat);
		Panel panel2 = new Panel
		{
			Dock = DockStyle.Fill,
			AutoScroll = true,
			Padding = new Padding(12),
			BackColor = UiTheme.Kart
		};
		int num = 8;
		panel2.Controls.Add(new Label
		{
			Text = ((OturumBilgisi.MagazaYetkilisiMi && !OturumBilgisi.AdminMi) ? "Magaza: Sevkiyat talep edebilirsiniz." : ((OturumBilgisi.DepoSorumlusuMu && !OturumBilgisi.AdminMi) ? "Depo: Sevkiyat olusturup durum guncelleyebilirsiniz." : "Yonetici: Talep, olusturma ve durum islemlerinin tamami.")),
			Location = new Point(10, num),
			Size = new Size(460, 32),
			ForeColor = UiTheme.Ikincil
		});
		num += 38;
		panel2.Controls.Add(Etiket("Urun:", 10, num + 25));
		cmbSevUrun = new ComboBox
		{
			Location = new Point(120, num + 22),
			Size = new Size(340, 25),
			DropDownStyle = ComboBoxStyle.DropDownList
		};
		num += 55;
		panel2.Controls.Add(cmbSevUrun);
		panel2.Controls.Add(Etiket("Hedef Sehir:", 10, num + 25));
		txtSevSehir = new TextBox
		{
			Location = new Point(120, num + 22),
			Size = new Size(150, 25)
		};
		panel2.Controls.Add(Etiket("Hedef Magaza:", 280, num + 25));
		txtSevMagaza = new TextBox
		{
			Location = new Point(380, num + 22),
			Size = new Size(150, 25)
		};
		num += 55;
		panel2.Controls.Add(txtSevSehir);
		panel2.Controls.Add(txtSevMagaza);
		panel2.Controls.Add(Etiket("Sevk Miktari:", 10, num + 25));
		numSevMiktar = new NumericUpDown
		{
			Location = new Point(120, num + 22),
			Size = new Size(100, 25),
			Minimum = 1m,
			Maximum = 999999m,
			Value = 1m
		};
		panel2.Controls.Add(Etiket("Planlanan Tarih:", 240, num + 25));
		dtpSevPlan = new DateTimePicker
		{
			Location = new Point(350, num + 22),
			Size = new Size(180, 25),
			Value = DateTime.Now.AddDays(1.0)
		};
		num += 55;
		panel2.Controls.Add(numSevMiktar);
		panel2.Controls.Add(dtpSevPlan);
		panel2.Controls.Add(Etiket("Aciklama:", 10, num + 25));
		txtSevAciklama = new TextBox
		{
			Location = new Point(120, num + 22),
			Size = new Size(410, 50),
			Multiline = true
		};
		num += 65;
		panel2.Controls.Add(txtSevAciklama);
		btnSevTalep = new Button
		{
			Text = "Sevkiyat Talep Et",
			Location = new Point(10, num),
			Size = new Size(140, 34)
		};
		btnSevOlustur = new Button
		{
			Text = "Sevkiyat Olustur",
			Location = new Point(160, num),
			Size = new Size(140, 34)
		};
		btnSevTemizle = new Button
		{
			Text = "Temizle",
			Location = new Point(310, num),
			Size = new Size(90, 34)
		};
		btnSevTalep.Click += BtnSevTalep_Click;
		btnSevOlustur.Click += BtnSevOlustur_Click;
		btnSevTemizle.Click += delegate
		{
			SevkiyatFormuTemizle();
		};
		num += 45;
		panel2.Controls.AddRange(new Control[3] { btnSevTalep, btnSevOlustur, btnSevTemizle });
		panel2.Controls.Add(Etiket("Durum Guncelle:", 10, num + 25));
		cmbSevDurum = new ComboBox
		{
			Location = new Point(120, num + 22),
			Size = new Size(150, 25),
			DropDownStyle = ComboBoxStyle.DropDownList
		};
		cmbSevDurum.Items.AddRange(new object[4] { "Talep Edildi", "Beklemede", "Yolda", "Teslim Edildi" });
		cmbSevDurum.SelectedIndex = 1;
		btnSevDurum = new Button
		{
			Text = "Durumu Guncelle",
			Location = new Point(280, num + 18),
			Size = new Size(140, 32)
		};
		btnSevYenile = new Button
		{
			Text = "Yenile",
			Location = new Point(430, num + 18),
			Size = new Size(90, 32)
		};
		btnSevDurum.Click += BtnSevDurum_Click;
		btnSevYenile.Click += delegate
		{
			SevkiyatListesiniYenile();
		};
		panel2.Controls.Add(cmbSevDurum);
		panel2.Controls.Add(btnSevDurum);
		panel2.Controls.Add(btnSevYenile);
		splitContainer.Panel2.Controls.Add(panel2);
		panel.Controls.Add(splitContainer);
		return panel;
	}

	private Panel OlusturAuditPanel()
	{
		Panel obj = new Panel
		{
			Dock = DockStyle.Fill,
			Visible = false
		};
		dgvAudit = new DataGridView
		{
			Dock = DockStyle.Fill,
			ReadOnly = true,
			AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
			AllowUserToAddRows = false
		};
		obj.Controls.Add(dgvAudit);
		return obj;
	}

	private Panel OlusturKullaniciPanel()
	{
		Panel panel = new Panel
		{
			Dock = DockStyle.Fill,
			Visible = false
		};
		SplitContainer splitContainer = new SplitContainer
		{
			Dock = DockStyle.Fill,
			Orientation = Orientation.Vertical,
			SplitterDistance = 620
		};
		dgvKullanici = new DataGridView
		{
			Dock = DockStyle.Fill,
			ReadOnly = true,
			SelectionMode = DataGridViewSelectionMode.FullRowSelect,
			AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
			AllowUserToAddRows = false,
			MultiSelect = false
		};
		dgvKullanici.SelectionChanged += delegate
		{
			SeciliKullaniciyiFormaYukle();
		};
		Panel panel2 = new Panel
		{
			Dock = DockStyle.Top,
			Height = 50,
			BackColor = UiTheme.Kart
		};
		panel2.Controls.Add(UiTheme.Baslik("Kullanici Yonetimi (Sadece Yonetici)"));
		splitContainer.Panel1.Controls.Add(dgvKullanici);
		splitContainer.Panel1.Controls.Add(panel2);
		Panel panel3 = new Panel
		{
			Dock = DockStyle.Fill,
			AutoScroll = true,
			Padding = new Padding(12),
			BackColor = UiTheme.Kart
		};
		int num = 10;
		lblSeciliKul = new Label
		{
			Text = "Secili kullanici: -",
			Location = new Point(10, num),
			AutoSize = true,
			Font = UiTheme.AltBaslikFont
		};
		num += 35;
		panel3.Controls.Add(lblSeciliKul);
		panel3.Controls.Add(Etiket("Kullanici Adi:", 10, num + 25));
		txtKulAdi = new TextBox
		{
			Location = new Point(130, num + 22),
			Size = new Size(220, 25)
		};
		num += 55;
		panel3.Controls.Add(txtKulAdi);
		panel3.Controls.Add(Etiket("Sifre:", 10, num + 25));
		txtKulSifre = new TextBox
		{
			Location = new Point(130, num + 22),
			Size = new Size(220, 25),
			UseSystemPasswordChar = true
		};
		num += 55;
		panel3.Controls.Add(txtKulSifre);
		panel3.Controls.Add(Etiket("Ad Soyad:", 10, num + 25));
		txtKulAdSoyad = new TextBox
		{
			Location = new Point(130, num + 22),
			Size = new Size(220, 25)
		};
		num += 55;
		panel3.Controls.Add(txtKulAdSoyad);
		panel3.Controls.Add(Etiket("Rol:", 10, num + 25));
		cmbKulRol = new ComboBox
		{
			Location = new Point(130, num + 22),
			Size = new Size(220, 25),
			DropDownStyle = ComboBoxStyle.DropDownList
		};
		cmbKulRol.Items.AddRange(new object[3] { "Yonetici", "Depo Sorumlusu", "Magaza Yetkilisi" });
		cmbKulRol.SelectedIndex = 1;
		num += 55;
		panel3.Controls.Add(cmbKulRol);
		panel3.Controls.Add(Etiket("Yeni Sifre (guncelle):", 10, num + 25));
		txtKulYeniSifre = new TextBox
		{
			Location = new Point(160, num + 22),
			Size = new Size(190, 25),
			UseSystemPasswordChar = true
		};
		num += 60;
		panel3.Controls.Add(txtKulYeniSifre);
		btnKulEkle = new Button
		{
			Text = "Kullanici Ekle",
			Location = new Point(10, num),
			Size = new Size(130, 34)
		};
		btnKulSifre = new Button
		{
			Text = "Sifre Guncelle",
			Location = new Point(150, num),
			Size = new Size(130, 34)
		};
		btnKulAktif = new Button
		{
			Text = "Aktif/Pasif",
			Location = new Point(290, num),
			Size = new Size(110, 34)
		};
		btnKulTemizle = new Button
		{
			Text = "Temizle",
			Location = new Point(410, num),
			Size = new Size(90, 34)
		};
		btnKulEkle.Click += BtnKulEkle_Click;
		btnKulSifre.Click += BtnKulSifre_Click;
		btnKulAktif.Click += BtnKulAktif_Click;
		btnKulTemizle.Click += delegate
		{
			KulFormuTemizle();
		};
		panel3.Controls.AddRange(new Control[4] { btnKulEkle, btnKulSifre, btnKulAktif, btnKulTemizle });
		Label value = new Label
		{
			Text = "Yeni kullanici bilgilerini asagiya yazin. Sifre guncelleme ve pasif yapma icin listeden secim yapin.",
			Location = new Point(10, num + 45),
			Size = new Size(480, 40),
			ForeColor = UiTheme.Ikincil
		};
		panel3.Controls.Add(value);
		splitContainer.Panel2.Controls.Add(panel3);
		panel.Controls.Add(splitContainer);
		return panel;
	}

	private void UrunListesiniYenile()
	{
		dgvUrun.DataSource = null;
		dgvUrun.DataSource = _urunSvc.Listele(txtArama.Text.Trim());
		if (dgvUrun.Columns.Contains("UrunID"))
		{
			dgvUrun.Columns["UrunID"].HeaderText = "PK";
		}
	}

	private void SevkiyatListesiniYenile()
	{
		dgvSevkiyat.DataSource = _sevkiyatSvc.Listele();
		if (dgvSevkiyat.Columns.Contains("UrunAdi"))
		{
			dgvSevkiyat.Columns["UrunAdi"].HeaderText = "Urun";
		}
	}

	private void SevkiyatUrunListesiniYukle()
	{
		if (cmbSevUrun != null)
		{
			var list = (from u in _urunSvc.Listele()
				select new
				{
					UrunID = u.UrunID,
					Gosterim = $"{u.UrunID} - {u.UrunAdi}"
				}).ToList();
			cmbSevUrun.DataSource = null;
			cmbSevUrun.DataSource = list;
			cmbSevUrun.DisplayMember = "Gosterim";
			cmbSevUrun.ValueMember = "UrunID";
			if (list.Count > 0)
			{
				cmbSevUrun.SelectedIndex = 0;
			}
		}
	}

	private Sevkiyat SevkiyatFormdanOku()
	{
		return new Sevkiyat
		{
			UrunID = ((cmbSevUrun.SelectedValue is int num) ? num : Convert.ToInt32(cmbSevUrun.SelectedValue)),
			HedefSehir = txtSevSehir.Text.Trim(),
			HedefMagaza = txtSevMagaza.Text.Trim(),
			SevkMiktari = (int)numSevMiktar.Value,
			PlanlananCikisTarihi = dtpSevPlan.Value,
			Aciklama = (string.IsNullOrWhiteSpace(txtSevAciklama.Text) ? null : txtSevAciklama.Text.Trim())
		};
	}

	private void SeciliSevkiyatiFormaYukle()
	{
		if (dgvSevkiyat.CurrentRow != null)
		{
			DataGridViewRow currentRow = dgvSevkiyat.CurrentRow;
			int num = Convert.ToInt32(currentRow.Cells["UrunID"].Value);
			try
			{
				cmbSevUrun.SelectedValue = num;
			}
			catch
			{
			}
			txtSevSehir.Text = currentRow.Cells["HedefSehir"].Value?.ToString() ?? "";
			txtSevMagaza.Text = currentRow.Cells["HedefMagaza"].Value?.ToString() ?? "";
			numSevMiktar.Value = Convert.ToDecimal(currentRow.Cells["SevkMiktari"].Value);
			dtpSevPlan.Value = Convert.ToDateTime(currentRow.Cells["PlanlananCikisTarihi"].Value);
			txtSevAciklama.Text = currentRow.Cells["Aciklama"].Value?.ToString() ?? "";
			string value = currentRow.Cells["DurumKodu"].Value?.ToString() ?? "Beklemede";
			int num2 = cmbSevDurum.Items.IndexOf(value);
			if (num2 >= 0)
			{
				cmbSevDurum.SelectedIndex = num2;
			}
		}
	}

	private void SevkiyatFormuTemizle()
	{
		dgvSevkiyat.ClearSelection();
		if (cmbSevUrun.Items.Count > 0)
		{
			cmbSevUrun.SelectedIndex = 0;
		}
		txtSevSehir.Clear();
		txtSevMagaza.Clear();
		numSevMiktar.Value = 1m;
		dtpSevPlan.Value = DateTime.Now.AddDays(1.0);
		txtSevAciklama.Clear();
		cmbSevDurum.SelectedIndex = 1;
	}

	private void BtnSevTalep_Click(object? sender, EventArgs e)
	{
		(bool Basarili, string Mesaj) tuple = _sevkiyatSvc.TalepEt(SevkiyatFormdanOku());
		var (flag, _) = tuple;
		MessageBox.Show(tuple.Mesaj, flag ? "Basarili" : "Hata", MessageBoxButtons.OK, flag ? MessageBoxIcon.Asterisk : MessageBoxIcon.Exclamation);
		if (flag)
		{
			SevkiyatListesiniYenile();
			SevkiyatFormuTemizle();
		}
	}

	private void BtnSevOlustur_Click(object? sender, EventArgs e)
	{
		(bool Basarili, string Mesaj) tuple = _sevkiyatSvc.Olustur(SevkiyatFormdanOku());
		var (flag, _) = tuple;
		MessageBox.Show(tuple.Mesaj, flag ? "Basarili" : "Hata", MessageBoxButtons.OK, flag ? MessageBoxIcon.Asterisk : MessageBoxIcon.Exclamation);
		if (flag)
		{
			SevkiyatListesiniYenile();
			SevkiyatFormuTemizle();
		}
	}

	private void BtnSevDurum_Click(object? sender, EventArgs e)
	{
		if (dgvSevkiyat.CurrentRow == null)
		{
			MessageBox.Show("Durum guncellemek icin listeden sevkiyat secin.");
			return;
		}
		int sevkiyatId = Convert.ToInt32(dgvSevkiyat.CurrentRow.Cells["SevkiyatID"].Value);
		(bool Basarili, string Mesaj) tuple = _sevkiyatSvc.DurumGuncelle(sevkiyatId, cmbSevDurum.Text);
		var (flag, _) = tuple;
		MessageBox.Show(tuple.Mesaj, flag ? "Basarili" : "Hata", MessageBoxButtons.OK, flag ? MessageBoxIcon.Asterisk : MessageBoxIcon.Exclamation);
		if (flag)
		{
			SevkiyatListesiniYenile();
		}
	}

	private void AuditListesiniYenile()
	{
		dgvAudit.DataSource = _auditSvc.SonKayitlar();
	}

	private void SeciliKaydiFormaYukle()
	{
		if (dgvUrun.CurrentRow != null)
		{
			DataGridViewRow currentRow = dgvUrun.CurrentRow;
			lblSeciliPk.Text = $"Secili PK: {currentRow.Cells["UrunID"].Value}";
			numUrunId.Value = Convert.ToDecimal(currentRow.Cells["UrunID"].Value);
			txtUrunAdi.Text = currentRow.Cells["UrunAdi"].Value?.ToString() ?? "";
			numStok.Value = Convert.ToDecimal(currentRow.Cells["StokMiktari"].Value);
			numDepo.Value = Convert.ToDecimal(currentRow.Cells["DepoID"].Value);
			txtSehir.Text = currentRow.Cells["Sehir"].Value?.ToString() ?? "";
			numSevk.Value = Convert.ToDecimal(currentRow.Cells["SevkMiktari"].Value);
			numTalep.Value = Convert.ToDecimal(currentRow.Cells["TalepOrani"].Value);
			dtpKayit.Value = Convert.ToDateTime(currentRow.Cells["KayitTarihi"].Value);
			numKritik.Value = Convert.ToDecimal(currentRow.Cells["KritikStokSeviyesi"].Value);
			numFiyat.Value = Convert.ToDecimal(currentRow.Cells["BirimFiyat"].Value);
			txtPara.Text = currentRow.Cells["ParaBirimi"].Value?.ToString() ?? "TRY";
			chkAktif.Checked = Convert.ToBoolean(currentRow.Cells["AktifMi"].Value);
			string selectedItem = currentRow.Cells["OncelikSeviyesi"].Value?.ToString() ?? "H";
			cmbOncelik.SelectedItem = selectedItem;
			txtAciklama.Text = currentRow.Cells["Aciklama"].Value?.ToString() ?? "";
			UrunDetayRaporunuGuncelle();
		}
	}

	private void UrunDetayRaporunuGuncelle()
	{
		if (dgvUrun.CurrentRow == null)
		{
			_rtbUrunDetay.Text = "Detay icin listeden bir kayit secin.";
			return;
		}
		int urunId = Convert.ToInt32(dgvUrun.CurrentRow.Cells["UrunID"].Value);
		UrunRaporlama.AyniPaneleYaz(_rtbUrunDetay, urunId);
	}

	private UrunDepoKayit FormdanOku(bool guncellemeModu)
	{
		int urunID = (guncellemeModu ? SeciliUrunIdOku() : ((int)numUrunId.Value));
		return new UrunDepoKayit
		{
			UrunID = urunID,
			UrunAdi = txtUrunAdi.Text.Trim(),
			StokMiktari = (int)numStok.Value,
			DepoID = (int)numDepo.Value,
			Sehir = txtSehir.Text.Trim(),
			SevkMiktari = (int)numSevk.Value,
			TalepOrani = (double)numTalep.Value,
			KayitTarihi = dtpKayit.Value,
			KritikStokSeviyesi = (int)numKritik.Value,
			BirimFiyat = numFiyat.Value,
			ParaBirimi = txtPara.Text.Trim(),
			AktifMi = chkAktif.Checked,
			OncelikSeviyesi = (cmbOncelik.SelectedItem?.ToString() ?? "H"),
			Aciklama = (string.IsNullOrWhiteSpace(txtAciklama.Text) ? null : txtAciklama.Text.Trim())
		};
	}

	private int SeciliUrunIdOku()
	{
		if (dgvUrun.CurrentRow != null)
		{
			return Convert.ToInt32(dgvUrun.CurrentRow.Cells["UrunID"].Value);
		}
		if (lblSeciliPk.Text.Contains(":") && int.TryParse(lblSeciliPk.Text.Split(':')[1].Trim(), out var result))
		{
			return result;
		}
		return (int)numUrunId.Value;
	}

	private void BtnEkle_Click(object? sender, EventArgs e)
	{
		if (!OturumBilgisi.EklemeGuncellemeYetkisiVar)
		{
			MessageBox.Show("Yetkiniz yok.");
			return;
		}
		dgvUrun.ClearSelection();
		lblSeciliPk.Text = "Secili PK: -";
		(bool Basarili, string Mesaj) tuple = _urunSvc.Ekle(FormdanOku(guncellemeModu: false));
		var (flag, _) = tuple;
		MessageBox.Show(tuple.Mesaj, flag ? "Basarili" : "Hata", MessageBoxButtons.OK, flag ? MessageBoxIcon.Asterisk : MessageBoxIcon.Exclamation);
		if (flag)
		{
			UrunListesiniYenile();
			DashboardGrafikleriniYenile();
			FormuTemizle();
		}
	}

	private void BtnGuncelle_Click(object? sender, EventArgs e)
	{
		if (!OturumBilgisi.EklemeGuncellemeYetkisiVar)
		{
			MessageBox.Show("Yetkiniz yok.");
			return;
		}
		UrunDepoKayit urunDepoKayit = FormdanOku(guncellemeModu: true);
		if (urunDepoKayit.UrunID <= 0)
		{
			MessageBox.Show("Guncellemek icin listeden kayit secin.");
			return;
		}
		(bool Basarili, string Mesaj) tuple = _urunSvc.Guncelle(urunDepoKayit);
		var (flag, _) = tuple;
		MessageBox.Show(tuple.Mesaj, flag ? "Basarili" : "Hata", MessageBoxButtons.OK, flag ? MessageBoxIcon.Asterisk : MessageBoxIcon.Exclamation);
		if (flag)
		{
			UrunListesiniYenile();
			DashboardGrafikleriniYenile();
		}
	}

	private void BtnSil_Click(object? sender, EventArgs e)
	{
		if (!OturumBilgisi.SilmeYetkisiVar)
		{
			MessageBox.Show("Silme yetkiniz yok.");
			return;
		}
		UrunDepoKayit urunDepoKayit = FormdanOku(guncellemeModu: true);
		if (urunDepoKayit.UrunID <= 0)
		{
			MessageBox.Show("Silmek icin kayit secin.");
		}
		else if (MessageBox.Show("'" + urunDepoKayit.UrunAdi + "' kaydini silmek istediginize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			(bool Basarili, string Mesaj) tuple = _urunSvc.Sil(urunDepoKayit.UrunID);
			var (flag, _) = tuple;
			MessageBox.Show(tuple.Mesaj, flag ? "Basarili" : "Hata", MessageBoxButtons.OK, flag ? MessageBoxIcon.Asterisk : MessageBoxIcon.Exclamation);
			if (flag)
			{
				UrunListesiniYenile();
				DashboardGrafikleriniYenile();
				FormuTemizle();
			}
		}
	}

	private void RaporGoster()
	{
		UrunRaporlama.GridSecimindenRaporAc(this, dgvUrun);
	}

	private void FormuTemizle()
	{
		dgvUrun.ClearSelection();
		lblSeciliPk.Text = "Secili PK: -";
		_rtbUrunDetay.Text = "Detay icin listeden bir kayit secin.";
		try
		{
			numUrunId.Value = _urunSvc.SonrakiUrunIdOner();
		}
		catch
		{
			numUrunId.Value = 1m;
		}
		txtUrunAdi.Clear();
		numStok.Value = 0m;
		numDepo.Value = 1m;
		txtSehir.Clear();
		numSevk.Value = 0m;
		numTalep.Value = 0m;
		numFiyat.Value = 0m;
		txtPara.Text = "TRY";
		numKritik.Value = 0m;
		cmbOncelik.SelectedIndex = 0;
		chkAktif.Checked = true;
		dtpKayit.Value = DateTime.Now;
		txtAciklama.Clear();
	}

	private void KullaniciListesiniYenile()
	{
		if (dgvKullanici != null)
		{
			dgvKullanici.DataSource = (from k in _kullaniciSvc.Listele()
				select new
				{
					KullaniciID = k.KullaniciID,
					KullaniciAdi = k.KullaniciAdi,
					Rol = KullaniciService.RolAdi(k.Rol),
					AdSoyad = k.AdSoyad,
					Durum = (k.AktifMi ? "Aktif" : "Pasif"),
					OlusturmaTarihi = k.OlusturmaTarihi
				}).ToList();
			dgvKullanici.ClearSelection();
		}
	}

	private int SeciliKullaniciIdOku()
	{
		if (dgvKullanici?.CurrentRow == null)
		{
			return 0;
		}
		return Convert.ToInt32(dgvKullanici.CurrentRow.Cells["KullaniciID"].Value);
	}

	private void SeciliKullaniciyiFormaYukle()
	{
		if (dgvKullanici.CurrentRow == null)
		{
			lblSeciliKul.Text = "Secili kullanici: -";
			return;
		}
		DataGridViewRow currentRow = dgvKullanici.CurrentRow;
		lblSeciliKul.Text = $"Secili kullanici: {currentRow.Cells["KullaniciAdi"].Value} ({currentRow.Cells["Rol"].Value})";
		txtKulYeniSifre.Clear();
	}

	private void KulFormuTemizle()
	{
		dgvKullanici?.ClearSelection();
		lblSeciliKul.Text = "Secili kullanici: -";
		txtKulAdi.Clear();
		txtKulSifre.Clear();
		txtKulAdSoyad.Clear();
		txtKulYeniSifre.Clear();
		cmbKulRol.SelectedIndex = 1;
	}

	private string KulRolKoduAl()
	{
		return cmbKulRol.SelectedIndex switch
		{
			0 => "A", 
			1 => "D", 
			_ => "M", 
		};
	}

	private void BtnKulEkle_Click(object? sender, EventArgs e)
	{
		if (!OturumBilgisi.AdminMi)
		{
			MessageBox.Show("Bu bolum sadece yonetici icindir.");
			return;
		}
		Kullanici k = new Kullanici
		{
			KullaniciAdi = txtKulAdi.Text.Trim(),
			SifreHash = txtKulSifre.Text.Trim(),
			AdSoyad = txtKulAdSoyad.Text.Trim(),
			Rol = KulRolKoduAl(),
			AktifMi = true
		};
		(bool Basarili, string Mesaj) tuple = _kullaniciSvc.Ekle(k);
		var (flag, _) = tuple;
		MessageBox.Show(tuple.Mesaj, flag ? "Basarili" : "Hata", MessageBoxButtons.OK, flag ? MessageBoxIcon.Asterisk : MessageBoxIcon.Exclamation);
		if (flag)
		{
			KullaniciListesiniYenile();
			KulFormuTemizle();
		}
	}

	private void BtnKulSifre_Click(object? sender, EventArgs e)
	{
		if (!OturumBilgisi.AdminMi)
		{
			MessageBox.Show("Bu bolum sadece yonetici icindir.");
			return;
		}
		int num = SeciliKullaniciIdOku();
		if (num <= 0)
		{
			MessageBox.Show("Sifre guncellemek icin listeden kullanici secin.");
			return;
		}
		string yeniSifre = (string.IsNullOrWhiteSpace(txtKulYeniSifre.Text) ? txtKulSifre.Text : txtKulYeniSifre.Text);
		(bool Basarili, string Mesaj) tuple = _kullaniciSvc.SifreGuncelle(num, yeniSifre);
		var (flag, _) = tuple;
		MessageBox.Show(tuple.Mesaj, flag ? "Basarili" : "Hata", MessageBoxButtons.OK, flag ? MessageBoxIcon.Asterisk : MessageBoxIcon.Exclamation);
		if (flag)
		{
			txtKulYeniSifre.Clear();
		}
	}

	private void BtnKulAktif_Click(object? sender, EventArgs e)
	{
		if (!OturumBilgisi.AdminMi)
		{
			MessageBox.Show("Bu bolum sadece yonetici icindir.");
			return;
		}
		int num = SeciliKullaniciIdOku();
		if (num <= 0)
		{
			MessageBox.Show("Islem icin listeden kullanici secin.");
			return;
		}
		bool aktif = (dgvKullanici.CurrentRow?.Cells["Durum"].Value?.ToString() ?? "Aktif") != "Aktif";
		(bool Basarili, string Mesaj) tuple = _kullaniciSvc.AktiflikGuncelle(num, aktif);
		var (flag, _) = tuple;
		MessageBox.Show(tuple.Mesaj, flag ? "Basarili" : "Hata", MessageBoxButtons.OK, flag ? MessageBoxIcon.Asterisk : MessageBoxIcon.Exclamation);
		if (flag)
		{
			KullaniciListesiniYenile();
		}
	}
}
