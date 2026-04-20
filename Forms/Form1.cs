using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Windows.Forms;

using WordleApp.Core;

namespace WordleApp.Forms
{
    public partial class Form1 : Form
    {
        private WordleGame game;
        private GameStats stats;

        private Label[,] gridLabels;
        private Dictionary<char, Button> keyboardButtons;

        // Gestor de recursos per als missatges en temps d'execució
        private ResourceManager rm = new ResourceManager("WordleApp.Resources.Strings", typeof(Form1).Assembly);

        // Colores
        private Color colorCorrect = Color.FromArgb(76, 175, 80); // Verde
        private Color colorMisplaced = Color.FromArgb(201, 180, 88); // Naranja amarillento
        private Color colorIncorrect = Color.FromArgb(120, 124, 126); // Gris
        private Color colorEmpty = Color.White;
        private Color colorBorder = Color.LightGray;

        public Form1()
        {
            InitializeComponent();
            stats = new GameStats();
            game = new WordleGame(stats);
            
            // 1. Matriz de Etiquetas
            gridLabels = new Label[6, 5] {
                { lblGrid_0_0, lblGrid_0_1, lblGrid_0_2, lblGrid_0_3, lblGrid_0_4 },
                { lblGrid_1_0, lblGrid_1_1, lblGrid_1_2, lblGrid_1_3, lblGrid_1_4 },
                { lblGrid_2_0, lblGrid_2_1, lblGrid_2_2, lblGrid_2_3, lblGrid_2_4 },
                { lblGrid_3_0, lblGrid_3_1, lblGrid_3_2, lblGrid_3_3, lblGrid_3_4 },
                { lblGrid_4_0, lblGrid_4_1, lblGrid_4_2, lblGrid_4_3, lblGrid_4_4 },
                { lblGrid_5_0, lblGrid_5_1, lblGrid_5_2, lblGrid_5_3, lblGrid_5_4 }
            };

            // 2. Diccionario del Teclado
            keyboardButtons = new Dictionary<char, Button>();
            // Fila 1
            keyboardButtons.Add('Q', btnKb_Q); keyboardButtons.Add('W', btnKb_W); keyboardButtons.Add('E', btnKb_E);
            keyboardButtons.Add('R', btnKb_R); keyboardButtons.Add('T', btnKb_T); keyboardButtons.Add('Y', btnKb_Y);
            keyboardButtons.Add('U', btnKb_U); keyboardButtons.Add('I', btnKb_I); keyboardButtons.Add('O', btnKb_O);
            keyboardButtons.Add('P', btnKb_P);
            // Fila 2
            keyboardButtons.Add('A', btnKb_A); keyboardButtons.Add('S', btnKb_S); keyboardButtons.Add('D', btnKb_D);
            keyboardButtons.Add('F', btnKb_F); keyboardButtons.Add('G', btnKb_G); keyboardButtons.Add('H', btnKb_H);
            keyboardButtons.Add('J', btnKb_J); keyboardButtons.Add('K', btnKb_K); keyboardButtons.Add('L', btnKb_L);
            keyboardButtons.Add('Ç', btnKb_C_cedilla);
            // Fila 3
            keyboardButtons.Add('Z', btnKb_Z); keyboardButtons.Add('X', btnKb_X); keyboardButtons.Add('C', btnKb_C);
            keyboardButtons.Add('V', btnKb_V); keyboardButtons.Add('B', btnKb_B); keyboardButtons.Add('N', btnKb_N);
            keyboardButtons.Add('M', btnKb_M);
        }

