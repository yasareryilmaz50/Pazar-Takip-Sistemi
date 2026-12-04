using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using SDLC_Pazar_Takip_Sistemi.Business;

namespace SDLC_Pazar_Takip_Sistemi.Presentation;

/// <summary>
/// Giriş ekranı: logo, karşılama mesajı ve oturum formu.
/// </summary>
public class LoginForm : Form
{
    private const string LoginMesaji =
        "Gelişmiş Pazar Depo ve Dağıtım Takip Sistemine hoş geldiniz.";

    private const string LoginMesajiAlt =
        "Lütfen kullanıcı bilgileriniz ve rolünüzle güvenli oturum açın.";

    private readonly TextBox _txtKullanici = new();
    private readonly TextBox _txtSifre = new();
    private readonly ComboBox _cmbRol = new();
    private readonly Label _lblDurum = new();
    private Image? _logoGorsel;

    public string GirilenKullaniciAdi { get; private set; } = string.Empty;
    public string GirilenKullaniciRolu { get; private set; } = string.Empty;

    public LoginForm()
    {
        YukleLogo();
        ArayuzuOlustur();
    }

    private void YukleLogo()
    {
        try
        {
            if (UiTheme.UygulamaIconu != null)
                _logoGorsel = UiTheme.UygulamaIconu.ToBitmap();
        }
        catch
        {
            _logoGorsel = null;
        }
    }

    private void ArayuzuOlustur()
    {
        Text = "Giriş — Pazar Depo ve Dağıtım Takip";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(920, 580);
        BackColor = Color.FromArgb(15, 23, 42);
        if (UiTheme.UygulamaIconu != null)
            Icon = UiTheme.UygulamaIconu;

        var pnlSol = new Panel
        {
            Bounds = new Rectangle(0, 0, 420, 580),
            BackColor = Color.FromArgb(30, 58, 138)
        };
        pnlSol.Paint += SolPanelCiz;

        var kart = new Panel
        {
            Bounds = new Rectangle(460, 40, 420, 500),
            BackColor = Color.White
        };

        var pnlMesaj = new Panel
        {
            Location = new Point(20, 16),
            Size = new Size(380, 88),
            BackColor = Color.FromArgb(239, 246, 255),
            BorderStyle = BorderStyle.FixedSingle
        };

        var lblMesajBaslik = new Label
        {
            Text = LoginMesaji,
            Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 58, 138),
            Location = new Point(12, 10),
            Size = new Size(356, 36),
            AutoSize = false
        };

        var lblMesajAlt = new Label
        {
            Text = LoginMesajiAlt,
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = Color.FromArgb(71, 85, 105),
            Location = new Point(12, 46),
            Size = new Size(356, 32),
            AutoSize = false
        };

        pnlMesaj.Controls.AddRange(new Control[] { lblMesajBaslik, lblMesajAlt });

        var lblBaslik = new Label
        {
            Text = "Oturum Aç",
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = UiTheme.BaslikRenk,
            AutoSize = true,
            Location = new Point(20, 118)
        };

        var lblKullanici = new Label { Text = "Kullanıcı Adı", Location = new Point(20, 158), AutoSize = true };
        _txtKullanici.Location = new Point(20, 180);
        _txtKullanici.Size = new Size(380, 32);
        UiTheme.MetinKutusu(_txtKullanici);

        var lblSifre = new Label { Text = "Şifre", Location = new Point(20, 220), AutoSize = true };
        _txtSifre.Location = new Point(20, 242);
        _txtSifre.Size = new Size(380, 32);
        _txtSifre.PasswordChar = '●';
        UiTheme.MetinKutusu(_txtSifre);

        var lblRol = new Label { Text = "Rol", Location = new Point(20, 282), AutoSize = true };
        _cmbRol.Location = new Point(20, 304);
        _cmbRol.Size = new Size(380, 32);
        _cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbRol.Font = UiTheme.NormalFont;
        _cmbRol.Items.AddRange(new object[] { "Yönetici (Admin)", "Depo Sorumlusu", "Mağaza Yetkilisi" });
        _cmbRol.SelectedIndex = 0;

