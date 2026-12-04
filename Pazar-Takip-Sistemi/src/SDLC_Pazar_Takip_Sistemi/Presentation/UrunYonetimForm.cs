// UrunYonetimForm.cs - SDLC isterlerine uygun CRUD + Arama + Raporlama formu
using SDLC_Pazar_Takip_Sistemi.Business;
using SDLC_Pazar_Takip_Sistemi.Entities;
using SDLC_Pazar_Takip_Sistemi.Helpers;

namespace SDLC_Pazar_Takip_Sistemi.Presentation;

// UrunYonetimForm: 6 temel islevi (Ekle, Sil, Guncelle, Ara, Listele, Raporla) icerir
public class UrunYonetimForm : Form
{
    // Is mantigi katmani servisi
    private readonly UrunDepoService _servis = new();

    // Liste tablosu
    private DataGridView _dgvListe = null!;
    // Arama kutusu
    private TextBox _txtArama = null!;
    // Primary Key
    private NumericUpDown _numUrunId = null!;
    // Urun adi (string)
    private TextBox _txtUrunAdi = null!;
    // Stok (int)
    private NumericUpDown _numStok = null!;
    // Depo (int)
    private NumericUpDown _numDepo = null!;
    // Sehir (string)
    private TextBox _txtSehir = null!;
    // Sevk (int)
    private NumericUpDown _numSevk = null!;
    // Talep (double)
    private NumericUpDown _numTalep = null!;
    // Kayit tarihi (datetime)
    private DateTimePicker _dtpKayit = null!;
    // Kritik stok (int)
    private NumericUpDown _numKritik = null!;
    // Fiyat (decimal)
    private NumericUpDown _numFiyat = null!;
    // Para birimi (string)
    private TextBox _txtPara = null!;
    // Aktif (bool)
    private CheckBox _chkAktif = null!;
    // Oncelik (string)
    private ComboBox _cmbOncelik = null!;
    // Aciklama (string)
    private TextBox _txtAciklama = null!;
    // Detay rapor paneli (ayni pencerede tum alanlar)
    private RichTextBox _rtbDetayRapor = null!;

    // Form yapici metodu
    public UrunYonetimForm()
    {
        // Arayuzu olustur
        ArayuzuOlustur();
        // Listeyi ilk yukleme
        ListeyiYenile();
    }

