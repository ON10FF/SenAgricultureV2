namespace SenAgriculture.Views
{
    partial class frmCategorie
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTitre = new System.Windows.Forms.Panel();
            this.lblTitre = new System.Windows.Forms.Label();
            this.pnlGauche = new System.Windows.Forms.Panel();
            this.lblLibelle = new System.Windows.Forms.Label();
            this.txtLibelle = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnSelectionner = new System.Windows.Forms.Button();
            this.btnEffacer = new System.Windows.Forms.Button();
            this.dgCategorie = new System.Windows.Forms.DataGridView();
            this.pnlTitre.SuspendLayout();
            this.pnlGauche.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgCategorie)).BeginInit();
            this.SuspendLayout();

            // pnlTitre
            this.pnlTitre.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.pnlTitre.Controls.Add(this.lblTitre);
            this.pnlTitre.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitre.Height = 55;

            this.lblTitre.Text = "📂  Gestion des Catégories";
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.White;
            this.lblTitre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitre.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);

            // pnlGauche
            this.pnlGauche.BackColor = System.Drawing.Color.White;
            this.pnlGauche.Location = new System.Drawing.Point(0, 55);
            this.pnlGauche.Size = new System.Drawing.Size(300, 545);
            this.pnlGauche.Controls.Add(this.lblLibelle);
            this.pnlGauche.Controls.Add(this.txtLibelle);
            this.pnlGauche.Controls.Add(this.lblDescription);
            this.pnlGauche.Controls.Add(this.txtDescription);
            this.pnlGauche.Controls.Add(this.btnAjouter);
            this.pnlGauche.Controls.Add(this.btnModifier);
            this.pnlGauche.Controls.Add(this.btnSupprimer);
            this.pnlGauche.Controls.Add(this.btnSelectionner);
            this.pnlGauche.Controls.Add(this.btnEffacer);

            // lblLibelle
            this.lblLibelle.Text = "Libellé *";
            this.lblLibelle.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            this.lblLibelle.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.lblLibelle.Location = new System.Drawing.Point(20, 30);
            this.lblLibelle.Size = new System.Drawing.Size(260, 20);

            // txtLibelle
            this.txtLibelle.Location = new System.Drawing.Point(20, 55);
            this.txtLibelle.Size = new System.Drawing.Size(260, 30);
            this.txtLibelle.Font = new System.Drawing.Font("Segoe UI", 10);
            this.txtLibelle.Name = "txtLibelle";

            // lblDescription
            this.lblDescription.Text = "Description";
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.lblDescription.Location = new System.Drawing.Point(20, 105);
            this.lblDescription.Size = new System.Drawing.Size(260, 20);

            // txtDescription
            this.txtDescription.Location = new System.Drawing.Point(20, 130);
            this.txtDescription.Size = new System.Drawing.Size(260, 120);
            this.txtDescription.Multiline = true;
            this.txtDescription.Font = new System.Drawing.Font("Segoe UI", 10);
            this.txtDescription.Name = "txtDescription";

            // Boutons
            this.btnSelectionner.Text = "◀ Sélectionner";
            this.btnSelectionner.Location = new System.Drawing.Point(20, 270);
            this.btnSelectionner.Size = new System.Drawing.Size(260, 38);
            this.btnSelectionner.Name = "btnSelectionner";
            this.btnSelectionner.Click += new System.EventHandler(this.btnSelectionner_Click);

            this.btnAjouter.Text = "➕ Ajouter";
            this.btnAjouter.Location = new System.Drawing.Point(20, 325);
            this.btnAjouter.Size = new System.Drawing.Size(260, 38);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);

            this.btnModifier.Text = "✏️ Modifier";
            this.btnModifier.Location = new System.Drawing.Point(20, 375);
            this.btnModifier.Size = new System.Drawing.Size(260, 38);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);

            this.btnSupprimer.Text = "🗑️ Supprimer";
            this.btnSupprimer.Location = new System.Drawing.Point(20, 425);
            this.btnSupprimer.Size = new System.Drawing.Size(260, 38);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);

            this.btnEffacer.Text = "🔄 Effacer";
            this.btnEffacer.Location = new System.Drawing.Point(20, 475);
            this.btnEffacer.Size = new System.Drawing.Size(260, 38);
            this.btnEffacer.Name = "btnEffacer";
            this.btnEffacer.Click += new System.EventHandler(this.btnEffacer_Click);

            // dgCategorie
            this.dgCategorie.Location = new System.Drawing.Point(310, 65);
            this.dgCategorie.Size = new System.Drawing.Size(880, 535);
            this.dgCategorie.Name = "dgCategorie";
            this.dgCategorie.Anchor = System.Windows.Forms.AnchorStyles.Top
                | System.Windows.Forms.AnchorStyles.Left
                | System.Windows.Forms.AnchorStyles.Right
                | System.Windows.Forms.AnchorStyles.Bottom;

            // frmCategorie
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 600);
            this.Controls.Add(this.pnlTitre);
            this.Controls.Add(this.pnlGauche);
            this.Controls.Add(this.dgCategorie);
            this.ControlBox = false;
            this.Font = new System.Drawing.Font("Segoe UI", 9);
            this.Name = "frmCategorie";
            this.Text = "Catégories";
            this.Load += new System.EventHandler(this.frmCategorie_Load);
            this.pnlTitre.ResumeLayout(false);
            this.pnlGauche.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgCategorie)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlTitre;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Panel pnlGauche;
        private System.Windows.Forms.Label lblLibelle;
        private System.Windows.Forms.TextBox txtLibelle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Button btnSelectionner;
        private System.Windows.Forms.Button btnEffacer;
        private System.Windows.Forms.DataGridView dgCategorie;
    }
}
