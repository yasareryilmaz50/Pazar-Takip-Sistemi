// UrunRaporlama.cs - Proje isteri Madde 6: Veri Raporlama (detay goruntuleme)
using SDLC_Pazar_Takip_Sistemi.Business;
using SDLC_Pazar_Takip_Sistemi.Helpers;

namespace SDLC_Pazar_Takip_Sistemi.Presentation;

// UrunRaporlama: DataGridView'den PK ile secilen kaydin tum alanlarini gosterir
public static class UrunRaporlama
{
    // Grid'den Primary Key (UrunID) okur; secim yoksa null
    public static int? PrimaryKeyAl(DataGridView grid)
    {
        // Satir secilmemisse null don
        if (grid.CurrentRow == null)
            return null;
        // UrunID hucre degerini int'e cevir
        return Convert.ToInt32(grid.CurrentRow.Cells["UrunID"].Value);
    }

    // Alt panel: baslik + salt okunur detay kutusu
    public static RichTextBox AyniPencerePaneliOlustur(Control ustKonteyner)
    {
        var pnl = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8) };
        pnl.Controls.Add(new Label
        {
            Text = "Veri Raporlama - PK ile ayni pencerede",
            Dock = DockStyle.Top,
            Height = 24,
            Font = UiTheme.AltBaslikFont,
            ForeColor = UiTheme.BaslikRenk
        });
        var rtb = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            Font = new Font("Consolas", 9.5F),
            BackColor = Color.FromArgb(248, 250, 252),
            BorderStyle = BorderStyle.FixedSingle,
            Text = "Detay icin listeden bir kayit secin."
        };
        pnl.Controls.Add(rtb);
        ustKonteyner.Controls.Add(pnl);
        return rtb;
    }

    // PK ile secili kaydin tum alanlarini ayni penceredeki kutuya yazar
    public static void AyniPaneleYaz(RichTextBox hedef, int urunId)
    {
        // Servisten kaydi getir
        var kayit = new UrunDepoService().Getir(urunId);
        // Kayit yoksa bilgi metni
        if (kayit == null)
        {
            hedef.Text = "Kayit bulunamadi.";
            return;
        }
        // Tum alanlari (8+) metin raporu olarak yaz
        hedef.Text = KayitDetayYardimci.UrunDetayMetni(kayit);
    }

    // Ayri rapor formunda tum alanlari gosterir (proje: ozel panel/form)
    public static void RaporPenceresiAc(IWin32Window sahip, int urunId)
    {
        // RaporForm: tek seferde tum veriler
        using var frm = new RaporForm(urunId);
        // Modal ac
        frm.ShowDialog(sahip);
    }

    // Grid secimine gore rapor penceresini acar; basarisizsa uyari
    public static bool GridSecimindenRaporAc(IWin32Window sahip, DataGridView grid)
    {
        // PK al
        int? pk = PrimaryKeyAl(grid);
        // Secim yoksa uyar
        if (pk == null)
        {
            MessageBox.Show(
                "Raporlama icin listeden bir kayit secin.\nPrimary Key: UrunID",
                "Veri Raporlama",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return false;
        }
        // Rapor formunu ac
        RaporPenceresiAc(sahip, pk.Value);
        return true;
    }
}
