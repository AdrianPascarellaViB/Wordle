namespace WordleApp.Forms
{
    partial class StatsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StatsForm));
            this.lblTitle = new System.Windows.Forms.Label();
            this.tlpStats = new System.Windows.Forms.TableLayoutPanel();
            this.lblJugadesVal = new System.Windows.Forms.Label();
            this.lblExitsVal = new System.Windows.Forms.Label();
            this.lblRatxaActVal = new System.Windows.Forms.Label();
            this.lblRatxaMaxVal = new System.Windows.Forms.Label();
            this.lblJugadesDesc = new System.Windows.Forms.Label();
            this.lblExitsDesc = new System.Windows.Forms.Label();
            this.lblRatxaActDesc = new System.Windows.Forms.Label();
            this.lblRatxaMaxDesc = new System.Windows.Forms.Label();
            this.btnShare = new System.Windows.Forms.Button();
            this.tlpStats.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(0, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(380, 30);
            this.lblTitle.TabIndex = 0;
            resources.ApplyResources(this.lblTitle, "lblTitle");
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tlpStats
            // 
            this.tlpStats.ColumnCount = 4;
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.Controls.Add(this.lblJugadesVal, 0, 0);
            this.tlpStats.Controls.Add(this.lblExitsVal, 1, 0);
            this.tlpStats.Controls.Add(this.lblRatxaActVal, 2, 0);
            this.tlpStats.Controls.Add(this.lblRatxaMaxVal, 3, 0);
            this.tlpStats.Controls.Add(this.lblJugadesDesc, 0, 1);
            this.tlpStats.Controls.Add(this.lblExitsDesc, 1, 1);
            this.tlpStats.Controls.Add(this.lblRatxaActDesc, 2, 1);
            this.tlpStats.Controls.Add(this.lblRatxaMaxDesc, 3, 1);
            this.tlpStats.Location = new System.Drawing.Point(20, 70);
            this.tlpStats.Name = "tlpStats";
            this.tlpStats.RowCount = 2;
            this.tlpStats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tlpStats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpStats.Size = new System.Drawing.Size(340, 90);
            this.tlpStats.TabIndex = 1;
            // 
            // lblJugadesVal
            // 
            this.lblJugadesVal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblJugadesVal.Font = new System.Drawing.Font("Arial", 20F, System.Drawing.FontStyle.Bold);
            this.lblJugadesVal.Location = new System.Drawing.Point(3, 0);
            this.lblJugadesVal.Name = "lblJugadesVal";
            this.lblJugadesVal.Size = new System.Drawing.Size(79, 54);
            this.lblJugadesVal.TabIndex = 0;
            this.lblJugadesVal.Text = "0";
            this.lblJugadesVal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblExitsVal
            // 
            this.lblExitsVal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblExitsVal.Font = new System.Drawing.Font("Arial", 20F, System.Drawing.FontStyle.Bold);
            this.lblExitsVal.Location = new System.Drawing.Point(88, 0);
            this.lblExitsVal.Name = "lblExitsVal";
            this.lblExitsVal.Size = new System.Drawing.Size(79, 54);
            this.lblExitsVal.TabIndex = 1;
            this.lblExitsVal.Text = "0";
            this.lblExitsVal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblRatxaActVal
            // 
            this.lblRatxaActVal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRatxaActVal.Font = new System.Drawing.Font("Arial", 20F, System.Drawing.FontStyle.Bold);
            this.lblRatxaActVal.Location = new System.Drawing.Point(173, 0);
            this.lblRatxaActVal.Name = "lblRatxaActVal";
            this.lblRatxaActVal.Size = new System.Drawing.Size(79, 54);
            this.lblRatxaActVal.TabIndex = 2;
            this.lblRatxaActVal.Text = "0";
            this.lblRatxaActVal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblRatxaMaxVal
            // 
            this.lblRatxaMaxVal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRatxaMaxVal.Font = new System.Drawing.Font("Arial", 20F, System.Drawing.FontStyle.Bold);
            this.lblRatxaMaxVal.Location = new System.Drawing.Point(258, 0);
            this.lblRatxaMaxVal.Name = "lblRatxaMaxVal";
            this.lblRatxaMaxVal.Size = new System.Drawing.Size(79, 54);
            this.lblRatxaMaxVal.TabIndex = 3;
            this.lblRatxaMaxVal.Text = "0";
            this.lblRatxaMaxVal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblJugadesDesc
            // 
            this.lblJugadesDesc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblJugadesDesc.Font = new System.Drawing.Font("Arial", 8F);
            this.lblJugadesDesc.ForeColor = System.Drawing.Color.DimGray;
            this.lblJugadesDesc.Location = new System.Drawing.Point(3, 54);
            this.lblJugadesDesc.Name = "lblJugadesDesc";
            this.lblJugadesDesc.Size = new System.Drawing.Size(79, 36);
            this.lblJugadesDesc.TabIndex = 4;
            resources.ApplyResources(this.lblJugadesDesc, "lblJugadesDesc");
            this.lblJugadesDesc.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblExitsDesc
            // 
            this.lblExitsDesc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblExitsDesc.Font = new System.Drawing.Font("Arial", 8F);
            this.lblExitsDesc.ForeColor = System.Drawing.Color.DimGray;
            this.lblExitsDesc.Location = new System.Drawing.Point(88, 54);
            this.lblExitsDesc.Name = "lblExitsDesc";
            this.lblExitsDesc.Size = new System.Drawing.Size(79, 36);
            this.lblExitsDesc.TabIndex = 5;
            resources.ApplyResources(this.lblExitsDesc, "lblExitsDesc");
            this.lblExitsDesc.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblRatxaActDesc
            // 
            this.lblRatxaActDesc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRatxaActDesc.Font = new System.Drawing.Font("Arial", 8F);
            this.lblRatxaActDesc.ForeColor = System.Drawing.Color.DimGray;
            this.lblRatxaActDesc.Location = new System.Drawing.Point(173, 54);
            this.lblRatxaActDesc.Name = "lblRatxaActDesc";
            this.lblRatxaActDesc.Size = new System.Drawing.Size(79, 36);
            this.lblRatxaActDesc.TabIndex = 6;
            resources.ApplyResources(this.lblRatxaActDesc, "lblRatxaActDesc");
            this.lblRatxaActDesc.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblRatxaMaxDesc
            // 
            this.lblRatxaMaxDesc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRatxaMaxDesc.Font = new System.Drawing.Font("Arial", 8F);
            this.lblRatxaMaxDesc.ForeColor = System.Drawing.Color.DimGray;
            this.lblRatxaMaxDesc.Location = new System.Drawing.Point(258, 54);
            this.lblRatxaMaxDesc.Name = "lblRatxaMaxDesc";
            this.lblRatxaMaxDesc.Size = new System.Drawing.Size(79, 36);
            this.lblRatxaMaxDesc.TabIndex = 7;
            resources.ApplyResources(this.lblRatxaMaxDesc, "lblRatxaMaxDesc");
            this.lblRatxaMaxDesc.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnShare
            // 
            this.btnShare.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnShare.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShare.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.btnShare.ForeColor = System.Drawing.Color.White;
            this.btnShare.Location = new System.Drawing.Point(90, 180);
            this.btnShare.Name = "btnShare";
            this.btnShare.Size = new System.Drawing.Size(200, 40);
            this.btnShare.TabIndex = 2;
            resources.ApplyResources(this.btnShare, "btnShare");
            this.btnShare.UseVisualStyleBackColor = false;
            this.btnShare.Click += new System.EventHandler(this.BtnShare_Click);
            // 
            // StatsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(384, 261);
            this.Controls.Add(this.btnShare);
            this.Controls.Add(this.tlpStats);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "StatsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            resources.ApplyResources(this, "$this");
            this.tlpStats.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TableLayoutPanel tlpStats;
        private System.Windows.Forms.Label lblJugadesVal;
        private System.Windows.Forms.Label lblExitsVal;
        private System.Windows.Forms.Label lblRatxaActVal;
        private System.Windows.Forms.Label lblRatxaMaxVal;
        private System.Windows.Forms.Label lblJugadesDesc;
        private System.Windows.Forms.Label lblExitsDesc;
        private System.Windows.Forms.Label lblRatxaActDesc;
        private System.Windows.Forms.Label lblRatxaMaxDesc;
        private System.Windows.Forms.Button btnShare;
    }
}
