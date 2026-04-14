using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace WordleApp.Forms
{
    /// <summary>
    /// Formulari de selecció d'idioma que es mostra a l'inici de l'aplicació
    /// </summary>
    public class LanguageSelectForm : Form
    {
        public string SelectedCulture { get; private set; } = "ca-ES";

        public LanguageSelectForm()
        {
            this.Text = "Selecciona l'idioma / Select language";
            this.ClientSize = new Size(320, 300);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            Label lblTitle = new Label();
            lblTitle.Text = "🌐  Selecciona l'idioma";
            lblTitle.Font = new Font("Arial", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Size = new Size(280, 30);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitle);

            string[] names = { "Català", "Castellano", "English", "Français", "Deutsch" };
            string[] codes = { "ca-ES", "es", "en", "fr", "de" };
            string[] flags = { "🇪🇸", "🇪🇸", "🇬🇧", "🇫🇷", "🇩🇪" };

            for (int i = 0; i < names.Length; i++)
            {
                Button btn = new Button();
                btn.Text = $"{flags[i]}  {names[i]}";
                btn.Font = new Font("Segoe UI", 11F);
                btn.Size = new Size(260, 40);
                btn.Location = new Point(30, 55 + i * 47);
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
                btn.BackColor = Color.FromArgb(245, 245, 245);
                btn.Cursor = Cursors.Hand;
                btn.TextAlign = ContentAlignment.MiddleLeft;
                btn.Padding = new Padding(10, 0, 0, 0);
                btn.Tag = codes[i];
                btn.Click += (s, e) =>
                {
                    SelectedCulture = (string)((Button)s!).Tag!;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                };
                this.Controls.Add(btn);
            }
        }
    }
}
