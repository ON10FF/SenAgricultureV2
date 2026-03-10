namespace SenAgriculture.Views.Personnes
{
    partial class frmCultivateur
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.pnlTitre = new System.Windows.Forms.Panel(); this.lblTitre = new System.Windows.Forms.Label();
            this.pnlGauche = new System.Windows.Forms.Panel();
            this.dgCultivateur = new System.Windows.Forms.DataGridView();
            this.txtNom = new System.Windows.Forms.TextBox(); this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtTel = new System.Windows.Forms.TextBox(); this.txtAdresse = new System.Windows.Forms.TextBox();
            this.txtNinea = new System.Windows.Forms.TextBox(); this.txtRccm = new System.Windows.Forms.TextBox();
            this.cmbFacilitateur = new System.Windows.Forms.ComboBox();
            this.btnSelectionner = new System.Windows.Forms.Button(); this.btnAjouter = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button(); this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnEffacer = new System.Windows.Forms.Button();

            this.pnlTitre.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.pnlTitre.Controls.Add(this.lblTitre); this.pnlTitre.Dock = System.Windows.Forms.DockStyle.Top; this.pnlTitre.Height = 55;
            this.lblTitre.Text = "🌱  Gestion des Cultivateurs"; this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.White; this.lblTitre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; this.lblTitre.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);

            this.pnlGauche.BackColor = System.Drawing.Color.White; this.pnlGauche.Location = new System.Drawing.Point(0, 55); this.pnlGauche.Size = new System.Drawing.Size(310, 545);

            var txtFields = new[] {
                new { Txt = txtNom,    Label = "Nom complet *", Y = 20  },
                new { Txt = txtEmail,  Label = "Email",         Y = 70  },
                new { Txt = txtTel,    Label = "Téléphone",     Y = 120 },
                new { Txt = txtAdresse,Label = "Adresse",       Y = 170 },
                new { Txt = txtNinea,  Label = "NINEA",         Y = 220 },
                new { Txt = txtRccm,   Label = "RCCM",          Y = 270 },
            };
            foreach (var f in txtFields) {
                var lbl = new System.Windows.Forms.Label { Text = f.Label, Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold), ForeColor = System.Drawing.Color.FromArgb(34, 139, 34), Location = new System.Drawing.Point(15, f.Y), Size = new System.Drawing.Size(280, 20) };
                f.Txt.Location = new System.Drawing.Point(15, f.Y + 22); f.Txt.Size = new System.Drawing.Size(280, 28); f.Txt.Font = new System.Drawing.Font("Segoe UI", 10);
                this.pnlGauche.Controls.Add(lbl); this.pnlGauche.Controls.Add(f.Txt);
            }
            var lblFac = new System.Windows.Forms.Label { Text = "Facilitateur rattaché", Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold), ForeColor = System.Drawing.Color.FromArgb(34, 139, 34), Location = new System.Drawing.Point(15, 320), Size = new System.Drawing.Size(280, 20) };
            this.cmbFacilitateur.Location = new System.Drawing.Point(15, 342); this.cmbFacilitateur.Size = new System.Drawing.Size(280, 28); this.cmbFacilitateur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.pnlGauche.Controls.Add(lblFac); this.pnlGauche.Controls.Add(this.cmbFacilitateur);

            int by = 390;
            foreach (var b in new[] { new {Btn=btnSelectionner,Text="◀ Sélectionner"}, new {Btn=btnAjouter,Text="➕ Ajouter"}, new {Btn=btnModifier,Text="✏️ Modifier"}, new {Btn=btnSupprimer,Text="🗑️ Supprimer"}, new {Btn=btnEffacer,Text="🔄 Effacer"} }) {
                b.Btn.Text = b.Text; b.Btn.Location = new System.Drawing.Point(15, by); b.Btn.Size = new System.Drawing.Size(280, 34); this.pnlGauche.Controls.Add(b.Btn); by += 40;
            }
            btnSelectionner.Click += new System.EventHandler(this.btnSelectionner_Click); btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            btnModifier.Click += new System.EventHandler(this.btnModifier_Click); btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click); btnEffacer.Click += new System.EventHandler(this.btnEffacer_Click);

            ((System.ComponentModel.ISupportInitialize)(this.dgCultivateur)).BeginInit();
            this.dgCultivateur.Location = new System.Drawing.Point(320, 65); this.dgCultivateur.Size = new System.Drawing.Size(870, 535);
            this.dgCultivateur.Name = "dgCultivateur"; this.dgCultivateur.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F); this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 600); this.Controls.Add(this.pnlTitre); this.Controls.Add(this.pnlGauche); this.Controls.Add(this.dgCultivateur);
            this.ControlBox = false; this.Font = new System.Drawing.Font("Segoe UI", 9); this.Name = "frmCultivateur"; this.Text = "Cultivateurs";
            this.Load += new System.EventHandler(this.frmCultivateur_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgCultivateur)).EndInit(); this.ResumeLayout(false);
        }
        private System.Windows.Forms.Panel pnlTitre; private System.Windows.Forms.Label lblTitre; private System.Windows.Forms.Panel pnlGauche;
        private System.Windows.Forms.DataGridView dgCultivateur; private System.Windows.Forms.ComboBox cmbFacilitateur;
        private System.Windows.Forms.TextBox txtNom, txtEmail, txtTel, txtAdresse, txtNinea, txtRccm;
        private System.Windows.Forms.Button btnSelectionner, btnAjouter, btnModifier, btnSupprimer, btnEffacer;
    }
}