        // =============================================
        // Mètodes per canviar l'idioma en temps d'execució
        // =============================================
        private void ChangeLanguage(string cultureCode)
        {
            // 1. Guardar l'estat actual de la graella i el teclat
            string[,] savedText = new string[6, 5];
            Color[,] savedBack = new Color[6, 5];
            Color[,] savedFore = new Color[6, 5];
            for (int r = 0; r < 6; r++)
            {
                for (int c = 0; c < 5; c++)
                {
                    savedText[r, c] = gridLabels[r, c].Text;
                    savedBack[r, c] = gridLabels[r, c].BackColor;
                    savedFore[r, c] = gridLabels[r, c].ForeColor;
                }
            }

            Dictionary<char, Color> savedKbBack = new Dictionary<char, Color>();
            Dictionary<char, Color> savedKbFore = new Dictionary<char, Color>();
            foreach (var kvp in keyboardButtons)
            {
                savedKbBack[kvp.Key] = kvp.Value.BackColor;
                savedKbFore[kvp.Key] = kvp.Value.ForeColor;
            }

            // 2. Canviar la cultura i recarregar la UI
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(cultureCode);
            this.Controls.Clear();
            InitializeComponent();

            // 3. Reinicialitzar la matriu de labels i el teclat
            gridLabels = new Label[6, 5] {
                { lblGrid_0_0, lblGrid_0_1, lblGrid_0_2, lblGrid_0_3, lblGrid_0_4 },
                { lblGrid_1_0, lblGrid_1_1, lblGrid_1_2, lblGrid_1_3, lblGrid_1_4 },
                { lblGrid_2_0, lblGrid_2_1, lblGrid_2_2, lblGrid_2_3, lblGrid_2_4 },
                { lblGrid_3_0, lblGrid_3_1, lblGrid_3_2, lblGrid_3_3, lblGrid_3_4 },
                { lblGrid_4_0, lblGrid_4_1, lblGrid_4_2, lblGrid_4_3, lblGrid_4_4 },
                { lblGrid_5_0, lblGrid_5_1, lblGrid_5_2, lblGrid_5_3, lblGrid_5_4 }
            };

            keyboardButtons = new Dictionary<char, Button>();
            keyboardButtons.Add('Q', btnKb_Q); keyboardButtons.Add('W', btnKb_W); keyboardButtons.Add('E', btnKb_E);
            keyboardButtons.Add('R', btnKb_R); keyboardButtons.Add('T', btnKb_T); keyboardButtons.Add('Y', btnKb_Y);
            keyboardButtons.Add('U', btnKb_U); keyboardButtons.Add('I', btnKb_I); keyboardButtons.Add('O', btnKb_O);
            keyboardButtons.Add('P', btnKb_P);
            keyboardButtons.Add('A', btnKb_A); keyboardButtons.Add('S', btnKb_S); keyboardButtons.Add('D', btnKb_D);
            keyboardButtons.Add('F', btnKb_F); keyboardButtons.Add('G', btnKb_G); keyboardButtons.Add('H', btnKb_H);
            keyboardButtons.Add('J', btnKb_J); keyboardButtons.Add('K', btnKb_K); keyboardButtons.Add('L', btnKb_L);
            keyboardButtons.Add('Ç', btnKb_C_cedilla);
            keyboardButtons.Add('Z', btnKb_Z); keyboardButtons.Add('X', btnKb_X); keyboardButtons.Add('C', btnKb_C);
            keyboardButtons.Add('V', btnKb_V); keyboardButtons.Add('B', btnKb_B); keyboardButtons.Add('N', btnKb_N);
            keyboardButtons.Add('M', btnKb_M);

            // 4. Restaurar l'estat guardat de la graella
            for (int r = 0; r < 6; r++)
            {
                for (int c = 0; c < 5; c++)
                {
                    gridLabels[r, c].Text = savedText[r, c];
                    gridLabels[r, c].BackColor = savedBack[r, c];
                    gridLabels[r, c].ForeColor = savedFore[r, c];
                }
            }

            // 5. Restaurar l'estat guardat del teclat
            foreach (var kvp in keyboardButtons)
            {
                if (savedKbBack.ContainsKey(kvp.Key))
                {
                    kvp.Value.BackColor = savedKbBack[kvp.Key];
                    kvp.Value.ForeColor = savedKbFore[kvp.Key];
                }
            }

            // 6. Actualitzar el ResourceManager per als nous missatges
            rm = new ResourceManager("WordleApp.Resources.Strings", typeof(Form1).Assembly);
        }

        private void mnuAjudaObrir_Click(object? sender, EventArgs e)
        {
            string helpPath = System.IO.Path.Combine(Application.StartupPath, "Help", "help.html");
            Help.ShowHelp(this, helpPath);
        }

        private void mnuAjudaFAQ_Click(object? sender, EventArgs e)
        {
            new FaqForm().ShowDialog(this);
        }

