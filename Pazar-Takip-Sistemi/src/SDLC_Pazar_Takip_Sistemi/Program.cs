// Program.cs - Uygulama giris noktasi
using System.Globalization;
using System.Threading;
using SDLC_Pazar_Takip_Sistemi.DataAccess;
using SDLC_Pazar_Takip_Sistemi.Presentation;

namespace SDLC_Pazar_Takip_Sistemi;

// Program sinifi: Main metodu ile uygulamayi baslatir
internal static class Program
{
    // Uygulama ana giris metodu
    [STAThread]
    private static void Main()
    {
        // Turkce kultur bilgisi olustur
        CultureInfo tr = new CultureInfo("tr-TR");
        // Is parcacigi kulturunu ayarla
        Thread.CurrentThread.CurrentCulture = tr;
        // Is parcacigi arayuz kulturunu ayarla
        Thread.CurrentThread.CurrentUICulture = tr;
        // Varsayilan kultur
        CultureInfo.DefaultThreadCurrentCulture = tr;
        // Varsayilan arayuz kultur
        CultureInfo.DefaultThreadCurrentUICulture = tr;
        // WinForms baslatma ayarlari
        ApplicationConfiguration.Initialize();
        // Metin render ayari
        Application.SetCompatibleTextRenderingDefault(true);
        // Veritabani kurulumu
        try
        {
            // SQLite veritabanini ve tablolari olustur
            DatabaseHelper.InitializeDatabase();
        }
        catch (Exception ex)
        {
            // Hata mesaji goster ve cik
            MessageBox.Show("Veritabani baslatilamadi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        // Giris formunu modal ac
        using LoginForm loginForm = new LoginForm();
        // Giris basariliysa ana formu calistir
        if (loginForm.ShowDialog() == DialogResult.OK)
        {
            // Ana yonetim paneli
            Application.Run(new MainForm(loginForm.GirilenKullaniciAdi, loginForm.GirilenKullaniciRolu));
        }
    }
}
