using System;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;

namespace WordleApp.Forms
{
    public partial class InputWordForm : Form
    {
        public string SelectedWord { get; private set; } = "";
        // Gestor de recursos per als missatges en temps d'execució
        private ResourceManager rm = new ResourceManager("WordleApp.Resources.Strings", typeof(InputWordForm).Assembly);

        public InputWordForm()
        {
            InitializeComponent();
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            string word = txtWord.Text.Trim();
            if (word.Length != 5)
            {
                MessageBox.Show(
                    rm.GetString("WordLengthError") ?? "La paraula ha de tenir exactament 5 lletres.",
                    rm.GetString("Error") ?? "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (char c in word)
            {
                if (!char.IsLetter(c))
                {
                    MessageBox.Show(
                        rm.GetString("WordLettersOnly") ?? "La paraula només pot contenir lletres.",
                        rm.GetString("Error") ?? "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            SelectedWord = word.ToUpper();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}