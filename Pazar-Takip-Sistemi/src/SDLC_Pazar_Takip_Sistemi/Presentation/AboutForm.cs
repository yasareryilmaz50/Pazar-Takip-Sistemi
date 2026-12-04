using System.Drawing;
using System.Windows.Forms;

namespace SDLC_Pazar_Takip_Sistemi.Presentation;

public class AboutForm : Form
{
	public AboutForm()
	{
		Text = "Hakkinda";
		base.StartPosition = FormStartPosition.CenterParent;
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.ClientSize = new Size(500, 340);
		UiTheme.FormuHazirla(this);
		Panel panel = UiTheme.KartPanel();
		panel.Location = new Point(24, 24);
		panel.Size = new Size(452, 220);
		Label label = UiTheme.Baslik("Gelismis Pazar Depo ve Dagitim Takip Sistemi");
		label.Location = new Point(20, 20);
		label.MaximumSize = new Size(410, 0);
		Label label2 = new Label
		{
			Text = "Gelistirici: Yasar",
			Location = new Point(22, 75),
			AutoSize = true,
			Font = UiTheme.AltBaslikFont,
			ForeColor = UiTheme.Ikincil
		};
		Label label3 = new Label
		{
			Text = "Versiyon: v1.0.4",
			Location = new Point(22, 100),
			AutoSize = true,
			Font = UiTheme.NormalFont
		};
		Label label4 = new Label
		{
			Text = "Universite Yazilim Mimarileri ve SDLC dersi projesidir. Katmanli mimari, SQLite, rol tabanli guvenlik, CRUD, raporlama, dashboard ve audit log icerir.",
			Location = new Point(20, 130),
			Size = new Size(410, 70),
			Font = UiTheme.NormalFont,
			ForeColor = UiTheme.Ikincil
		};
		panel.Controls.AddRange(new Control[4] { label, label2, label3, label4 });
		Button button = new Button
		{
			Text = "Tamam",
			Location = new Point(200, 270),
			Size = new Size(100, 36)
		};
		UiTheme.BirincilButon(button);
		button.DialogResult = DialogResult.OK;
		base.Controls.Add(panel);
		base.Controls.Add(button);
		base.AcceptButton = button;
	}
}
