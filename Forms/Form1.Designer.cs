namespace WordleApp.Forms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btnHelp = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnStats = new System.Windows.Forms.Button();
            this.btnNewGame = new System.Windows.Forms.Button();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.mnuAjuda = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAjudaObrir = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAjudaFAQ = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAjudaSep = new System.Windows.Forms.ToolStripSeparator();
            this.mnuAjudaQuant = new System.Windows.Forms.ToolStripMenuItem();
            this.lblGrid_0_0 = new System.Windows.Forms.Label();
            this.lblGrid_0_1 = new System.Windows.Forms.Label();
            this.lblGrid_0_2 = new System.Windows.Forms.Label();
            this.lblGrid_0_3 = new System.Windows.Forms.Label();
            this.lblGrid_0_4 = new System.Windows.Forms.Label();
            this.lblGrid_1_0 = new System.Windows.Forms.Label();
            this.lblGrid_1_1 = new System.Windows.Forms.Label();
            this.lblGrid_1_2 = new System.Windows.Forms.Label();
            this.lblGrid_1_3 = new System.Windows.Forms.Label();
            this.lblGrid_1_4 = new System.Windows.Forms.Label();
            this.lblGrid_2_0 = new System.Windows.Forms.Label();
            this.lblGrid_2_1 = new System.Windows.Forms.Label();
            this.lblGrid_2_2 = new System.Windows.Forms.Label();
            this.lblGrid_2_3 = new System.Windows.Forms.Label();
            this.lblGrid_2_4 = new System.Windows.Forms.Label();
            this.lblGrid_3_0 = new System.Windows.Forms.Label();
            this.lblGrid_3_1 = new System.Windows.Forms.Label();
            this.lblGrid_3_2 = new System.Windows.Forms.Label();
            this.lblGrid_3_3 = new System.Windows.Forms.Label();
            this.lblGrid_3_4 = new System.Windows.Forms.Label();
            this.lblGrid_4_0 = new System.Windows.Forms.Label();
            this.lblGrid_4_1 = new System.Windows.Forms.Label();
            this.lblGrid_4_2 = new System.Windows.Forms.Label();
            this.lblGrid_4_3 = new System.Windows.Forms.Label();
            this.lblGrid_4_4 = new System.Windows.Forms.Label();
            this.lblGrid_5_0 = new System.Windows.Forms.Label();
            this.lblGrid_5_1 = new System.Windows.Forms.Label();
            this.lblGrid_5_2 = new System.Windows.Forms.Label();
            this.lblGrid_5_3 = new System.Windows.Forms.Label();
            this.lblGrid_5_4 = new System.Windows.Forms.Label();
            this.btnKb_Q = new System.Windows.Forms.Button();
            this.btnKb_W = new System.Windows.Forms.Button();
            this.btnKb_E = new System.Windows.Forms.Button();
            this.btnKb_R = new System.Windows.Forms.Button();
            this.btnKb_T = new System.Windows.Forms.Button();
            this.btnKb_Y = new System.Windows.Forms.Button();
            this.btnKb_U = new System.Windows.Forms.Button();
            this.btnKb_I = new System.Windows.Forms.Button();
            this.btnKb_O = new System.Windows.Forms.Button();
            this.btnKb_P = new System.Windows.Forms.Button();
            this.btnKb_A = new System.Windows.Forms.Button();
            this.btnKb_S = new System.Windows.Forms.Button();
            this.btnKb_D = new System.Windows.Forms.Button();
            this.btnKb_F = new System.Windows.Forms.Button();
            this.btnKb_G = new System.Windows.Forms.Button();
            this.btnKb_H = new System.Windows.Forms.Button();
            this.btnKb_J = new System.Windows.Forms.Button();
            this.btnKb_K = new System.Windows.Forms.Button();
            this.btnKb_L = new System.Windows.Forms.Button();
            this.btnKb_C_cedilla = new System.Windows.Forms.Button();
            this.btnKb_ENTER = new System.Windows.Forms.Button();
            this.btnKb_Z = new System.Windows.Forms.Button();
            this.btnKb_X = new System.Windows.Forms.Button();
            this.btnKb_C = new System.Windows.Forms.Button();
            this.btnKb_V = new System.Windows.Forms.Button();
            this.btnKb_B = new System.Windows.Forms.Button();
            this.btnKb_N = new System.Windows.Forms.Button();
            this.btnKb_M = new System.Windows.Forms.Button();
            this.btnKb_BACK = new System.Windows.Forms.Button();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.mnuIdioma = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCatala = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCastella = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAngles = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFrances = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAlemany = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip.SuspendLayout();
            this.SuspendLayout();

            // 
            // btnHelp
            // 
            this.btnHelp.FlatAppearance.BorderSize = 0;
            this.btnHelp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHelp.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.btnHelp.Location = new System.Drawing.Point(20, 34);
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Size = new System.Drawing.Size(40, 40);
            this.btnHelp.TabIndex = 0;
            resources.ApplyResources(this.btnHelp, "btnHelp");
            this.btnHelp.UseVisualStyleBackColor = true;
            this.btnHelp.Click += new System.EventHandler(this.btnHelp_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Arial", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(140, 34);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(200, 40);
            this.lblTitle.TabIndex = 1;
            resources.ApplyResources(this.lblTitle, "lblTitle");
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnStats
            // 
            this.btnStats.FlatAppearance.BorderSize = 0;
            this.btnStats.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStats.Font = new System.Drawing.Font("Arial", 14F);
            this.btnStats.Location = new System.Drawing.Point(420, 34);
            this.btnStats.Name = "btnStats";
            this.btnStats.Size = new System.Drawing.Size(40, 40);
            this.btnStats.TabIndex = 2;
            this.btnStats.Text = "📈";
            this.btnStats.UseVisualStyleBackColor = true;
            this.btnStats.Click += new System.EventHandler(this.btnStats_Click);
            // 
            // btnNewGame
            // 
            this.btnNewGame.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnNewGame.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewGame.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnNewGame.ForeColor = System.Drawing.Color.White;
            this.btnNewGame.Location = new System.Drawing.Point(20, 84);
            this.btnNewGame.Name = "btnNewGame";
            this.btnNewGame.Size = new System.Drawing.Size(110, 40);
            this.btnNewGame.TabIndex = 3;
            resources.ApplyResources(this.btnNewGame, "btnNewGame");
            this.btnNewGame.UseVisualStyleBackColor = false;
            this.btnNewGame.Click += new System.EventHandler(this.BtnNewGame_Click);
            // 
            // lblGrid_0_0
            // 
            this.lblGrid_0_0.BackColor = System.Drawing.Color.White;
            this.lblGrid_0_0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_0_0.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_0_0.Location = new System.Drawing.Point(110, 144);
            this.lblGrid_0_0.Name = "lblGrid_0_0";
            this.lblGrid_0_0.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_0_0.TabIndex = 4;
            this.lblGrid_0_0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_0_1
            // 
            this.lblGrid_0_1.BackColor = System.Drawing.Color.White;
            this.lblGrid_0_1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_0_1.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_0_1.Location = new System.Drawing.Point(165, 144);
            this.lblGrid_0_1.Name = "lblGrid_0_1";
            this.lblGrid_0_1.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_0_1.TabIndex = 5;
            this.lblGrid_0_1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_0_2
            // 
            this.lblGrid_0_2.BackColor = System.Drawing.Color.White;
            this.lblGrid_0_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_0_2.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_0_2.Location = new System.Drawing.Point(220, 144);
            this.lblGrid_0_2.Name = "lblGrid_0_2";
            this.lblGrid_0_2.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_0_2.TabIndex = 6;
            this.lblGrid_0_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_0_3
            // 
            this.lblGrid_0_3.BackColor = System.Drawing.Color.White;
            this.lblGrid_0_3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_0_3.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_0_3.Location = new System.Drawing.Point(275, 144);
            this.lblGrid_0_3.Name = "lblGrid_0_3";
            this.lblGrid_0_3.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_0_3.TabIndex = 7;
            this.lblGrid_0_3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_0_4
            // 
            this.lblGrid_0_4.BackColor = System.Drawing.Color.White;
            this.lblGrid_0_4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_0_4.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_0_4.Location = new System.Drawing.Point(330, 144);
            this.lblGrid_0_4.Name = "lblGrid_0_4";
            this.lblGrid_0_4.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_0_4.TabIndex = 8;
            this.lblGrid_0_4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_1_0
            // 
            this.lblGrid_1_0.BackColor = System.Drawing.Color.White;
            this.lblGrid_1_0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_1_0.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_1_0.Location = new System.Drawing.Point(110, 199);
            this.lblGrid_1_0.Name = "lblGrid_1_0";
            this.lblGrid_1_0.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_1_0.TabIndex = 9;
            this.lblGrid_1_0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_1_1
            // 
            this.lblGrid_1_1.BackColor = System.Drawing.Color.White;
            this.lblGrid_1_1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_1_1.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_1_1.Location = new System.Drawing.Point(165, 199);
            this.lblGrid_1_1.Name = "lblGrid_1_1";
            this.lblGrid_1_1.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_1_1.TabIndex = 10;
            this.lblGrid_1_1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_1_2
            // 
            this.lblGrid_1_2.BackColor = System.Drawing.Color.White;
            this.lblGrid_1_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_1_2.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_1_2.Location = new System.Drawing.Point(220, 199);
            this.lblGrid_1_2.Name = "lblGrid_1_2";
            this.lblGrid_1_2.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_1_2.TabIndex = 11;
            this.lblGrid_1_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_1_3
            // 
            this.lblGrid_1_3.BackColor = System.Drawing.Color.White;
            this.lblGrid_1_3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_1_3.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_1_3.Location = new System.Drawing.Point(275, 199);
            this.lblGrid_1_3.Name = "lblGrid_1_3";
            this.lblGrid_1_3.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_1_3.TabIndex = 12;
            this.lblGrid_1_3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_1_4
            // 
            this.lblGrid_1_4.BackColor = System.Drawing.Color.White;
            this.lblGrid_1_4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_1_4.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_1_4.Location = new System.Drawing.Point(330, 199);
            this.lblGrid_1_4.Name = "lblGrid_1_4";
            this.lblGrid_1_4.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_1_4.TabIndex = 13;
            this.lblGrid_1_4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_2_0
            // 
            this.lblGrid_2_0.BackColor = System.Drawing.Color.White;
            this.lblGrid_2_0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_2_0.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_2_0.Location = new System.Drawing.Point(110, 254);
            this.lblGrid_2_0.Name = "lblGrid_2_0";
            this.lblGrid_2_0.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_2_0.TabIndex = 14;
            this.lblGrid_2_0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_2_1
            // 
            this.lblGrid_2_1.BackColor = System.Drawing.Color.White;
            this.lblGrid_2_1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_2_1.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_2_1.Location = new System.Drawing.Point(165, 254);
            this.lblGrid_2_1.Name = "lblGrid_2_1";
            this.lblGrid_2_1.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_2_1.TabIndex = 15;
            this.lblGrid_2_1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_2_2
            // 
            this.lblGrid_2_2.BackColor = System.Drawing.Color.White;
            this.lblGrid_2_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_2_2.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_2_2.Location = new System.Drawing.Point(220, 254);
            this.lblGrid_2_2.Name = "lblGrid_2_2";
            this.lblGrid_2_2.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_2_2.TabIndex = 16;
            this.lblGrid_2_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_2_3
            // 
            this.lblGrid_2_3.BackColor = System.Drawing.Color.White;
            this.lblGrid_2_3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_2_3.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_2_3.Location = new System.Drawing.Point(275, 254);
            this.lblGrid_2_3.Name = "lblGrid_2_3";
            this.lblGrid_2_3.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_2_3.TabIndex = 17;
            this.lblGrid_2_3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_2_4
            // 
            this.lblGrid_2_4.BackColor = System.Drawing.Color.White;
            this.lblGrid_2_4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_2_4.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_2_4.Location = new System.Drawing.Point(330, 254);
            this.lblGrid_2_4.Name = "lblGrid_2_4";
            this.lblGrid_2_4.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_2_4.TabIndex = 18;
            this.lblGrid_2_4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_3_0
            // 
            this.lblGrid_3_0.BackColor = System.Drawing.Color.White;
            this.lblGrid_3_0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_3_0.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_3_0.Location = new System.Drawing.Point(110, 309);
            this.lblGrid_3_0.Name = "lblGrid_3_0";
            this.lblGrid_3_0.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_3_0.TabIndex = 19;
            this.lblGrid_3_0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_3_1
            // 
            this.lblGrid_3_1.BackColor = System.Drawing.Color.White;
            this.lblGrid_3_1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_3_1.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_3_1.Location = new System.Drawing.Point(165, 309);
            this.lblGrid_3_1.Name = "lblGrid_3_1";
            this.lblGrid_3_1.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_3_1.TabIndex = 20;
            this.lblGrid_3_1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_3_2
            // 
            this.lblGrid_3_2.BackColor = System.Drawing.Color.White;
            this.lblGrid_3_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_3_2.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_3_2.Location = new System.Drawing.Point(220, 309);
            this.lblGrid_3_2.Name = "lblGrid_3_2";
            this.lblGrid_3_2.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_3_2.TabIndex = 21;
            this.lblGrid_3_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_3_3
            // 
            this.lblGrid_3_3.BackColor = System.Drawing.Color.White;
            this.lblGrid_3_3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_3_3.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_3_3.Location = new System.Drawing.Point(275, 309);
            this.lblGrid_3_3.Name = "lblGrid_3_3";
            this.lblGrid_3_3.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_3_3.TabIndex = 22;
            this.lblGrid_3_3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_3_4
            // 
            this.lblGrid_3_4.BackColor = System.Drawing.Color.White;
            this.lblGrid_3_4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_3_4.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_3_4.Location = new System.Drawing.Point(330, 309);
            this.lblGrid_3_4.Name = "lblGrid_3_4";
            this.lblGrid_3_4.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_3_4.TabIndex = 23;
            this.lblGrid_3_4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_4_0
            // 
            this.lblGrid_4_0.BackColor = System.Drawing.Color.White;
            this.lblGrid_4_0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_4_0.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_4_0.Location = new System.Drawing.Point(110, 364);
            this.lblGrid_4_0.Name = "lblGrid_4_0";
            this.lblGrid_4_0.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_4_0.TabIndex = 24;
            this.lblGrid_4_0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_4_1
            // 
            this.lblGrid_4_1.BackColor = System.Drawing.Color.White;
            this.lblGrid_4_1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_4_1.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_4_1.Location = new System.Drawing.Point(165, 364);
            this.lblGrid_4_1.Name = "lblGrid_4_1";
            this.lblGrid_4_1.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_4_1.TabIndex = 25;
            this.lblGrid_4_1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_4_2
            // 
            this.lblGrid_4_2.BackColor = System.Drawing.Color.White;
            this.lblGrid_4_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_4_2.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_4_2.Location = new System.Drawing.Point(220, 364);
            this.lblGrid_4_2.Name = "lblGrid_4_2";
            this.lblGrid_4_2.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_4_2.TabIndex = 26;
            this.lblGrid_4_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_4_3
            // 
            this.lblGrid_4_3.BackColor = System.Drawing.Color.White;
            this.lblGrid_4_3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_4_3.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_4_3.Location = new System.Drawing.Point(275, 364);
            this.lblGrid_4_3.Name = "lblGrid_4_3";
            this.lblGrid_4_3.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_4_3.TabIndex = 27;
            this.lblGrid_4_3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_4_4
            // 
            this.lblGrid_4_4.BackColor = System.Drawing.Color.White;
            this.lblGrid_4_4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_4_4.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_4_4.Location = new System.Drawing.Point(330, 364);
            this.lblGrid_4_4.Name = "lblGrid_4_4";
            this.lblGrid_4_4.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_4_4.TabIndex = 28;
            this.lblGrid_4_4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_5_0
            // 
            this.lblGrid_5_0.BackColor = System.Drawing.Color.White;
            this.lblGrid_5_0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_5_0.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_5_0.Location = new System.Drawing.Point(110, 419);
            this.lblGrid_5_0.Name = "lblGrid_5_0";
            this.lblGrid_5_0.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_5_0.TabIndex = 29;
            this.lblGrid_5_0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_5_1
            // 
            this.lblGrid_5_1.BackColor = System.Drawing.Color.White;
            this.lblGrid_5_1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_5_1.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_5_1.Location = new System.Drawing.Point(165, 419);
            this.lblGrid_5_1.Name = "lblGrid_5_1";
            this.lblGrid_5_1.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_5_1.TabIndex = 30;
            this.lblGrid_5_1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_5_2
            // 
            this.lblGrid_5_2.BackColor = System.Drawing.Color.White;
            this.lblGrid_5_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_5_2.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_5_2.Location = new System.Drawing.Point(220, 419);
            this.lblGrid_5_2.Name = "lblGrid_5_2";
            this.lblGrid_5_2.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_5_2.TabIndex = 31;
            this.lblGrid_5_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_5_3
            // 
            this.lblGrid_5_3.BackColor = System.Drawing.Color.White;
            this.lblGrid_5_3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_5_3.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_5_3.Location = new System.Drawing.Point(275, 419);
            this.lblGrid_5_3.Name = "lblGrid_5_3";
            this.lblGrid_5_3.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_5_3.TabIndex = 32;
            this.lblGrid_5_3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrid_5_4
            // 
            this.lblGrid_5_4.BackColor = System.Drawing.Color.White;
            this.lblGrid_5_4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrid_5_4.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrid_5_4.Location = new System.Drawing.Point(330, 419);
            this.lblGrid_5_4.Name = "lblGrid_5_4";
            this.lblGrid_5_4.Size = new System.Drawing.Size(50, 50);
            this.lblGrid_5_4.TabIndex = 33;
            this.lblGrid_5_4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnKb_Q
            // 
            this.btnKb_Q.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_Q.FlatAppearance.BorderSize = 0;
            this.btnKb_Q.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_Q.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_Q.Location = new System.Drawing.Point(52, 524);
            this.btnKb_Q.Name = "btnKb_Q";
            this.btnKb_Q.Size = new System.Drawing.Size(35, 45);
            this.btnKb_Q.TabIndex = 34;
            this.btnKb_Q.TabStop = false;
            this.btnKb_Q.Text = "Q";
            this.btnKb_Q.UseVisualStyleBackColor = false;
            this.btnKb_Q.Click += new System.EventHandler(this.btnKb_Q_Click);
            // 
            // btnKb_W
            // 
            this.btnKb_W.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_W.FlatAppearance.BorderSize = 0;
            this.btnKb_W.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_W.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_W.Location = new System.Drawing.Point(92, 524);
            this.btnKb_W.Name = "btnKb_W";
            this.btnKb_W.Size = new System.Drawing.Size(35, 45);
            this.btnKb_W.TabIndex = 35;
            this.btnKb_W.TabStop = false;
            this.btnKb_W.Text = "W";
            this.btnKb_W.UseVisualStyleBackColor = false;
            this.btnKb_W.Click += new System.EventHandler(this.btnKb_W_Click);
            // 
            // btnKb_E
            // 
            this.btnKb_E.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_E.FlatAppearance.BorderSize = 0;
            this.btnKb_E.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_E.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_E.Location = new System.Drawing.Point(132, 524);
            this.btnKb_E.Name = "btnKb_E";
            this.btnKb_E.Size = new System.Drawing.Size(35, 45);
            this.btnKb_E.TabIndex = 36;
            this.btnKb_E.TabStop = false;
            this.btnKb_E.Text = "E";
            this.btnKb_E.UseVisualStyleBackColor = false;
            this.btnKb_E.Click += new System.EventHandler(this.btnKb_E_Click);
            // 
            // btnKb_R
            // 
            this.btnKb_R.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_R.FlatAppearance.BorderSize = 0;
            this.btnKb_R.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_R.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_R.Location = new System.Drawing.Point(172, 524);
            this.btnKb_R.Name = "btnKb_R";
            this.btnKb_R.Size = new System.Drawing.Size(35, 45);
            this.btnKb_R.TabIndex = 37;
            this.btnKb_R.TabStop = false;
            this.btnKb_R.Text = "R";
            this.btnKb_R.UseVisualStyleBackColor = false;
            this.btnKb_R.Click += new System.EventHandler(this.btnKb_R_Click);
            // 
            // btnKb_T
            // 
            this.btnKb_T.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_T.FlatAppearance.BorderSize = 0;
            this.btnKb_T.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_T.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_T.Location = new System.Drawing.Point(212, 524);
            this.btnKb_T.Name = "btnKb_T";
            this.btnKb_T.Size = new System.Drawing.Size(35, 45);
            this.btnKb_T.TabIndex = 38;
            this.btnKb_T.TabStop = false;
            this.btnKb_T.Text = "T";
            this.btnKb_T.UseVisualStyleBackColor = false;
            this.btnKb_T.Click += new System.EventHandler(this.btnKb_T_Click);
            // 
            // btnKb_Y
            // 
            this.btnKb_Y.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_Y.FlatAppearance.BorderSize = 0;
            this.btnKb_Y.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_Y.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_Y.Location = new System.Drawing.Point(252, 524);
            this.btnKb_Y.Name = "btnKb_Y";
            this.btnKb_Y.Size = new System.Drawing.Size(35, 45);
            this.btnKb_Y.TabIndex = 39;
            this.btnKb_Y.TabStop = false;
            this.btnKb_Y.Text = "Y";
            this.btnKb_Y.UseVisualStyleBackColor = false;
            this.btnKb_Y.Click += new System.EventHandler(this.btnKb_Y_Click);
            // 
            // btnKb_U
            // 
            this.btnKb_U.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_U.FlatAppearance.BorderSize = 0;
            this.btnKb_U.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_U.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_U.Location = new System.Drawing.Point(292, 524);
            this.btnKb_U.Name = "btnKb_U";
            this.btnKb_U.Size = new System.Drawing.Size(35, 45);
            this.btnKb_U.TabIndex = 40;
            this.btnKb_U.TabStop = false;
            this.btnKb_U.Text = "U";
            this.btnKb_U.UseVisualStyleBackColor = false;
            this.btnKb_U.Click += new System.EventHandler(this.btnKb_U_Click);
            // 
            // btnKb_I
            // 
            this.btnKb_I.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_I.FlatAppearance.BorderSize = 0;
            this.btnKb_I.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_I.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_I.Location = new System.Drawing.Point(332, 524);
            this.btnKb_I.Name = "btnKb_I";
            this.btnKb_I.Size = new System.Drawing.Size(35, 45);
            this.btnKb_I.TabIndex = 41;
            this.btnKb_I.TabStop = false;
            this.btnKb_I.Text = "I";
            this.btnKb_I.UseVisualStyleBackColor = false;
            this.btnKb_I.Click += new System.EventHandler(this.btnKb_I_Click);
            // 
            // btnKb_O
            // 
            this.btnKb_O.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_O.FlatAppearance.BorderSize = 0;
            this.btnKb_O.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_O.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_O.Location = new System.Drawing.Point(372, 524);
            this.btnKb_O.Name = "btnKb_O";
            this.btnKb_O.Size = new System.Drawing.Size(35, 45);
            this.btnKb_O.TabIndex = 42;
            this.btnKb_O.TabStop = false;
            this.btnKb_O.Text = "O";
            this.btnKb_O.UseVisualStyleBackColor = false;
            this.btnKb_O.Click += new System.EventHandler(this.btnKb_O_Click);
            // 
            // btnKb_P
            // 
            this.btnKb_P.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_P.FlatAppearance.BorderSize = 0;
            this.btnKb_P.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_P.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_P.Location = new System.Drawing.Point(412, 524);
            this.btnKb_P.Name = "btnKb_P";
            this.btnKb_P.Size = new System.Drawing.Size(35, 45);
            this.btnKb_P.TabIndex = 43;
            this.btnKb_P.TabStop = false;
            this.btnKb_P.Text = "P";
            this.btnKb_P.UseVisualStyleBackColor = false;
            this.btnKb_P.Click += new System.EventHandler(this.btnKb_P_Click);
            // 
            // btnKb_A
            // 
            this.btnKb_A.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_A.FlatAppearance.BorderSize = 0;
            this.btnKb_A.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_A.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_A.Location = new System.Drawing.Point(52, 574);
            this.btnKb_A.Name = "btnKb_A";
            this.btnKb_A.Size = new System.Drawing.Size(35, 45);
            this.btnKb_A.TabIndex = 44;
            this.btnKb_A.TabStop = false;
            this.btnKb_A.Text = "A";
            this.btnKb_A.UseVisualStyleBackColor = false;
            this.btnKb_A.Click += new System.EventHandler(this.btnKb_A_Click);
            // 
            // btnKb_S
            // 
            this.btnKb_S.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_S.FlatAppearance.BorderSize = 0;
            this.btnKb_S.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_S.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_S.Location = new System.Drawing.Point(92, 574);
            this.btnKb_S.Name = "btnKb_S";
            this.btnKb_S.Size = new System.Drawing.Size(35, 45);
            this.btnKb_S.TabIndex = 45;
            this.btnKb_S.TabStop = false;
            this.btnKb_S.Text = "S";
            this.btnKb_S.UseVisualStyleBackColor = false;
            this.btnKb_S.Click += new System.EventHandler(this.btnKb_S_Click);
            // 
            // btnKb_D
            // 
            this.btnKb_D.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_D.FlatAppearance.BorderSize = 0;
            this.btnKb_D.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_D.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_D.Location = new System.Drawing.Point(132, 574);
            this.btnKb_D.Name = "btnKb_D";
            this.btnKb_D.Size = new System.Drawing.Size(35, 45);
            this.btnKb_D.TabIndex = 46;
            this.btnKb_D.TabStop = false;
            this.btnKb_D.Text = "D";
            this.btnKb_D.UseVisualStyleBackColor = false;
            this.btnKb_D.Click += new System.EventHandler(this.btnKb_D_Click);
            // 
            // btnKb_F
            // 
            this.btnKb_F.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_F.FlatAppearance.BorderSize = 0;
            this.btnKb_F.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_F.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_F.Location = new System.Drawing.Point(172, 574);
            this.btnKb_F.Name = "btnKb_F";
            this.btnKb_F.Size = new System.Drawing.Size(35, 45);
            this.btnKb_F.TabIndex = 47;
            this.btnKb_F.TabStop = false;
            this.btnKb_F.Text = "F";
            this.btnKb_F.UseVisualStyleBackColor = false;
            this.btnKb_F.Click += new System.EventHandler(this.btnKb_F_Click);
            // 
            // btnKb_G
            // 
            this.btnKb_G.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_G.FlatAppearance.BorderSize = 0;
            this.btnKb_G.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_G.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_G.Location = new System.Drawing.Point(212, 574);
            this.btnKb_G.Name = "btnKb_G";
            this.btnKb_G.Size = new System.Drawing.Size(35, 45);
            this.btnKb_G.TabIndex = 48;
            this.btnKb_G.TabStop = false;
            this.btnKb_G.Text = "G";
            this.btnKb_G.UseVisualStyleBackColor = false;
            this.btnKb_G.Click += new System.EventHandler(this.btnKb_G_Click);
            // 
            // btnKb_H
            // 
            this.btnKb_H.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_H.FlatAppearance.BorderSize = 0;
            this.btnKb_H.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_H.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_H.Location = new System.Drawing.Point(252, 574);
            this.btnKb_H.Name = "btnKb_H";
            this.btnKb_H.Size = new System.Drawing.Size(35, 45);
            this.btnKb_H.TabIndex = 49;
            this.btnKb_H.TabStop = false;
            this.btnKb_H.Text = "H";
            this.btnKb_H.UseVisualStyleBackColor = false;
            this.btnKb_H.Click += new System.EventHandler(this.btnKb_H_Click);
            // 
            // btnKb_J
            // 
            this.btnKb_J.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_J.FlatAppearance.BorderSize = 0;
            this.btnKb_J.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_J.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_J.Location = new System.Drawing.Point(292, 574);
            this.btnKb_J.Name = "btnKb_J";
            this.btnKb_J.Size = new System.Drawing.Size(35, 45);
            this.btnKb_J.TabIndex = 50;
            this.btnKb_J.TabStop = false;
            this.btnKb_J.Text = "J";
            this.btnKb_J.UseVisualStyleBackColor = false;
            this.btnKb_J.Click += new System.EventHandler(this.btnKb_J_Click);
            // 
            // btnKb_K
            // 
            this.btnKb_K.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_K.FlatAppearance.BorderSize = 0;
            this.btnKb_K.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_K.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_K.Location = new System.Drawing.Point(332, 574);
            this.btnKb_K.Name = "btnKb_K";
            this.btnKb_K.Size = new System.Drawing.Size(35, 45);
            this.btnKb_K.TabIndex = 51;
            this.btnKb_K.TabStop = false;
            this.btnKb_K.Text = "K";
            this.btnKb_K.UseVisualStyleBackColor = false;
            this.btnKb_K.Click += new System.EventHandler(this.btnKb_K_Click);
            // 
            // btnKb_L
            // 
            this.btnKb_L.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_L.FlatAppearance.BorderSize = 0;
            this.btnKb_L.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_L.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_L.Location = new System.Drawing.Point(372, 574);
            this.btnKb_L.Name = "btnKb_L";
            this.btnKb_L.Size = new System.Drawing.Size(35, 45);
            this.btnKb_L.TabIndex = 52;
            this.btnKb_L.TabStop = false;
            this.btnKb_L.Text = "L";
            this.btnKb_L.UseVisualStyleBackColor = false;
            this.btnKb_L.Click += new System.EventHandler(this.btnKb_L_Click);
            // 
            // btnKb_C_cedilla
            // 
            this.btnKb_C_cedilla.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_C_cedilla.FlatAppearance.BorderSize = 0;
            this.btnKb_C_cedilla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_C_cedilla.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_C_cedilla.Location = new System.Drawing.Point(412, 574);
            this.btnKb_C_cedilla.Name = "btnKb_C_cedilla";
            this.btnKb_C_cedilla.Size = new System.Drawing.Size(35, 45);
            this.btnKb_C_cedilla.TabIndex = 53;
            this.btnKb_C_cedilla.TabStop = false;
            this.btnKb_C_cedilla.Text = "Ç";
            this.btnKb_C_cedilla.UseVisualStyleBackColor = false;
            this.btnKb_C_cedilla.Click += new System.EventHandler(this.btnKb_C_cedilla_Click);
            // 
            // btnKb_ENTER
            // 
            this.btnKb_ENTER.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_ENTER.FlatAppearance.BorderSize = 0;
            this.btnKb_ENTER.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_ENTER.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_ENTER.Location = new System.Drawing.Point(42, 624);
            this.btnKb_ENTER.Name = "btnKb_ENTER";
            this.btnKb_ENTER.Size = new System.Drawing.Size(50, 45);
            this.btnKb_ENTER.TabIndex = 54;
            this.btnKb_ENTER.TabStop = false;
            resources.ApplyResources(this.btnKb_ENTER, "btnKb_ENTER");
            this.btnKb_ENTER.UseVisualStyleBackColor = false;
            this.btnKb_ENTER.Click += new System.EventHandler(this.btnKb_ENTER_Click);
            // 
            // btnKb_Z
            // 
            this.btnKb_Z.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_Z.FlatAppearance.BorderSize = 0;
            this.btnKb_Z.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_Z.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_Z.Location = new System.Drawing.Point(97, 624);
            this.btnKb_Z.Name = "btnKb_Z";
            this.btnKb_Z.Size = new System.Drawing.Size(35, 45);
            this.btnKb_Z.TabIndex = 55;
            this.btnKb_Z.TabStop = false;
            this.btnKb_Z.Text = "Z";
            this.btnKb_Z.UseVisualStyleBackColor = false;
            this.btnKb_Z.Click += new System.EventHandler(this.btnKb_Z_Click);
            // 
            // btnKb_X
            // 
            this.btnKb_X.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_X.FlatAppearance.BorderSize = 0;
            this.btnKb_X.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_X.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_X.Location = new System.Drawing.Point(137, 624);
            this.btnKb_X.Name = "btnKb_X";
            this.btnKb_X.Size = new System.Drawing.Size(35, 45);
            this.btnKb_X.TabIndex = 56;
            this.btnKb_X.TabStop = false;
            this.btnKb_X.Text = "X";
            this.btnKb_X.UseVisualStyleBackColor = false;
            this.btnKb_X.Click += new System.EventHandler(this.btnKb_X_Click);
            // 
            // btnKb_C
            // 
            this.btnKb_C.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_C.FlatAppearance.BorderSize = 0;
            this.btnKb_C.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_C.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_C.Location = new System.Drawing.Point(177, 624);
            this.btnKb_C.Name = "btnKb_C";
            this.btnKb_C.Size = new System.Drawing.Size(35, 45);
            this.btnKb_C.TabIndex = 57;
            this.btnKb_C.TabStop = false;
            this.btnKb_C.Text = "C";
            this.btnKb_C.UseVisualStyleBackColor = false;
            this.btnKb_C.Click += new System.EventHandler(this.btnKb_C_Click);
            // 
            // btnKb_V
            // 
            this.btnKb_V.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_V.FlatAppearance.BorderSize = 0;
            this.btnKb_V.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_V.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_V.Location = new System.Drawing.Point(217, 624);
            this.btnKb_V.Name = "btnKb_V";
            this.btnKb_V.Size = new System.Drawing.Size(35, 45);
            this.btnKb_V.TabIndex = 58;
            this.btnKb_V.TabStop = false;
            this.btnKb_V.Text = "V";
            this.btnKb_V.UseVisualStyleBackColor = false;
            this.btnKb_V.Click += new System.EventHandler(this.btnKb_V_Click);
            // 
            // btnKb_B
            // 
            this.btnKb_B.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_B.FlatAppearance.BorderSize = 0;
            this.btnKb_B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_B.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_B.Location = new System.Drawing.Point(257, 624);
            this.btnKb_B.Name = "btnKb_B";
            this.btnKb_B.Size = new System.Drawing.Size(35, 45);
            this.btnKb_B.TabIndex = 59;
            this.btnKb_B.TabStop = false;
            this.btnKb_B.Text = "B";
            this.btnKb_B.UseVisualStyleBackColor = false;
            this.btnKb_B.Click += new System.EventHandler(this.btnKb_B_Click);
            // 
            // btnKb_N
            // 
            this.btnKb_N.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_N.FlatAppearance.BorderSize = 0;
            this.btnKb_N.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_N.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_N.Location = new System.Drawing.Point(297, 624);
            this.btnKb_N.Name = "btnKb_N";
            this.btnKb_N.Size = new System.Drawing.Size(35, 45);
            this.btnKb_N.TabIndex = 60;
            this.btnKb_N.TabStop = false;
            this.btnKb_N.Text = "N";
            this.btnKb_N.UseVisualStyleBackColor = false;
            this.btnKb_N.Click += new System.EventHandler(this.btnKb_N_Click);
            // 
            // btnKb_M
            // 
            this.btnKb_M.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_M.FlatAppearance.BorderSize = 0;
            this.btnKb_M.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_M.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_M.Location = new System.Drawing.Point(337, 624);
            this.btnKb_M.Name = "btnKb_M";
            this.btnKb_M.Size = new System.Drawing.Size(35, 45);
            this.btnKb_M.TabIndex = 61;
            this.btnKb_M.TabStop = false;
            this.btnKb_M.Text = "M";
            this.btnKb_M.UseVisualStyleBackColor = false;
            this.btnKb_M.Click += new System.EventHandler(this.btnKb_M_Click);
            // 
            // btnKb_BACK
            // 
            this.btnKb_BACK.BackColor = System.Drawing.Color.LightGray;
            this.btnKb_BACK.FlatAppearance.BorderSize = 0;
            this.btnKb_BACK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKb_BACK.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnKb_BACK.Location = new System.Drawing.Point(377, 624);
            this.btnKb_BACK.Name = "btnKb_BACK";
            this.btnKb_BACK.Size = new System.Drawing.Size(50, 45);
            this.btnKb_BACK.TabIndex = 62;
            this.btnKb_BACK.TabStop = false;
            this.btnKb_BACK.Text = "⌫";
            this.btnKb_BACK.UseVisualStyleBackColor = false;
            this.btnKb_BACK.Click += new System.EventHandler(this.btnKb_BACK_Click);
            // 
            // helpProvider1
            //
            this.helpProvider1.HelpNamespace = System.IO.Path.Combine(
                System.Windows.Forms.Application.StartupPath, "Help", "help.html");
            this.helpProvider1.SetShowHelp(this.btnHelp, true);
            this.helpProvider1.SetShowHelp(this.btnStats, true);
            this.helpProvider1.SetShowHelp(this.btnNewGame, true);
            this.helpProvider1.SetHelpString(this.btnHelp, "Mostra les regles del joc Wordle.");
            this.helpProvider1.SetHelpString(this.btnStats, "Mostra les estadístiques de la partida.");
            this.helpProvider1.SetHelpString(this.btnNewGame, "Inicia una nova partida introduint una paraula secreta.");
            //
            // toolTip1
            //
            this.toolTip1.AutoPopDelay = 5000;
            this.toolTip1.InitialDelay = 500;
            this.toolTip1.ReshowDelay = 100;
            this.toolTip1.SetToolTip(this.btnHelp, "Mostra les regles del joc");
            this.toolTip1.SetToolTip(this.btnStats, "Mostra les estadístiques de la partida");
            this.toolTip1.SetToolTip(this.btnNewGame, "Inicia una nova partida amb una paraula nova");
            this.toolTip1.SetToolTip(this.btnKb_ENTER, "Confirma la paraula introduïda (també: tecla Enter)");
            this.toolTip1.SetToolTip(this.btnKb_BACK, "Esborra l'última lletra (també: tecla Retrocés)");
            this.toolTip1.SetToolTip(this.lblTitle, "Wordle - Endevina la paraula de 5 lletres en 6 intents");
            //
            // mnuAjuda
            //
            this.mnuAjuda.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnuAjudaObrir, this.mnuAjudaFAQ, this.mnuAjudaSep, this.mnuAjudaQuant });
            this.mnuAjuda.Name = "mnuAjuda";
            this.mnuAjuda.Text = "Ajuda";
            //
            // mnuAjudaObrir
            //
            this.mnuAjudaObrir.Name = "mnuAjudaObrir";
            this.mnuAjudaObrir.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.mnuAjudaObrir.ShowShortcutKeys = true;
            this.mnuAjudaObrir.Text = "Obrir ajuda";
            this.mnuAjudaObrir.Click += new System.EventHandler(this.mnuAjudaObrir_Click);
            //
            // mnuAjudaFAQ
            //
            this.mnuAjudaFAQ.Name = "mnuAjudaFAQ";
            this.mnuAjudaFAQ.Text = "Preguntes freqüents";
            this.mnuAjudaFAQ.Click += new System.EventHandler(this.mnuAjudaFAQ_Click);
            //
            // mnuAjudaSep
            //
            this.mnuAjudaSep.Name = "mnuAjudaSep";
            //
            // mnuAjudaQuant
            //
            this.mnuAjudaQuant.Name = "mnuAjudaQuant";
            this.mnuAjudaQuant.Text = "Quant a Wordle...";
            this.mnuAjudaQuant.Click += new System.EventHandler(this.mnuAjudaQuant_Click);
            //
            // menuStrip
            //
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuIdioma, this.mnuAjuda });
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(500, 24);
            this.menuStrip.TabIndex = 63;
            resources.ApplyResources(this.menuStrip, "menuStrip");
            // 
            // mnuIdioma
            // 
            this.mnuIdioma.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuCatala, this.mnuCastella, this.mnuAngles, this.mnuFrances, this.mnuAlemany });
            this.mnuIdioma.Name = "mnuIdioma";
            resources.ApplyResources(this.mnuIdioma, "mnuIdioma");
            // 
            // mnuCatala
            // 
            this.mnuCatala.Name = "mnuCatala";
            resources.ApplyResources(this.mnuCatala, "mnuCatala");
            this.mnuCatala.Click += new System.EventHandler(this.mnuCatala_Click);
            // 
            // mnuCastella
            // 
            this.mnuCastella.Name = "mnuCastella";
            resources.ApplyResources(this.mnuCastella, "mnuCastella");
            this.mnuCastella.Click += new System.EventHandler(this.mnuCastella_Click);
            // 
            // mnuAngles
            // 
            this.mnuAngles.Name = "mnuAngles";
            resources.ApplyResources(this.mnuAngles, "mnuAngles");
            this.mnuAngles.Click += new System.EventHandler(this.mnuAngles_Click);
            // 
            // mnuFrances
            // 
            this.mnuFrances.Name = "mnuFrances";
            resources.ApplyResources(this.mnuFrances, "mnuFrances");
            this.mnuFrances.Click += new System.EventHandler(this.mnuFrances_Click);
            // 
            // mnuAlemany
            // 
            this.mnuAlemany.Name = "mnuAlemany";
            resources.ApplyResources(this.mnuAlemany, "mnuAlemany");
            this.mnuAlemany.Click += new System.EventHandler(this.mnuAlemany_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(500, 774);
            this.Controls.Add(this.lblGrid_0_0);
            this.Controls.Add(this.lblGrid_0_1);
            this.Controls.Add(this.lblGrid_0_2);
            this.Controls.Add(this.lblGrid_0_3);
            this.Controls.Add(this.lblGrid_0_4);
            this.Controls.Add(this.lblGrid_1_0);
            this.Controls.Add(this.lblGrid_1_1);
            this.Controls.Add(this.lblGrid_1_2);
            this.Controls.Add(this.lblGrid_1_3);
            this.Controls.Add(this.lblGrid_1_4);
            this.Controls.Add(this.lblGrid_2_0);
            this.Controls.Add(this.lblGrid_2_1);
            this.Controls.Add(this.lblGrid_2_2);
            this.Controls.Add(this.lblGrid_2_3);
            this.Controls.Add(this.lblGrid_2_4);
            this.Controls.Add(this.lblGrid_3_0);
            this.Controls.Add(this.lblGrid_3_1);
            this.Controls.Add(this.lblGrid_3_2);
            this.Controls.Add(this.lblGrid_3_3);
            this.Controls.Add(this.lblGrid_3_4);
            this.Controls.Add(this.lblGrid_4_0);
            this.Controls.Add(this.lblGrid_4_1);
            this.Controls.Add(this.lblGrid_4_2);
            this.Controls.Add(this.lblGrid_4_3);
            this.Controls.Add(this.lblGrid_4_4);
            this.Controls.Add(this.lblGrid_5_0);
            this.Controls.Add(this.lblGrid_5_1);
            this.Controls.Add(this.lblGrid_5_2);
            this.Controls.Add(this.lblGrid_5_3);
            this.Controls.Add(this.lblGrid_5_4);
            this.Controls.Add(this.btnKb_Q);
            this.Controls.Add(this.btnKb_W);
            this.Controls.Add(this.btnKb_E);
            this.Controls.Add(this.btnKb_R);
            this.Controls.Add(this.btnKb_T);
            this.Controls.Add(this.btnKb_Y);
            this.Controls.Add(this.btnKb_U);
            this.Controls.Add(this.btnKb_I);
            this.Controls.Add(this.btnKb_O);
            this.Controls.Add(this.btnKb_P);
            this.Controls.Add(this.btnKb_A);
            this.Controls.Add(this.btnKb_S);
            this.Controls.Add(this.btnKb_D);
            this.Controls.Add(this.btnKb_F);
            this.Controls.Add(this.btnKb_G);
            this.Controls.Add(this.btnKb_H);
            this.Controls.Add(this.btnKb_J);
            this.Controls.Add(this.btnKb_K);
            this.Controls.Add(this.btnKb_L);
            this.Controls.Add(this.btnKb_C_cedilla);
            this.Controls.Add(this.btnKb_ENTER);
            this.Controls.Add(this.btnKb_Z);
            this.Controls.Add(this.btnKb_X);
            this.Controls.Add(this.btnKb_C);
            this.Controls.Add(this.btnKb_V);
            this.Controls.Add(this.btnKb_B);
            this.Controls.Add(this.btnKb_N);
            this.Controls.Add(this.btnKb_M);
            this.Controls.Add(this.btnKb_BACK);
            this.Controls.Add(this.btnNewGame);
            this.Controls.Add(this.btnStats);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnHelp);
            this.Controls.Add(this.menuStrip);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MainMenuStrip = this.menuStrip;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            resources.ApplyResources(this, "$this");
            this.Shown += new System.EventHandler(this.Form1_Shown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Form1_KeyPress);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Button btnHelp;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnStats;
        private System.Windows.Forms.Button btnNewGame;
        private System.Windows.Forms.Label lblGrid_0_0;
        private System.Windows.Forms.Label lblGrid_0_1;
        private System.Windows.Forms.Label lblGrid_0_2;
        private System.Windows.Forms.Label lblGrid_0_3;
        private System.Windows.Forms.Label lblGrid_0_4;
        private System.Windows.Forms.Label lblGrid_1_0;
        private System.Windows.Forms.Label lblGrid_1_1;
        private System.Windows.Forms.Label lblGrid_1_2;
        private System.Windows.Forms.Label lblGrid_1_3;
        private System.Windows.Forms.Label lblGrid_1_4;
        private System.Windows.Forms.Label lblGrid_2_0;
        private System.Windows.Forms.Label lblGrid_2_1;
        private System.Windows.Forms.Label lblGrid_2_2;
        private System.Windows.Forms.Label lblGrid_2_3;
        private System.Windows.Forms.Label lblGrid_2_4;
        private System.Windows.Forms.Label lblGrid_3_0;
        private System.Windows.Forms.Label lblGrid_3_1;
        private System.Windows.Forms.Label lblGrid_3_2;
        private System.Windows.Forms.Label lblGrid_3_3;
        private System.Windows.Forms.Label lblGrid_3_4;
        private System.Windows.Forms.Label lblGrid_4_0;
        private System.Windows.Forms.Label lblGrid_4_1;
        private System.Windows.Forms.Label lblGrid_4_2;
        private System.Windows.Forms.Label lblGrid_4_3;
        private System.Windows.Forms.Label lblGrid_4_4;
        private System.Windows.Forms.Label lblGrid_5_0;
        private System.Windows.Forms.Label lblGrid_5_1;
        private System.Windows.Forms.Label lblGrid_5_2;
        private System.Windows.Forms.Label lblGrid_5_3;
        private System.Windows.Forms.Label lblGrid_5_4;
        private System.Windows.Forms.Button btnKb_Q;
        private System.Windows.Forms.Button btnKb_W;
        private System.Windows.Forms.Button btnKb_E;
        private System.Windows.Forms.Button btnKb_R;
        private System.Windows.Forms.Button btnKb_T;
        private System.Windows.Forms.Button btnKb_Y;
        private System.Windows.Forms.Button btnKb_U;
        private System.Windows.Forms.Button btnKb_I;
        private System.Windows.Forms.Button btnKb_O;
        private System.Windows.Forms.Button btnKb_P;
        private System.Windows.Forms.Button btnKb_A;
        private System.Windows.Forms.Button btnKb_S;
        private System.Windows.Forms.Button btnKb_D;
        private System.Windows.Forms.Button btnKb_F;
        private System.Windows.Forms.Button btnKb_G;
        private System.Windows.Forms.Button btnKb_H;
        private System.Windows.Forms.Button btnKb_J;
        private System.Windows.Forms.Button btnKb_K;
        private System.Windows.Forms.Button btnKb_L;
        private System.Windows.Forms.Button btnKb_C_cedilla;
        private System.Windows.Forms.Button btnKb_ENTER;
        private System.Windows.Forms.Button btnKb_Z;
        private System.Windows.Forms.Button btnKb_X;
        private System.Windows.Forms.Button btnKb_C;
        private System.Windows.Forms.Button btnKb_V;
        private System.Windows.Forms.Button btnKb_B;
        private System.Windows.Forms.Button btnKb_N;
        private System.Windows.Forms.Button btnKb_M;
        private System.Windows.Forms.Button btnKb_BACK;
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem mnuIdioma;
        private System.Windows.Forms.ToolStripMenuItem mnuCatala;
        private System.Windows.Forms.ToolStripMenuItem mnuCastella;
        private System.Windows.Forms.ToolStripMenuItem mnuAngles;
        private System.Windows.Forms.ToolStripMenuItem mnuFrances;
        private System.Windows.Forms.ToolStripMenuItem mnuAlemany;
        private System.Windows.Forms.HelpProvider helpProvider1;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.ToolStripMenuItem mnuAjuda;
        private System.Windows.Forms.ToolStripMenuItem mnuAjudaObrir;
        private System.Windows.Forms.ToolStripMenuItem mnuAjudaFAQ;
        private System.Windows.Forms.ToolStripSeparator mnuAjudaSep;
        private System.Windows.Forms.ToolStripMenuItem mnuAjudaQuant;
    }
}
