namespace WordleApp.Forms
{
    partial class FaqForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.rtbFaq = new System.Windows.Forms.RichTextBox();
            this.btnTancar = new System.Windows.Forms.Button();
            this.lblTitol = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lblTitol
            this.lblTitol.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitol.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitol.ForeColor = System.Drawing.Color.FromArgb(44, 123, 229);
            this.lblTitol.Location = new System.Drawing.Point(0, 0);
            this.lblTitol.Name = "lblTitol";
            this.lblTitol.Padding = new System.Windows.Forms.Padding(10, 10, 10, 6);
            this.lblTitol.Size = new System.Drawing.Size(640, 50);
            this.lblTitol.TabIndex = 0;
            this.lblTitol.Text = "❓ Preguntes Freqüents (FAQ)";

            // rtbFaq
            this.rtbFaq.BackColor = System.Drawing.Color.White;
            this.rtbFaq.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbFaq.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rtbFaq.Location = new System.Drawing.Point(12, 60);
            this.rtbFaq.Name = "rtbFaq";
            this.rtbFaq.ReadOnly = true;
            this.rtbFaq.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtbFaq.Size = new System.Drawing.Size(616, 430);
            this.rtbFaq.TabIndex = 1;
            this.rtbFaq.TabStop = false;
            this.rtbFaq.Text = "";

            // btnTancar
            this.btnTancar.BackColor = System.Drawing.Color.FromArgb(44, 123, 229);
            this.btnTancar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTancar.FlatAppearance.BorderSize = 0;
            this.btnTancar.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnTancar.ForeColor = System.Drawing.Color.White;
            this.btnTancar.Location = new System.Drawing.Point(270, 504);
            this.btnTancar.Name = "btnTancar";
            this.btnTancar.Size = new System.Drawing.Size(100, 34);
            this.btnTancar.TabIndex = 2;
            this.btnTancar.Text = "Tancar";
            this.btnTancar.UseVisualStyleBackColor = false;
            this.btnTancar.Click += new System.EventHandler(this.btnTancar_Click);

            // FaqForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(640, 550);
            this.Controls.Add(this.lblTitol);
            this.Controls.Add(this.rtbFaq);
            this.Controls.Add(this.btnTancar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FaqForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Preguntes Freqüents (FAQ)";
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.RichTextBox rtbFaq;
        private System.Windows.Forms.Button btnTancar;
        private System.Windows.Forms.Label lblTitol;
    }
}
