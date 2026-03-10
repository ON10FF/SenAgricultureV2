namespace SenAgriculture.Views
{
    partial class frmProduit
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTitre = new System.Windows.Forms.Panel();
            this.lblTitre = new System.Windows.Forms.Label();
            this.pnlGauche = new System.Windows.Forms.Panel();
            this.lblLibelle = new System.Windows.Forms.Label();
            this.txtLibelle = new System.Windows.Forms.TextBox();
            this.lblCategorie = new System.Windows.Forms.Label();
            this.cmbCategorie = new System.Windows.Forms.ComboBox();
            this.lblUnite = new System.Windows.Forms.Label();
            this.cmbUnite = new System.Windows.Forms.ComboBox();
            this.lblPrixMin = new System.Windows.Forms.Label();
            this.txtPrixMin = new System.Windows.Forms.TextBox();
            this.lblPrixMax = new System.Windows.Forms.Label();
            this.txtPrixMax = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.btnSelectionner = new System.Windows.Forms.Button();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnEffacer = new System.Windows.Forms.Button();
            this.dgProduit = new System.Windows.Forms.DataGridView();
            this.pnlTitre.SuspendLayout();
            this.pnlGauche.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgProduit)).BeginInit();
            this.SuspendLayout();

            // pnlTitre
            this.pnlTitre.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.pnlTitre.Controls.Add(this.lblTitre);
            this.pnlTitre.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitre.Height = 55;

            this.lblTitre.Text = "🌿  Gestion des Produits";
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.White;
            this.lblTitre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitre.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);

            // pnlGauche
            this.pnlGauche.BackColor = System.Drawing.Color.White;
            this.pnlGauche.Location = new System.Drawing.Point(0, 55);
            this.pnlGauche.Size = new System.Drawing.Size(300, 545);

            int y = 20;
            // Libellé
            this.lblLibelle.Text = "Libellé *"; this.lblLibelle.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            this.lblLibelle.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34); this.lblLibelle.Location = new System.Drawing.Point(20, y); this.lblLibelle.Size = new System.Drawing.Size(260, 20);
            this.txtLibelle.Location = new System.Drawing.Point(20, y + 22); this.txtLibelle.Size = new System.Drawing.Size(260, 28); this.txtLibelle.Font = new System.Drawing.Font("Segoe UI", 10); this.txtLibelle.Name = "txtLibelle";
            y += 60;
            // Catégorie
            this.lblCategorie.Text = "Catégorie *"; this.lblCategorie.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            this.lblCategorie.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34); this.lblCategorie.Location = new System.Drawing.Point(20, y); this.lblCategorie.Size = new System.Drawing.Size(260, 20);
            this.cmbCategorie.Location = new System.Drawing.Point(20, y + 22); this.cmbCategorie.Size = new System.Drawing.Size(260, 28); this.cmbCategorie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cmbCategorie.Name = "cmbCategorie";
            y += 60;
            // Unité
            this.lblUnite.Text = "Unité de mesure *"; this.lblUnite.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            this.lblUnite.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34); this.lblUnite.Location = new System.Drawing.Point(20, y); this.lblUnite.Size = new System.Drawing.Size(260, 20);
            this.cmbUnite.Location = new System.Drawing.Point(20, y + 22); this.cmbUnite.Size = new System.Drawing.Size(260, 28); this.cmbUnite.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cmbUnite.Name = "cmbUnite";
            y += 60;
            // Prix Min
            this.lblPrixMin.Text = "Prix Min (FCFA)"; this.lblPrixMin.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            this.lblPrixMin.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34); this.lblPrixMin.Location = new System.Drawing.Point(20, y); this.lblPrixMin.Size = new System.Drawing.Size(120, 20);
            this.txtPrixMin.Location = new System.Drawing.Point(20, y + 22); this.txtPrixMin.Size = new System.Drawing.Size(120, 28); this.txtPrixMin.Name = "txtPrixMin";
            // Prix Max
            this.lblPrixMax.Text = "Prix Max (FCFA)"; this.lblPrixMax.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            this.lblPrixMax.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34); this.lblPrixMax.Location = new System.Drawing.Point(155, y); this.lblPrixMax.Size = new System.Drawing.Size(120, 20);
            this.txtPrixMax.Location = new System.Drawing.Point(155, y + 22); this.txtPrixMax.Size = new System.Drawing.Size(120, 28); this.txtPrixMax.Name = "txtPrixMax";
            y += 60;
            // Description
            this.lblDescription.Text = "Description"; this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34); this.lblDescription.Location = new System.Drawing.Point(20, y); this.lblDescription.Size = new System.Drawing.Size(260, 20);
            this.txtDescription.Location = new System.Drawing.Point(20, y + 22); this.txtDescription.Size = new System.Drawing.Size(260, 70); this.txtDescription.Multiline = true; this.txtDescription.Name = "txtDescription";
            y += 105;

            // Boutons
            this.btnSelectionner.Text = "◀ Sélectionner"; this.btnSelectionner.Location = new System.Drawing.Point(20, y); this.btnSelectionner.Size = new System.Drawing.Size(260, 35); this.btnSelectionner.Name = "btnSelectionner"; this.btnSelectionner.Click += new System.EventHandler(this.btnSelectionner_Click); y += 42;
            this.btnAjouter.Text = "➕ Ajouter"; this.btnAjouter.Location = new System.Drawing.Point(20, y); this.btnAjouter.Size = new System.Drawing.Size(260, 35); this.btnAjouter.Name = "btnAjouter"; this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click); y += 42;
            this.btnModifier.Text = "✏️ Modifier"; this.btnModifier.Location = new System.Drawing.Point(20, y); this.btnModifier.Size = new System.Drawing.Size(260, 35); this.btnModifier.Name = "btnModifier"; this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click); y += 42;
            this.btnSupprimer.Text = "🗑️ Supprimer"; this.btnSupprimer.Location = new System.Drawing.Point(20, y); this.btnSupprimer.Size = new System.Drawing.Size(260, 35); this.btnSupprimer.Name = "btnSupprimer"; this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click); y += 42;
            this.btnEffacer.Text = "🔄 Effacer"; this.btnEffacer.Location = new System.Drawing.Point(20, y); this.btnEffacer.Size = new System.Drawing.Size(260, 35); this.btnEffacer.Name = "btnEffacer"; this.btnEffacer.Click += new System.EventHandler(this.btnEffacer_Click);

            foreach (System.Windows.Forms.Control c in new System.Windows.Forms.Control[] { lblLibelle, txtLibelle, lblCategorie, cmbCategorie, lblUnite, cmbUnite, lblPrixMin, txtPrixMin, lblPrixMax, txtPrixMax, lblDescription, txtDescription, btnSelectionner, btnAjouter, btnModifier, btnSupprimer, btnEffacer })
                this.pnlGauche.Controls.Add(c);

            // dgProduit
            this.dgProduit.Location = new System.Drawing.Point(310, 65);
            this.dgProduit.Size = new System.Drawing.Size(880, 535);
            this.dgProduit.Name = "dgProduit";
            this.dgProduit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 600);
            this.Controls.Add(this.pnlTitre);
            this.Controls.Add(this.pnlGauche);
            this.Controls.Add(this.dgProduit);
            this.ControlBox = false;
            this.Font = new System.Drawing.Font("Segoe UI", 9);
            this.Name = "frmProduit";
            this.Text = "Produits";
            this.Load += new System.EventHandler(this.frmProduit_Load);
            this.pnlTitre.ResumeLayout(false);
            this.pnlGauche.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgProduit)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlTitre; private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Panel pnlGauche;
        private System.Windows.Forms.Label lblLibelle; private System.Windows.Forms.TextBox txtLibelle;
        private System.Windows.Forms.Label lblCategorie; private System.Windows.Forms.ComboBox cmbCategorie;
        private System.Windows.Forms.Label lblUnite; private System.Windows.Forms.ComboBox cmbUnite;
        private System.Windows.Forms.Label lblPrixMin; private System.Windows.Forms.TextBox txtPrixMin;
        private System.Windows.Forms.Label lblPrixMax; private System.Windows.Forms.TextBox txtPrixMax;
        private System.Windows.Forms.Label lblDescription; private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Button btnSelectionner, btnAjouter, btnModifier, btnSupprimer, btnEffacer;
        private System.Windows.Forms.DataGridView dgProduit;
    }
}
