namespace SenAgriculture.Views
{
    partial class frmClient
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.pnlTitre = new System.Windows.Forms.Panel();
            this.lblTitre = new System.Windows.Forms.Label();
            this.pnlGauche = new System.Windows.Forms.Panel();
            this.dgClient = new System.Windows.Forms.DataGridView();
            this.txtNom = new System.Windows.Forms.TextBox(); this.txtIdentifiant = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox(); this.txtTel = new System.Windows.Forms.TextBox();
            this.txtAdresse = new System.Windows.Forms.TextBox(); this.txtProfession = new System.Windows.Forms.TextBox();
            this.btnAjouter = new System.Windows.Forms.Button(); this.btnModifier = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button(); this.btnSelectionner = new System.Windows.Forms.Button();
            this.btnEffacer = new System.Windows.Forms.Button();
            var lblNom = new System.Windows.Forms.Label(); var lblIdent = new System.Windows.Forms.Label();
            var lblEmail = new System.Windows.Forms.Label(); var lblTel = new System.Windows.Forms.Label();
            var lblAdresse = new System.Windows.Forms.Label(); var lblProf = new System.Windows.Forms.Label();

            this.pnlTitre.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.pnlTitre.Controls.Add(this.lblTitre);
            this.pnlTitre.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitre.Height = 55;
            this.lblTitre.Text = "👤  Gestion des Clients";
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.White;
            this.lblTitre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitre.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);

            this.pnlGauche.BackColor = System.Drawing.Color.White;
            this.pnlGauche.Location = new System.Drawing.Point(0, 55);
            this.pnlGauche.Size = new System.Drawing.Size(300, 545);

            var fields = new[] {
                new { Lbl = lblNom, Txt = txtNom, Label = "Nom complet *", Y = 20 },
                new { Lbl = lblIdent, Txt = txtIdentifiant, Label = "Identifiant *", Y = 80 },
                new { Lbl = lblEmail, Txt = txtEmail, Label = "Email", Y = 140 },
                new { Lbl = lblTel, Txt = txtTel, Label = "Téléphone", Y = 200 },
                new { Lbl = lblAdresse, Txt = txtAdresse, Label = "Adresse", Y = 260 },
                new { Lbl = lblProf, Txt = txtProfession, Label = "Profession", Y = 320 },
            };
            foreach (var f in fields)
            {
                f.Lbl.Text = f.Label; f.Lbl.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
                f.Lbl.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34); f.Lbl.Location = new System.Drawing.Point(20, f.Y); f.Lbl.Size = new System.Drawing.Size(260, 20);
                f.Txt.Location = new System.Drawing.Point(20, f.Y + 22); f.Txt.Size = new System.Drawing.Size(260, 28); f.Txt.Font = new System.Drawing.Font("Segoe UI", 10);
                this.pnlGauche.Controls.Add(f.Lbl); this.pnlGauche.Controls.Add(f.Txt);
            }

            int y = 385;
            this.btnSelectionner.Text = "◀ Sélectionner"; this.btnSelectionner.Location = new System.Drawing.Point(20, y); this.btnSelectionner.Size = new System.Drawing.Size(260, 32); this.btnSelectionner.Click += new System.EventHandler(this.btnSelectionner_Click); y += 37;
            this.btnAjouter.Text = "➕ Ajouter"; this.btnAjouter.Location = new System.Drawing.Point(20, y); this.btnAjouter.Size = new System.Drawing.Size(260, 32); this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click); y += 37;
            this.btnModifier.Text = "✏️ Modifier"; this.btnModifier.Location = new System.Drawing.Point(20, y); this.btnModifier.Size = new System.Drawing.Size(260, 32); this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click); y += 37;
            this.btnSupprimer.Text = "🗑️ Supprimer"; this.btnSupprimer.Location = new System.Drawing.Point(20, y); this.btnSupprimer.Size = new System.Drawing.Size(260, 32); this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click); y += 37;
            this.btnEffacer.Text = "🔄 Effacer"; this.btnEffacer.Location = new System.Drawing.Point(20, y); this.btnEffacer.Size = new System.Drawing.Size(260, 32); this.btnEffacer.Click += new System.EventHandler(this.btnEffacer_Click);
            foreach (var btn in new[] { btnSelectionner, btnAjouter, btnModifier, btnSupprimer, btnEffacer })
                this.pnlGauche.Controls.Add(btn);

            this.dgClient.Location = new System.Drawing.Point(310, 65);
            this.dgClient.Size = new System.Drawing.Size(880, 535);
            this.dgClient.Name = "dgClient";
            this.dgClient.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 600);
            this.Controls.Add(this.pnlTitre); this.Controls.Add(this.pnlGauche); this.Controls.Add(this.dgClient);
            this.ControlBox = false; this.Font = new System.Drawing.Font("Segoe UI", 9);
            this.Name = "frmClient"; this.Text = "Clients";
            this.Load += new System.EventHandler(this.frmClient_Load);
        }

        private System.Windows.Forms.Panel pnlTitre; private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Panel pnlGauche;
        private System.Windows.Forms.TextBox txtNom, txtIdentifiant, txtEmail, txtTel, txtAdresse, txtProfession;
        private System.Windows.Forms.Button btnAjouter, btnModifier, btnSupprimer, btnSelectionner, btnEffacer;
        private System.Windows.Forms.DataGridView dgClient;
    }
}