    // Arayuz bileşenlerini kurar
    private void ArayuzuOlustur()
    {
        // Form basligi
        Text = "Urun / Depo Kayit Yonetimi (CRUD + Rapor)";
        // Tam ekran baslangic
        WindowState = FormWindowState.Maximized;
        // Minimum boyut
        MinimumSize = new Size(1100, 720);
        // Ortada ac
        StartPosition = FormStartPosition.CenterScreen;
        // Tema uygula
        UiTheme.FormuHazirla(this);

        // Ana bolucu: ust CRUD, alt rapor paneli
        var splitAna = new SplitContainer
        {
            // Tum alani kapla
            Dock = DockStyle.Fill,
            // Yatay bolme
            Orientation = Orientation.Horizontal,
            // Ust panel yuksekligi
            SplitterDistance = 520
        };

        // Ust bolucu: sol liste, sag form
        var splitUst = new SplitContainer
        {
            // Ust panele yerles
            Dock = DockStyle.Fill,
            // Dikey bolme
            Orientation = Orientation.Vertical,
            // Sol liste genisligi
            SplitterDistance = 620
        };

        // --- Arama paneli ---
        var pnlArama = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = UiTheme.Kart };
        // Arama etiketi
        pnlArama.Controls.Add(new Label { Text = "Arama:", Location = new Point(10, 13), AutoSize = true });
        // Arama kutusu
        _txtArama = new TextBox { Location = new Point(70, 10), Size = new Size(280, 25), PlaceholderText = "Urun adi, sehir veya ID..." };
        // Ara butonu
        var btnAra = new Button { Text = "Ara", Location = new Point(360, 8), Size = new Size(80, 28) };
        // Buton stili
        UiTheme.BirincilButon(btnAra);
        // Ara tiklamasi
        btnAra.Click += (_, _) => ListeyiYenile();
        // Enter ile ara
        _txtArama.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) ListeyiYenile(); };
        // Arama kontrollerini panele ekle
        pnlArama.Controls.Add(_txtArama);
        pnlArama.Controls.Add(btnAra);

        // --- DataGridView (Listeleme) ---
        _dgvListe = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AllowUserToAddRows = false,
            MultiSelect = false
        };
        // Tablo stili
        UiTheme.Grid(_dgvListe);
        // Satir secilince forma ve rapora yukle
        _dgvListe.CellDoubleClick += (_, _) => RaporGoster();
        _dgvListe.SelectionChanged += (_, _) => SeciliKaydiYukle();

        // Sol panele ekle
        splitUst.Panel1.Controls.Add(_dgvListe);
        splitUst.Panel1.Controls.Add(pnlArama);

        // --- Sag form alanlari ---
        var pnlForm = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(12) };
        int y = 8;
        // UrunID (PK - int)
        pnlForm.Controls.Add(Etiket("Urun ID (PK):", 0, y)); y += 22;
        _numUrunId = new NumericUpDown { Location = new Point(0, y), Size = new Size(200, 28), Minimum = 1, Maximum = 999999 };
        pnlForm.Controls.Add(_numUrunId); y += 38;
        // UrunAdi (string)
        pnlForm.Controls.Add(Etiket("Urun Adi:", 0, y)); y += 22;
        _txtUrunAdi = new TextBox { Location = new Point(0, y), Size = new Size(400, 28) };
        UiTheme.MetinKutusu(_txtUrunAdi); pnlForm.Controls.Add(_txtUrunAdi); y += 38;
        // Stok (int)
        pnlForm.Controls.Add(Etiket("Stok Miktari:", 0, y)); y += 22;
        _numStok = new NumericUpDown { Location = new Point(0, y), Size = new Size(120, 28), Maximum = 999999 };
        pnlForm.Controls.Add(_numStok); y += 38;
        // DepoID (int)
        pnlForm.Controls.Add(Etiket("Depo ID:", 0, y)); y += 22;
        _numDepo = new NumericUpDown { Location = new Point(0, y), Size = new Size(120, 28), Minimum = 1, Maximum = 99 };
        pnlForm.Controls.Add(_numDepo); y += 38;
        // Sehir (string)
        pnlForm.Controls.Add(Etiket("Sehir:", 0, y)); y += 22;
        _txtSehir = new TextBox { Location = new Point(0, y), Size = new Size(200, 28) };
        UiTheme.MetinKutusu(_txtSehir); pnlForm.Controls.Add(_txtSehir); y += 38;
        // Sevk (int) + Talep (double) yan yana
        pnlForm.Controls.Add(Etiket("Sevk:", 0, y));
        pnlForm.Controls.Add(Etiket("Talep %:", 150, y)); y += 22;
        _numSevk = new NumericUpDown { Location = new Point(0, y), Size = new Size(120, 28), Maximum = 999999 };
        _numTalep = new NumericUpDown { Location = new Point(150, y), Size = new Size(120, 28), DecimalPlaces = 2, Maximum = 1, Increment = 0.01M };
        pnlForm.Controls.Add(_numSevk); pnlForm.Controls.Add(_numTalep); y += 38;
        // Kayit tarihi (datetime)
        pnlForm.Controls.Add(Etiket("Kayit Tarihi:", 0, y)); y += 22;
        _dtpKayit = new DateTimePicker { Location = new Point(0, y), Size = new Size(250, 28), Format = DateTimePickerFormat.Custom, CustomFormat = "dd.MM.yyyy HH:mm" };
        pnlForm.Controls.Add(_dtpKayit); y += 38;
        // Kritik (int) + Fiyat (decimal)
        pnlForm.Controls.Add(Etiket("Kritik Stok:", 0, y));
        pnlForm.Controls.Add(Etiket("Birim Fiyat:", 150, y)); y += 22;
        _numKritik = new NumericUpDown { Location = new Point(0, y), Size = new Size(120, 28), Maximum = 999999 };
        _numFiyat = new NumericUpDown { Location = new Point(150, y), Size = new Size(120, 28), DecimalPlaces = 2, Maximum = 999999 };
        pnlForm.Controls.Add(_numKritik); pnlForm.Controls.Add(_numFiyat); y += 38;
        // Para (string) + Oncelik (string)
        pnlForm.Controls.Add(Etiket("Para:", 0, y));
        pnlForm.Controls.Add(Etiket("Oncelik:", 150, y)); y += 22;
        _txtPara = new TextBox { Location = new Point(0, y), Size = new Size(80, 28), Text = "TRY" };
        _cmbOncelik = new ComboBox { Location = new Point(150, y), Size = new Size(80, 28), DropDownStyle = ComboBoxStyle.DropDownList };
        _cmbOncelik.Items.AddRange(new object[] { "H", "Y", "D" });
        _cmbOncelik.SelectedIndex = 0;
        UiTheme.MetinKutusu(_txtPara);
        pnlForm.Controls.Add(_txtPara); pnlForm.Controls.Add(_cmbOncelik); y += 38;
        // Aktif (bool)
        _chkAktif = new CheckBox { Text = "Aktif Mi", Location = new Point(0, y), Checked = true, AutoSize = true };
        pnlForm.Controls.Add(_chkAktif); y += 32;
        // Aciklama (string)
        pnlForm.Controls.Add(Etiket("Aciklama:", 0, y)); y += 22;
        _txtAciklama = new TextBox { Location = new Point(0, y), Size = new Size(400, 50), Multiline = true };
        UiTheme.MetinKutusu(_txtAciklama); pnlForm.Controls.Add(_txtAciklama); y += 58;

        // --- Islem butonlari ---
        var btnEkle = new Button { Text = "Ekle (Create)", Location = new Point(0, y), Size = new Size(120, 34) };
        var btnGuncelle = new Button { Text = "Guncelle (Update)", Location = new Point(130, y), Size = new Size(130, 34) };
        var btnSil = new Button { Text = "Sil (Delete)", Location = new Point(270, y), Size = new Size(100, 34) };
        var btnRapor = new Button { Text = "Raporla", Location = new Point(380, y), Size = new Size(100, 34) };
        var btnTemizle = new Button { Text = "Temizle", Location = new Point(480, y), Size = new Size(90, 34) };
        UiTheme.BasariButon(btnEkle);
        UiTheme.BirincilButon(btnGuncelle);
        UiTheme.TehlikeButon(btnSil);
        UiTheme.IkincilButon(btnRapor);
        UiTheme.IkincilButon(btnTemizle);
        btnEkle.Click += (_, _) => VeriEkle();
        btnGuncelle.Click += (_, _) => VeriGuncelle();
        btnSil.Click += (_, _) => VeriSil();
        btnRapor.Click += (_, _) => RaporGoster();
        btnTemizle.Click += (_, _) => FormuTemizle();
        pnlForm.Controls.AddRange(new Control[] { btnEkle, btnGuncelle, btnSil, btnRapor, btnTemizle });

        splitUst.Panel2.Controls.Add(pnlForm);
        splitAna.Panel1.Controls.Add(splitUst);

        // Alt panel: PK ile ayni pencerede tum alanlar
        _rtbDetayRapor = UrunRaporlama.AyniPencerePaneliOlustur(splitAna.Panel2);

        Controls.Add(splitAna);
        // Onerilen yeni ID
        try { _numUrunId.Value = _servis.SonrakiUrunIdOner(); } catch { }
    }

    // Yardimci etiket olusturur
    private static Label Etiket(string metin, int x, int y) =>
        new() { Text = metin, Location = new Point(x, y), AutoSize = true };

    // 4- Listeleme + 5- Arama: grid doldurur
    private void ListeyiYenile()
    {
        // Arama metnini al
        string? arama = string.IsNullOrWhiteSpace(_txtArama.Text) ? null : _txtArama.Text.Trim();
        // Servisten listeyi getir
        var liste = _servis.Listele(arama);
        // Grid baglantisini temizle
        _dgvListe.DataSource = null;
        // Yeni kaynak ata
        _dgvListe.DataSource = liste;
        // Kolon basliklarini duzenle
        if (_dgvListe.Columns.Count > 0)
        {
            _dgvListe.Columns["UrunID"]!.HeaderText = "Urun ID (PK)";
            _dgvListe.Columns["KayitTarihi"]!.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
        }
    }

    // Secili satiri forma ve detay rapora yukler
    private void SeciliKaydiYukle()
    {
        // Satir secili degilse cik
        if (_dgvListe.CurrentRow?.DataBoundItem is not UrunDepoKayit k) return;
        // PK
        _numUrunId.Value = k.UrunID;
        // Alanlari doldur
        _txtUrunAdi.Text = k.UrunAdi;
        _numStok.Value = k.StokMiktari;
        _numDepo.Value = k.DepoID;
        _txtSehir.Text = k.Sehir;
        _numSevk.Value = k.SevkMiktari;
        _numTalep.Value = (decimal)k.TalepOrani;
        _dtpKayit.Value = k.KayitTarihi;
        _numKritik.Value = k.KritikStokSeviyesi;
        _numFiyat.Value = k.BirimFiyat;
        _txtPara.Text = k.ParaBirimi;
        _chkAktif.Checked = k.AktifMi;
        _cmbOncelik.SelectedItem = k.OncelikSeviyesi;
        _txtAciklama.Text = k.Aciklama ?? "";
        // Detay raporu guncelle
        DetayRaporGuncelle();
    }

    // Formdan entity okur
    private UrunDepoKayit FormdanOku() => new()
    {
        UrunID = (int)_numUrunId.Value,
        UrunAdi = _txtUrunAdi.Text.Trim(),
        StokMiktari = (int)_numStok.Value,
        DepoID = (int)_numDepo.Value,
        Sehir = _txtSehir.Text.Trim(),
        SevkMiktari = (int)_numSevk.Value,
        TalepOrani = (double)_numTalep.Value,
        KayitTarihi = _dtpKayit.Value,
        KritikStokSeviyesi = (int)_numKritik.Value,
        BirimFiyat = _numFiyat.Value,
        ParaBirimi = _txtPara.Text.Trim(),
        AktifMi = _chkAktif.Checked,
        OncelikSeviyesi = _cmbOncelik.SelectedItem?.ToString() ?? "H",
        Aciklama = _txtAciklama.Text.Trim()
    };

    // 1- Veri Girme (Create)
    private void VeriEkle()
    {
        // Servise ekle
        var sonuc = _servis.Ekle(FormdanOku());
        // Mesaj goster
        MessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Basarili" : "Hata", MessageBoxButtons.OK,
            sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        // Basariliysa listeyi yenile
        if (sonuc.Basarili) { ListeyiYenile(); FormuTemizle(); }
    }

    // 3- Veri Guncelleme (Update)
    private void VeriGuncelle()
    {
        // Serviste guncelle
        var sonuc = _servis.Guncelle(FormdanOku());
        // Mesaj goster
        MessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Basarili" : "Hata", MessageBoxButtons.OK,
            sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        // Basariliysa listeyi yenile
        if (sonuc.Basarili) { ListeyiYenile(); DetayRaporGuncelle(); }
    }

    // 2- Veri Silme (Delete) - PK ile
    private void VeriSil()
    {
        // Onay iste
        if (MessageBox.Show("Secili kaydi silmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        // PK ile sil
        var sonuc = _servis.Sil((int)_numUrunId.Value);
        // Mesaj goster
        MessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Basarili" : "Hata", MessageBoxButtons.OK,
            sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        // Basariliysa listeyi yenile
        if (sonuc.Basarili) { ListeyiYenile(); FormuTemizle(); }
    }

    // 6- Detay rapor paneli (ayni pencerede tum alanlar)
    private void DetayRaporGuncelle()
    {
        UrunRaporlama.AyniPaneleYaz(_rtbDetayRapor, (int)_numUrunId.Value);
    }

    private void RaporGoster()
    {
        DetayRaporGuncelle();
        UrunRaporlama.GridSecimindenRaporAc(this, _dgvListe);
    }

    // Formu temizler
    private void FormuTemizle()
    {
        // Secimi kaldir
        _dgvListe.ClearSelection();
        // Yeni ID oner
        _numUrunId.Value = _servis.SonrakiUrunIdOner();
        // Alanlari sifirla
        _txtUrunAdi.Clear();
        _numStok.Value = 0;
        _numDepo.Value = 1;
        _txtSehir.Clear();
        _numSevk.Value = 0;
        _numTalep.Value = 0;
        _dtpKayit.Value = DateTime.Now;
        _numKritik.Value = 10;
        _numFiyat.Value = 0;
        _txtPara.Text = "TRY";
        _chkAktif.Checked = true;
        _cmbOncelik.SelectedIndex = 0;
        _txtAciklama.Clear();
        // Rapor panelini temizle
        _rtbDetayRapor.Text = "";
    }
}