        var btnGiris = new Button
        {
            Text = "Giriş Yap",
            Location = new Point(20, 352),
            Size = new Size(380, 42)
        };
        UiTheme.BirincilButon(btnGiris);
        btnGiris.Click += BtnGiris_Click;

        var btnIptal = new Button
        {
            Text = "İptal",
            Location = new Point(20, 402),
            Size = new Size(380, 36)
        };
        UiTheme.IkincilButon(btnIptal);
        btnIptal.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        _lblDurum.Text = "Demo: admin / admin123  |  depo1 / depo123  |  magaza1 / magaza123";
        _lblDurum.ForeColor = UiTheme.Ikincil;
        _lblDurum.Font = new Font("Segoe UI", 8.5F);
        _lblDurum.Location = new Point(20, 448);
        _lblDurum.Size = new Size(380, 40);

        kart.Controls.AddRange(new Control[]
        {
            pnlMesaj, lblBaslik, lblKullanici, _txtKullanici, lblSifre, _txtSifre,
            lblRol, _cmbRol, btnGiris, btnIptal, _lblDurum
        });

        Controls.Add(pnlSol);
        Controls.Add(kart);
        AcceptButton = btnGiris;
    }

    /// <summary>
    /// Sol panel: logo ve karşılama metni (Paint ile çizilir, kaybolmaz).
    /// </summary>
    private void SolPanelCiz(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        if (_logoGorsel != null)
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            const int size = 200;
            int x = (420 - size) / 2;
            var rect = new Rectangle(x, 40, size, size);

            var colorMatrix = new System.Drawing.Imaging.ColorMatrix { Matrix33 = 0.35f };
            using var attributes = new System.Drawing.Imaging.ImageAttributes();
            attributes.SetColorMatrix(colorMatrix);
            g.DrawImage(
                _logoGorsel,
                rect,
                0,
                0,
                _logoGorsel.Width,
                _logoGorsel.Height,
                GraphicsUnit.Pixel,
                attributes);
        }

        using var fontBaslik = new Font("Segoe UI", 20F, FontStyle.Bold);
        using var fontMesaj = new Font("Segoe UI", 11F, FontStyle.Regular);
        using var brushBeyaz = new SolidBrush(Color.White);
        using var brushAcik = new SolidBrush(Color.FromArgb(226, 232, 240));

        var markaRect = new RectangleF(24, 255, 372, 40);
        g.DrawString("SDLC Pazar Takip", fontBaslik, brushBeyaz, markaRect);

        var mesajRect = new RectangleF(28, 310, 364, 120);
        g.DrawString(LoginMesaji, fontMesaj, brushAcik, mesajRect);

        var mesajAltRect = new RectangleF(28, 365, 364, 80);
        g.DrawString(LoginMesajiAlt, fontMesaj, brushAcik, mesajAltRect);
    }

    private static string RolMetni(string rol) => rol switch
    {
        "A" => "Yönetici",
        "D" => "Depo Sorumlusu",
        "M" => "Mağaza Yetkilisi",
        _ => rol
    };

    private void BtnGiris_Click(object? sender, EventArgs e)
    {
        string rol = _cmbRol.SelectedIndex switch
        {
            0 => "A",
            1 => "D",
            _ => "M"
        };

        var (basarili, mesaj) = new AuthService().GirisYap(_txtKullanici.Text.Trim(), _txtSifre.Text, rol);
        if (!basarili)
        {
            _lblDurum.ForeColor = UiTheme.Tehlike;
            _lblDurum.Text = mesaj;
            MessageBox.Show(mesaj, "Giriş Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtSifre.Clear();
            _txtSifre.Focus();
            return;
        }

        GirilenKullaniciAdi = OturumBilgisi.KullaniciAdi;
        GirilenKullaniciRolu = OturumBilgisi.Rol;

        MessageBox.Show(
            $"{mesaj}\nRol: {RolMetni(OturumBilgisi.Rol)}",
            "Giriş Başarılı",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        DialogResult = DialogResult.OK;
        Close();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _logoGorsel?.Dispose();
        base.Dispose(disposing);
    }
}
