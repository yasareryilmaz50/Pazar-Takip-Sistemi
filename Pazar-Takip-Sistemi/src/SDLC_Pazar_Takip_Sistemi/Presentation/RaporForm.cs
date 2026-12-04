// RaporForm.cs - Veri Raporlama (Proje isteri 6)
using SDLC_Pazar_Takip_Sistemi.Business;
using SDLC_Pazar_Takip_Sistemi.Helpers;

namespace SDLC_Pazar_Takip_Sistemi.Presentation;

// Secilen kaydin (PK: UrunID) tum alanlarini tek pencerede gosterir - salt okunur
public class RaporForm : Form
{
    public RaporForm(int urunId)
    {
        Text = "Veri Raporlama - Urun Depo Kayit Detayi";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.Sizable;
        MinimizeBox = false;
        MaximizeBox = true;
        ClientSize = new Size(560, 520);
        MinimumSize = new Size(480, 400);
        UiTheme.FormuHazirla(this);

        var baslik = new Label
        {
            Text = $"Primary Key (UrunID): {urunId}  |  Tum alanlar asagida listelenir",
            Dock = DockStyle.Top,
            Height = 28,
            Font = UiTheme.AltBaslikFont,
            ForeColor = UiTheme.BaslikRenk,
            Padding = new Padding(8, 4, 8, 0)
        };

        var kayit = new UrunDepoService().Getir(urunId);
        if (kayit == null)
        {
            MessageBox.Show($"UrunID={urunId} kaydi bulunamadi.", "Raporlama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Close();
            return;
        }

        var icerik = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            Font = new Font("Consolas", 10F),
            BackColor = Color.White,
            BorderStyle = BorderStyle.None,
            Text = KayitDetayYardimci.UrunDetayMetni(kayit)
        };

        var alt = new Panel { Dock = DockStyle.Bottom, Height = 48, Padding = new Padding(8) };
        var btnKapat = new Button { Text = "Kapat", Size = new Size(100, 34), Anchor = AnchorStyles.Right };
        btnKapat.Location = new Point(alt.Width - 116, 6);
        UiTheme.BirincilButon(btnKapat);
        btnKapat.Click += (_, _) => Close();
        alt.Controls.Add(btnKapat);

        Controls.Add(icerik);
        Controls.Add(alt);
        Controls.Add(baslik);
    }
}