        private void mnuAjudaQuant_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(
                "Wordle App v1.0\nDesenvolupat com a pràctica de l'assignatura DI.",
                "Quant a Wordle",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void mnuCatala_Click(object? sender, EventArgs e)
        {
            ChangeLanguage("ca-ES");
        }

        private void mnuCastella_Click(object? sender, EventArgs e)
        {
            ChangeLanguage("es");
        }

        private void mnuAngles_Click(object? sender, EventArgs e)
        {
            ChangeLanguage("en");
        }

        private void mnuFrances_Click(object? sender, EventArgs e)
        {
            ChangeLanguage("fr");
        }

        private void mnuAlemany_Click(object? sender, EventArgs e)
        {
            ChangeLanguage("de");
        }

        // =============================================

        private void Form1_Shown(object? sender, EventArgs e)
        {
            // Mostrar selecció d'idioma a l'inici
            LanguageSelectForm langForm = new LanguageSelectForm();
            if (langForm.ShowDialog(this) == DialogResult.OK)
            {
                ChangeLanguage(langForm.SelectedCulture);
            }

            // Inicia una nueva partida al abrir. Forçat fins que s'introdueixi una paraula.
            while (!game.IsInitialized)
            {
                BtnNewGame_Click(this, EventArgs.Empty);
            }
        }

        private void btnHelp_Click(object? sender, EventArgs e)
        {
            new HelpForm().ShowDialog(this);
        }

        private void btnStats_Click(object? sender, EventArgs e)
        {
            new StatsForm(stats).ShowDialog(this);
        }

        private void BtnNewGame_Click(object? sender, EventArgs e)
        {
            this.ActiveControl = null; // Quitar el foco de este botón

            if (game != null && game.IsInitialized && !game.IsGameOver && game.CurrentAttempt > 0)
            {
                var res = MessageBox.Show(
                    rm.GetString("ConfirmDiscard") ?? "Hi ha una partida en curs. Vols descartar-la?",
                    rm.GetString("Confirm") ?? "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (res != DialogResult.Yes) return;
            }

            InputWordForm inputForm = new InputWordForm();
            if (inputForm.ShowDialog(this) == DialogResult.OK)
            {
                game.StartNewGame(inputForm.SelectedWord);
                ResetUI();
            }
        }

        private void ResetUI()
        {
            for (int r = 0; r < WordleGame.MaxGuesses; r++)
            {
                for (int c = 0; c < WordleGame.WordLength; c++)
                {
                    gridLabels[r, c].Text = "";
                    gridLabels[r, c].BackColor = colorEmpty;
                    gridLabels[r, c].ForeColor = Color.Black;
                }
            }

            foreach (var btn in keyboardButtons.Values)
            {
                btn.BackColor = Color.LightGray;
                btn.ForeColor = Color.Black;
            }
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (game.IsGameOver) return;

            if (e.KeyCode == Keys.Enter)
            {
                HandleVirtualKeyPress("ENTER");
                e.Handled = true;
                e.SuppressKeyPress = true; // Evitar el pitido de error de Windows
            }
            else if (e.KeyCode == Keys.Back)
            {
                HandleVirtualKeyPress("BACK");
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (!game.IsGameOver)
            {
                if (keyData == Keys.Enter)
                {
                    HandleVirtualKeyPress("ENTER");
                    return true;
                }
                else if (keyData == Keys.Back)
                {
                    HandleVirtualKeyPress("BACK");
                    return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void Form1_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (game.IsGameOver) return;
            
            char upper = char.ToUpper(e.KeyChar);
            if (char.IsLetter(upper))
            {
                HandleVirtualKeyPress(upper.ToString());
                e.Handled = true;
            }
        }

        private void btnKb_Q_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("Q"); }
        private void btnKb_W_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("W"); }
        private void btnKb_E_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("E"); }
        private void btnKb_R_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("R"); }
        private void btnKb_T_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("T"); }
        private void btnKb_Y_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("Y"); }
        private void btnKb_U_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("U"); }
        private void btnKb_I_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("I"); }
        private void btnKb_O_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("O"); }
        private void btnKb_P_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("P"); }
        private void btnKb_A_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("A"); }
        private void btnKb_S_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("S"); }
        private void btnKb_D_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("D"); }
        private void btnKb_F_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("F"); }
        private void btnKb_G_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("G"); }
        private void btnKb_H_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("H"); }
        private void btnKb_J_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("J"); }
        private void btnKb_K_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("K"); }
        private void btnKb_L_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("L"); }
        private void btnKb_C_cedilla_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("Ç"); }
        private void btnKb_ENTER_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("ENTER"); }
        private void btnKb_Z_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("Z"); }
        private void btnKb_X_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("X"); }
        private void btnKb_C_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("C"); }
        private void btnKb_V_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("V"); }
        private void btnKb_B_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("B"); }
        private void btnKb_N_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("N"); }
        private void btnKb_M_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("M"); }
        private void btnKb_BACK_Click(object? sender, EventArgs e) { HandleVirtualKeyPress("BACK"); }

        private void HandleVirtualKeyPress(string key)
        {
            this.ActiveControl = null;

            if (!game.IsInitialized || game.IsGameOver) return;

            if (key == "ENTER")
            {
                if (game.CurrentGuess.Length == WordleGame.WordLength)
                {
                    var results = game.SubmitGuess();
                    if (results != null)
                    {
                        AnimateRowAndColorize(game.CurrentAttempt - 1, results);
                        
                        if (game.IsGameOver)
                        {
                            GenerateShareGrid();
                            string msg;
                            if (game.IsGameWon)
                            {
                                msg = rm.GetString("WinMessage") ?? "Felicitats! Has encertat la paraula!";
                            }
                            else
                            {
                                string targetWord = game.GetType().GetField("targetWord", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(game)?.ToString() ?? "";
                                string loseTemplate = rm.GetString("LoseMessage") ?? "Llàstima! Has esgotat els intents. La paraula era {0}.";
                                msg = string.Format(loseTemplate, targetWord);
                            }
                            MessageBox.Show(msg, rm.GetString("GameOver") ?? "Fi de la partida", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            new StatsForm(stats).ShowDialog(this);
                        }
                    }
                }
            }
            else if (key == "BACK")
            {
                if (game.RemoveLetter())
                {
                    UpdateCurrentRowDisplay();
                }
            }
            else if (key.Length == 1)
            {
                if (game.AddLetter(key[0]))
                {
                    UpdateCurrentRowDisplay();
                }
            }
        }

        private void UpdateCurrentRowDisplay()
        {
            int row = game.CurrentAttempt;
            if (row >= WordleGame.MaxGuesses) return;

            string guess = game.CurrentGuess;
            for (int c = 0; c < WordleGame.WordLength; c++)
            {
                gridLabels[row, c].Text = c < guess.Length ? guess[c].ToString() : "";
            }
        }

        private void AnimateRowAndColorize(int row, GuessResult[] results)
        {
            for (int c = 0; c < WordleGame.WordLength; c++)
            {
                var res = results[c];
                Color targetColor = colorIncorrect;
                if (res.State == LetterState.Correct) targetColor = colorCorrect;
                else if (res.State == LetterState.Misplaced) targetColor = colorMisplaced;

                gridLabels[row, c].BackColor = targetColor;
                gridLabels[row, c].ForeColor = Color.White;

                // Actualizar el color en el teclado
                if (keyboardButtons.ContainsKey(res.Letter))
                {
                    Button kbBtn = keyboardButtons[res.Letter];
                    // Solo escalar el color (ej. gris -> naranja -> verde), nunca reducirlo
                    if (kbBtn.BackColor == colorCorrect) continue;
                    if (kbBtn.BackColor == colorMisplaced && targetColor == colorIncorrect) continue;
                    
                    kbBtn.BackColor = targetColor;
                    kbBtn.ForeColor = Color.White;
                }
            }
        }

        private void GenerateShareGrid()
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendLine($"Wordle ({(game.IsGameWon ? game.CurrentAttempt.ToString() : "X")}/{WordleGame.MaxGuesses})");
            sb.AppendLine();

            for (int r = 0; r < game.CurrentAttempt; r++)
            {
                for (int c = 0; c < WordleGame.WordLength; c++)
                {
                    Color backHex = gridLabels[r, c].BackColor;
                    if (backHex == colorCorrect) sb.Append("🟩");
                    else if (backHex == colorMisplaced) sb.Append("🟧");
                    else sb.Append("⬛");
                }
                sb.AppendLine();
            }

            stats.LastGameShareGrid = sb.ToString();
        }
    }
}
