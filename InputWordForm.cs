using System;
using System.Drawing;
using System.Windows.Forms;

namespace WordleApp
{
    public partial class InputWordForm : Form
    {
        public string SelectedWord { get; private set; } = "";

        public InputWordForm()
        {
            InitializeComponent();
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            string word = txtWord.Text.Trim();
            if (word.Length != 5)
            {
                MessageBox.Show("La paraula ha de tenir exactament 5 lletres.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (char c in word)
            {
                if (!char.IsLetter(c))
                {
                    MessageBox.Show("La paraula només pot contenir lletres.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            SelectedWord = word.ToUpper();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}