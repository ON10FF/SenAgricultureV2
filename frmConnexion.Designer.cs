namespace SenAgriculture
{
    partial class frmConnexion
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlGauche = new System.Windows.Forms.Panel();
            this.lblTitre = new System.Windows.Forms.Label();
            this.lblSousTitre = new System.Windows.Forms.Label();
            this.pnlDroite = new System.Windows.Forms.Panel();
            this.lblConnexion = new System.Windows.Forms.Label();
            this.lblIdentifiant = new System.Windows.Forms.Label();
            this.txtIdentifiant = new System.Windows.Forms.TextBox();
            this.lblMotDePasse = new System.Windows.Forms.Label();
            this.txtMotDePasse = new System.Windows.Forms.TextBox();
            this.lnkMotDePasseOublie = new System.Windows.Forms.LinkLabel();
            this.lblErreur = new System.Windows.Forms.Label();
            this.btnConnecter = new System.Windows.Forms.Button();
            this.btnQuitter = new System.Windows.Forms.Button();
            this.pnlGauche.SuspendLayout();
            this.pnlDroite.SuspendLayout();
            this.SuspendLayout();

            // pnlGauche
            this.pnlGauche.Controls.Add(this.lblTitre);
            this.pnlGauche.Controls.Add(this.lblSousTitre);
            this.pnlGauche.Location = new System.Drawing.Point(0, 0);
            this.pnlGauche.Name = "pnlGauche";
            this.pnlGauche.Size = new System.Drawing.Size(280, 500);

            this.lblTitre.Text = "🌾 SenAgriculture";
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 18, System.Drawing.FontStyle.Bold);
            this.lblTitre.Location = new System.Drawing.Point(20, 170);
            this.lblTitre.Size = new System.Drawing.Size(240, 50);
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblSousTitre.Text = "Plateforme de gestion\nagricole au Sénégal";
            this.lblSousTitre.Font = new System.Drawing.Font("Segoe UI", 10);
            this.lblSousTitre.Location = new System.Drawing.Point(20, 230);
            this.lblSousTitre.Size = new System.Drawing.Size(240, 60);
            this.lblSousTitre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // pnlDroite
            this.pnlDroite.Controls.Add(this.lblConnexion);
            this.pnlDroite.Controls.Add(this.lblIdentifiant);
            this.pnlDroite.Controls.Add(this.txtIdentifiant);
            this.pnlDroite.Controls.Add(this.lblMotDePasse);
            this.pnlDroite.Controls.Add(this.txtMotDePasse);
            this.pnlDroite.Controls.Add(this.lnkMotDePasseOublie);
            this.pnlDroite.Controls.Add(this.lblErreur);
            this.pnlDroite.Controls.Add(this.btnConnecter);
            this.pnlDroite.Controls.Add(this.btnQuitter);
            this.pnlDroite.BackColor = System.Drawing.Color.White;
            this.pnlDroite.Location = new System.Drawing.Point(280, 0);
            this.pnlDroite.Name = "pnlDroite";
            this.pnlDroite.Size = new System.Drawing.Size(420, 500);

            this.lblConnexion.Text = "Connexion";
            this.lblConnexion.Font = new System.Drawing.Font("Segoe UI", 20, System.Drawing.FontStyle.Bold);
            this.lblConnexion.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.lblConnexion.Location = new System.Drawing.Point(30, 50);
            this.lblConnexion.Size = new System.Drawing.Size(360, 50);

            this.lblIdentifiant.Text = "Identifiant";
            this.lblIdentifiant.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            this.lblIdentifiant.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.lblIdentifiant.Location = new System.Drawing.Point(30, 120);
            this.lblIdentifiant.Size = new System.Drawing.Size(200, 20);

            this.txtIdentifiant.Location = new System.Drawing.Point(30, 142);
            this.txtIdentifiant.Size = new System.Drawing.Size(360, 32);
            this.txtIdentifiant.Font = new System.Drawing.Font("Segoe UI", 10);
            this.txtIdentifiant.Name = "txtIdentifiant";
            this.txtIdentifiant.TabIndex = 0;

            this.lblMotDePasse.Text = "Mot de passe";
            this.lblMotDePasse.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            this.lblMotDePasse.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.lblMotDePasse.Location = new System.Drawing.Point(30, 195);
            this.lblMotDePasse.Size = new System.Drawing.Size(200, 20);

            this.txtMotDePasse.Location = new System.Drawing.Point(30, 217);
            this.txtMotDePasse.Size = new System.Drawing.Size(360, 32);
            this.txtMotDePasse.Font = new System.Drawing.Font("Segoe UI", 10);
            this.txtMotDePasse.UseSystemPasswordChar = true;
            this.txtMotDePasse.Name = "txtMotDePasse";
            this.txtMotDePasse.TabIndex = 1;
            this.txtMotDePasse.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMotDePasse_KeyDown);

            this.lnkMotDePasseOublie.Text = "Mot de passe oublié ?";
            this.lnkMotDePasseOublie.Location = new System.Drawing.Point(220, 258);
            this.lnkMotDePasseOublie.Size = new System.Drawing.Size(170, 20);
            this.lnkMotDePasseOublie.LinkColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.lnkMotDePasseOublie.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkMotDePasseOublie_LinkClicked);

            this.lblErreur.Text = "";
            this.lblErreur.Location = new System.Drawing.Point(30, 285);
            this.lblErreur.Size = new System.Drawing.Size(360, 25);
            this.lblErreur.Font = new System.Drawing.Font("Segoe UI", 9);

            this.btnConnecter.Text = "Se connecter";
            this.btnConnecter.Location = new System.Drawing.Point(200, 330);
            this.btnConnecter.Size = new System.Drawing.Size(160, 45);
            this.btnConnecter.TabIndex = 2;
            this.btnConnecter.Click += new System.EventHandler(this.btnConnecter_Click);

            this.btnQuitter.Text = "Quitter";
            this.btnQuitter.Location = new System.Drawing.Point(30, 330);
            this.btnQuitter.Size = new System.Drawing.Size(120, 45);
            this.btnQuitter.TabIndex = 3;
            this.btnQuitter.Click += new System.EventHandler(this.btnQuitter_Click);

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 500);
            this.Controls.Add(this.pnlGauche);
            this.Controls.Add(this.pnlDroite);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmConnexion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SenAgriculture V2 — Connexion";
            this.pnlGauche.ResumeLayout(false);
            this.pnlDroite.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlGauche;
        private System.Windows.Forms.Label lblTitre, lblSousTitre;
        private System.Windows.Forms.Panel pnlDroite;
        private System.Windows.Forms.Label lblConnexion, lblIdentifiant, lblMotDePasse, lblErreur;
        private System.Windows.Forms.TextBox txtIdentifiant, txtMotDePasse;
        private System.Windows.Forms.LinkLabel lnkMotDePasseOublie;
        private System.Windows.Forms.Button btnConnecter, btnQuitter;
    }
}
