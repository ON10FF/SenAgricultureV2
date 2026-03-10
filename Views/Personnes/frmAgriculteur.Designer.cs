namespace SenAgriculture.Views.Personnes
{
    partial class frmAgriculteur
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.pnlTitre = new System.Windows.Forms.Panel();
            this.lblTitre = new System.Windows.Forms.Label();
            this.pnlGauche = new System.Windows.Forms.Panel();
            this.dgAgriculteur = new System.Windows.Forms.DataGridView();
            // Champs texte
            this.txtNom = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtTel = new System.Windows.Forms.TextBox();
            this.txtAdresse = new System.Windows.Forms.TextBox();
            this.txtExploitation = new System.Windows.Forms.TextBox();
            this.txtType = new System.Windows.Forms.TextBox();
            this.txtRegion = new System.Windows.Forms.TextBox();
            this.txtDepartement = new System.Windows.Forms.TextBox();
            this.txtCommune = new System.Windows.Forms.TextBox();
            this.txtVille = new System.Windows.Forms.TextBox();
            this.txtSuperficie = new System.Windows.Forms.TextBox();
            // Boutons
            this.btnSelectionner = new System.Windows.Forms.Button();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnEffacer = new System.Windows.Forms.Button();

            // pnlTitre
            this.pnlTitre.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.pnlTitre.Controls.Add(this.lblTitre);
            this.pnlTitre.Dock = System.Windows.Forms.DockStyle.Top; this.pnlTitre.Height = 55;
            this.lblTitre.Text = "🧑‍🌾  Gestion des Agriculteurs";
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.White;
            this.lblTitre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitre.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);

            // pnlGauche
            this.pnlGauche.BackColor = System.Drawing.Color.White;
            this.pnlGauche.Location = new System.Drawing.Point(0, 55);
            this.pnlGauche.Size = new System.Drawing.Size(310, 545);

            // Définir les champs dans le panneau gauche
            var fields = new[] {
                new { Txt = txtNom,          Label = "Nom complet *",    Y = 15  },
                new { Txt = txtEmail,         Label = "Email",            Y = 65  },
                new { Txt = txtTel,           Label = "Téléphone",        Y = 115 },
                new { Txt = txtAdresse,       Label = "Adresse",          Y = 165 },
                new { Txt = txtExploitation,  Label = "Exploitation",     Y = 215 },
                new { Txt = txtType,          Label = "Type agriculteur", Y = 265 },
                new { Txt = txtRegion,        Label = "Région",           Y = 315 },
                new { Txt = txtDepartement,   Label = "Département",      Y = 365 },
                new { Txt = txtCommune,       Label = "Commune",          Y = 415 },
                new { Txt = txtVille,         Label = "Village/Ville",    Y = 465 },
                new { Txt = txtSuperficie,    Label = "Superficie (ha)",  Y = 515 },
            };
            foreach (var f in fields)
            {
                var lbl = new System.Windows.Forms.Label {
                    Text = f.Label, Font = new System.Drawing.Font("Segoe UI", 8, System.Drawing.FontStyle.Bold),
                    ForeColor = System.Drawing.Color.FromArgb(34, 139, 34),
                    Location = new System.Drawing.Point(10, f.Y), Size = new System.Drawing.Size(290, 16)
                };
                f.Txt.Location = new System.Drawing.Point(10, f.Y + 17);
                f.Txt.Size = new System.Drawing.Size(290, 26);
                f.Txt.Font = new System.Drawing.Font("Segoe UI", 9);
                this.pnlGauche.Controls.Add(lbl);
                this.pnlGauche.Controls.Add(f.Txt);
            }

            // Boutons
            var btns = new[] {
                new { Btn = btnSelectionner, Text = "◀ Sélectionner" },
                new { Btn = btnAjouter,      Text = "➕ Ajouter"      },
                new { Btn = btnModifier,     Text = "✏️ Modifier"     },
                new { Btn = btnSupprimer,    Text = "🗑️ Supprimer"    },
                new { Btn = btnEffacer,      Text = "🔄 Effacer"      },
            };
            int by = 580;
            foreach (var b in btns)
            {
                b.Btn.Text = b.Text;
                b.Btn.Location = new System.Drawing.Point(10, by);
                b.Btn.Size = new System.Drawing.Size(290, 34);
                this.pnlGauche.Controls.Add(b.Btn);
                by += 40;
            }
            btnSelectionner.Click += new System.EventHandler(this.btnSelectionner_Click);
            btnAjouter.Click      += new System.EventHandler(this.btnAjouter_Click);
            btnModifier.Click     += new System.EventHandler(this.btnModifier_Click);
            btnSupprimer.Click    += new System.EventHandler(this.btnSupprimer_Click);
            btnEffacer.Click      += new System.EventHandler(this.btnEffacer_Click);

            // dgAgriculteur
            ((System.ComponentModel.ISupportInitialize)(this.dgAgriculteur)).BeginInit();
            this.dgAgriculteur.Location = new System.Drawing.Point(320, 65);
            this.dgAgriculteur.Size = new System.Drawing.Size(870, 535);
            this.dgAgriculteur.Name = "dgAgriculteur";
            this.dgAgriculteur.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 750);
            this.Controls.Add(this.pnlTitre);
            this.Controls.Add(this.pnlGauche);
            this.Controls.Add(this.dgAgriculteur);
            this.ControlBox = false;
            this.Font = new System.Drawing.Font("Segoe UI", 9);
            this.Name = "frmAgriculteur"; this.Text = "Agriculteurs";
            this.Load += new System.EventHandler(this.frmAgriculteur_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgAgriculteur)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlTitre; private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Panel pnlGauche;
        private System.Windows.Forms.DataGridView dgAgriculteur;
        private System.Windows.Forms.TextBox txtNom, txtEmail, txtTel, txtAdresse;
        private System.Windows.Forms.TextBox txtExploitation, txtType, txtRegion, txtDepartement;
        private System.Windows.Forms.TextBox txtCommune, txtVille, txtSuperficie;
        private System.Windows.Forms.Button btnSelectionner, btnAjouter, btnModifier, btnSupprimer, btnEffacer;
    }
}
