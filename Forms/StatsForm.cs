using System;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;

using WordleApp.Core;

namespace WordleApp.Forms
{
    public partial class StatsForm : Form
    {
        private GameStats stats;
        // Gestor de recursos per als missatges en temps d'execució
        private ResourceManager rm = new ResourceManager("WordleApp.Resources.Strings", typeof(StatsForm).Assembly);

        public StatsForm(GameStats gameStats)
        {
            this.stats = gameStats;
            InitializeComponent();
            
            // Calculo los % de victoria
            int winRate = stats.GamesPlayed > 0 ? (int)Math.Round((double)stats.Wins / stats.GamesPlayed * 100) : 0;
            
            lblJugadesVal.Text = stats.GamesPlayed.ToString();
            lblExitsVal.Text = winRate.ToString();
            lblRatxaActVal.Text = stats.CurrentStreak.ToString();
            lblRatxaMaxVal.Text = stats.MaxStreak.ToString();
            // Pongo los numeros en las labels de las stats
            if (string.IsNullOrEmpty(stats.LastGameShareGrid))
            {
                btnShare.Enabled = false;
                btnShare.BackColor = Color.Gray;
            }
        }

        private void BtnShare_Click(object? sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(stats.LastGameShareGrid))
            {
                Clipboard.SetText(stats.LastGameShareGrid);
                MessageBox.Show(
                    rm.GetString("ShareCopied") ?? "S'ha copiat el resum de la partida al porta-retalls!",
                    "Wordle", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}