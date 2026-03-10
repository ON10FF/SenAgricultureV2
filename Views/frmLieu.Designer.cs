namespace SenAgriculture.Views
{
    partial class frmLieu
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.pnlTitre = new System.Windows.Forms.Panel();
            this.lblTitre = new System.Windows.Forms.Label();
            this.pnlGauche = new System.Windows.Forms.Panel();
            this.pnlDroite = new System.Windows.Forms.Panel();
            this.dgRegion = new System.Windows.Forms.DataGridView();
            this.dgDepartement = new System.Windows.Forms.DataGridView();
            this.txtNomRegion = new System.Windows.Forms.TextBox();
            this.txtNomDept = new System.Windows.Forms.TextBox();
            this.btnAjouterRegion = new System.Windows.Forms.Button();
            this.btnSupprimerRegion = new System.Windows.Forms.Button();
            this.btnAjouterDept = new System.Windows.Forms.Button();
            this.btnSupprimerDept = new System.Windows.Forms.Button();

            // Titre
            this.pnlTitre.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.pnlTitre.Controls.Add(this.lblTitre);
            this.pnlTitre.Dock = System.Windows.Forms.DockStyle.Top; this.pnlTitre.Height = 55;
            this.lblTitre.Text = "🗺️  Gestion des Lieux (Régions & Départements)";
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.White;
            this.lblTitre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitre.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);

            // Panneau gauche — Régions
            this.pnlGauche.BackColor = System.Drawing.Color.White;
            this.pnlGauche.Location = new System.Drawing.Point(0, 55);
            this.pnlGauche.Size = new System.Drawing.Size(580, 545);

            var lblRegions = new System.Windows.Forms.Label { Text = "📍 Régions", Font = new System.Drawing.Font("Segoe UI", 11, System.Drawing.FontStyle.Bold), ForeColor = System.Drawing.Color.FromArgb(34, 139, 34), Location = new System.Drawing.Point(15, 15), Size = new System.Drawing.Size(200, 25) };
            var lblNomR = new System.Windows.Forms.Label { Text = "Nom de la région", Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold), ForeColor = System.Drawing.Color.FromArgb(34, 139, 34), Location = new System.Drawing.Point(15, 50), Size = new System.Drawing.Size(250, 20) };
            this.txtNomRegion.Location = new System.Drawing.Point(15, 72); this.txtNomRegion.Size = new System.Drawing.Size(350, 30); this.txtNomRegion.Font = new System.Drawing.Font("Segoe UI", 10);
            this.btnAjouterRegion.Text = "➕ Ajouter région"; this.btnAjouterRegion.Location = new System.Drawing.Point(375, 70); this.btnAjouterRegion.Size = new System.Drawing.Size(150, 34); this.btnAjouterRegion.Click += new System.EventHandler(this.btnAjouterRegion_Click);
            this.dgRegion.Location = new System.Drawing.Point(15, 115); this.dgRegion.Size = new System.Drawing.Size(550, 350); this.dgRegion.Name = "dgRegion"; this.dgRegion.SelectionChanged += new System.EventHandler(this.dgRegion_SelectionChanged);
            this.btnSupprimerRegion.Text = "🗑️ Supprimer région"; this.btnSupprimerRegion.Location = new System.Drawing.Point(15, 475); this.btnSupprimerRegion.Size = new System.Drawing.Size(200, 38); this.btnSupprimerRegion.Click += new System.EventHandler(this.btnSupprimerRegion_Click);

            foreach (var c in new System.Windows.Forms.Control[] { lblRegions, lblNomR, txtNomRegion, btnAjouterRegion, dgRegion, btnSupprimerRegion })
                this.pnlGauche.Controls.Add(c);

            // Panneau droite — Départements
            this.pnlDroite.BackColor = System.Drawing.Color.FromArgb(250, 255, 250);
            this.pnlDroite.Location = new System.Drawing.Point(585, 55);
            this.pnlDroite.Size = new System.Drawing.Size(615, 545);
            this.pnlDroite.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;

            var lblDepts = new System.Windows.Forms.Label { Text = "🏘️ Départements de la région sélectionnée", Font = new System.Drawing.Font("Segoe UI", 11, System.Drawing.FontStyle.Bold), ForeColor = System.Drawing.Color.FromArgb(34, 139, 34), Location = new System.Drawing.Point(15, 15), Size = new System.Drawing.Size(500, 25) };
            var lblNomD = new System.Windows.Forms.Label { Text = "Nom du département", Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold), ForeColor = System.Drawing.Color.FromArgb(34, 139, 34), Location = new System.Drawing.Point(15, 50), Size = new System.Drawing.Size(250, 20) };
            this.txtNomDept.Location = new System.Drawing.Point(15, 72); this.txtNomDept.Size = new System.Drawing.Size(350, 30); this.txtNomDept.Font = new System.Drawing.Font("Segoe UI", 10);
            this.btnAjouterDept.Text = "➕ Ajouter département"; this.btnAjouterDept.Location = new System.Drawing.Point(375, 70); this.btnAjouterDept.Size = new System.Drawing.Size(190, 34); this.btnAjouterDept.Click += new System.EventHandler(this.btnAjouterDept_Click);
            this.dgDepartement.Location = new System.Drawing.Point(15, 115); this.dgDepartement.Size = new System.Drawing.Size(585, 350); this.dgDepartement.Name = "dgDepartement";
            this.btnSupprimerDept.Text = "🗑️ Supprimer département"; this.btnSupprimerDept.Location = new System.Drawing.Point(15, 475); this.btnSupprimerDept.Size = new System.Drawing.Size(220, 38); this.btnSupprimerDept.Click += new System.EventHandler(this.btnSupprimerDept_Click);

            foreach (var c in new System.Windows.Forms.Control[] { lblDepts, lblNomD, txtNomDept, btnAjouterDept, dgDepartement, btnSupprimerDept })
                this.pnlDroite.Controls.Add(c);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 600);
            this.Controls.Add(this.pnlTitre); this.Controls.Add(this.pnlGauche); this.Controls.Add(this.pnlDroite);
            this.ControlBox = false; this.Font = new System.Drawing.Font("Segoe UI", 9);
            this.Name = "frmLieu"; this.Text = "Lieux";
            this.Load += new System.EventHandler(this.frmLieu_Load);
        }

        private System.Windows.Forms.Panel pnlTitre; private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Panel pnlGauche, pnlDroite;
        private System.Windows.Forms.DataGridView dgRegion, dgDepartement;
        private System.Windows.Forms.TextBox txtNomRegion, txtNomDept;
        private System.Windows.Forms.Button btnAjouterRegion, btnSupprimerRegion, btnAjouterDept, btnSupprimerDept;
    }
}
