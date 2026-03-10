namespace SenAgriculture.Views.Personnes
{
    partial class frmFacilitateur
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.pnlTitre = new System.Windows.Forms.Panel(); this.lblTitre = new System.Windows.Forms.Label();
            this.pnlGauche = new System.Windows.Forms.Panel();
            this.dgFacilitateur = new System.Windows.Forms.DataGridView();
            this.txtNom = new System.Windows.Forms.TextBox(); this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtTel = new System.Windows.Forms.TextBox(); this.txtAdresse = new System.Windows.Forms.TextBox();
            this.txtOrganisation = new System.Windows.Forms.TextBox();
            this.btnSelectionner = new System.Windows.Forms.Button(); this.btnAjouter = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button(); this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnEffacer = new System.Windows.Forms.Button();

            this.pnlTitre.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.pnlTitre.Controls.Add(this.lblTitre); this.pnlTitre.Dock = System.Windows.Forms.DockStyle.Top; this.pnlTitre.Height = 55;
            this.lblTitre.Text = "🤝  Gestion des Facilitateurs"; this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.White; this.lblTitre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; this.lblTitre.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);

            this.pnlGauche.BackColor = System.Drawing.Color.White; this.pnlGauche.Location = new System.Drawing.Point(0, 55); this.pnlGauche.Size = new System.Drawing.Size(310, 545);

            var fields = new[] {
                new { Txt = txtNom,          Label = "Nom complet *",    Y = 20  },
                new { Txt = txtEmail,         Label = "Email",            Y = 70  },
                new { Txt = txtTel,           Label = "Téléphone",        Y = 120 },
                new { Txt = txtAdresse,       Label = "Adresse",          Y = 170 },
                new { Txt = txtOrganisation,  Label = "Organisation",     Y = 220 },
            };
            foreach (var f in fields) {
                var lbl = new System.Windows.Forms.Label { Text = f.Label, Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold), ForeColor = System.Drawing.Color.FromArgb(34, 139, 34), Location = new System.Drawing.Point(15, f.Y), Size = new System.Drawing.Size(280, 20) };
                f.Txt.Location = new System.Drawing.Point(15, f.Y + 22); f.Txt.Size = new System.Drawing.Size(280, 28); f.Txt.Font = new System.Drawing.Font("Segoe UI", 10);
                this.pnlGauche.Controls.Add(lbl); this.pnlGauche.Controls.Add(f.Txt);
            }
            int by = 290;
            foreach (var b in new[] { new {Btn=btnSelectionner,Text="◀ Sélectionner"}, new {Btn=btnAjouter,Text="➕ Ajouter"}, new {Btn=btnModifier,Text="✏️ Modifier"}, new {Btn=btnSupprimer,Text="🗑️ Supprimer"}, new {Btn=btnEffacer,Text="🔄 Effacer"} }) {
                b.Btn.Text = b.Text; b.Btn.Location = new System.Drawing.Point(15, by); b.Btn.Size = new System.Drawing.Size(280, 36); this.pnlGauche.Controls.Add(b.Btn); by += 42;
            }
            btnSelectionner.Click += new System.EventHandler(this.btnSelectionner_Click);
            btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click); btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click); btnEffacer.Click += new System.EventHandler(this.btnEffacer_Click);

            ((System.ComponentModel.ISupportInitialize)(this.dgFacilitateur)).BeginInit();
            this.dgFacilitateur.Location = new System.Drawing.Point(320, 65); this.dgFacilitateur.Size = new System.Drawing.Size(870, 535);
            this.dgFacilitateur.Name = "dgFacilitateur"; this.dgFacilitateur.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F); this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 600); this.Controls.Add(this.pnlTitre); this.Controls.Add(this.pnlGauche); this.Controls.Add(this.dgFacilitateur);
            this.ControlBox = false; this.Font = new System.Drawing.Font("Segoe UI", 9); this.Name = "frmFacilitateur"; this.Text = "Facilitateurs";
            this.Load += new System.EventHandler(this.frmFacilitateur_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgFacilitateur)).EndInit(); this.ResumeLayout(false);
        }
        private System.Windows.Forms.Panel pnlTitre; private System.Windows.Forms.Label lblTitre; private System.Windows.Forms.Panel pnlGauche;
        private System.Windows.Forms.DataGridView dgFacilitateur;
        private System.Windows.Forms.TextBox txtNom, txtEmail, txtTel, txtAdresse, txtOrganisation;
        private System.Windows.Forms.Button btnSelectionner, btnAjouter, btnModifier, btnSupprimer, btnEffacer;
    }
}
