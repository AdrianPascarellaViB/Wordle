using System.Windows.Forms;

namespace WordleApp.Forms
{
    public partial class FaqForm : Form
    {
        public FaqForm()
        {
            InitializeComponent();
            LoadFaqContent();
        }

        private void LoadFaqContent()
        {
            rtbFaq.Text =
                "PREGUNTES FREQÜENTS (FAQ) - WORDLE APP\r\n" +
                "========================================\r\n\r\n" +

                "P1. Com inicio una nova partida?\r\n" +
                "R: Fes clic al botó \"Nova partida\" (blau, part superior esquerra). " +
                "Hauràs d'introduir la paraula secreta de 5 lletres que l'altre jugador " +
                "haurà d'endevinar. Si hi ha una partida en curs, l'aplicació et preguntarà " +
                "si vols descartar-la.\r\n\r\n" +

                "P2. Quants intents tinc per endevinar la paraula?\r\n" +
                "R: Tens un màxim de 6 intents. Cada fila de la graella correspon a un intent. " +
                "Si esgotes els 6 intents sense encertar la paraula, la partida s'acaba i " +
                "es revela la paraula correcta.\r\n\r\n" +

                "P3. Què signifiquen els colors de les caselles?\r\n" +
                "R: Verd = lletra correcta en la posició correcta. " +
                "Groc/Taronja = lletra present a la paraula però en posició incorrecta. " +
                "Gris = la lletra no apareix a la paraula. " +
                "El teclat virtual de la part inferior també s'actualitza amb els mateixos colors.\r\n\r\n" +

                "P4. Puc canviar l'idioma de l'aplicació?\r\n" +
                "R: Sí! L'aplicació suporta 5 idiomes: Català, Castellà, Anglès, Francès i Alemany. " +
                "Pots canviar-lo en qualsevol moment des del menú \"Idioma\" a la barra de menús, " +
                "fins i tot durant una partida en curs. L'estat de la graella es conserva.\r\n\r\n" +

                "P5. Com puc veure les meves estadístiques?\r\n" +
                "R: Fes clic al botó 📈 a la part superior dreta. S'obrirà un panell amb: " +
                "nombre total de partides jugades, percentatge de victòries, ratxa actual " +
                "de victòries i millor ratxa aconseguida. Les estadístiques també apareixen " +
                "automàticament al final de cada partida.\r\n\r\n" +

                "P6. La paraula pot tenir lletres especials com la Ç?\r\n" +
                "R: El teclat virtual inclou el botó Ç (ce trencada). La versió actual treballa " +
                "amb paraules en majúscules. Si introdueixes una lletra accentuada des del teclat " +
                "físic, l'aplicació la convertirà automàticament a majúscules.\r\n\r\n" +

                "P7. Puc usar el teclat físic en lloc del teclat virtual?\r\n" +
                "R: Sí, completament. Dreceres disponibles:\r\n" +
                "   - A–Z: afegir lletra\r\n" +
                "   - Enter: confirmar la paraula\r\n" +
                "   - Retrocés: esborrar l'última lletra\r\n" +
                "   - F1: obrir l'ajuda\r\n\r\n" +

                "========================================\r\n" +
                "Wordle App v1.0 - Assignatura DI\r\n";
        }

        private void btnTancar_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
