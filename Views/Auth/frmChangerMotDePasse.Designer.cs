namespace SenAgriculture.Views.Auth
{
    partial class frmChangerMotDePasse
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.pnlTitre = new System.Windows.Forms.Panel();
            this.lblTitre = new System.Windows.Forms.Label();
            this.lblMessage = new System.Windows.Forms.Label();
            this.lblAncien = new System.Windows.Forms.Label();
            this.txtAncien = new System.Windows.Forms.TextBox();
            this.lblNouveau = new System.Windows.Forms.Label();
            this.txtNouveau = new System.Windows.Forms.TextBox();
            this.lblConfirm = new System.Windows.Forms.Label();
            this.txtConfirm = new System.Windows.Forms.TextBox();
            this.lblPolitique = new System.Windows.Forms.Label();
            this.lblErreur = new System.Windows.Forms.Label();
            this.btnValider = new System.Windows.Forms.Button();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.pnlTitre.SuspendLayout();
            this.SuspendLayout();

            // pnlTitre
            this.pnlTitre.Controls.Add(this.lblTitre);
            this.pnlTitre.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitre.Height = 55;

            this.lblTitre.Text = "🔒  Changer le mot de passe";
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.White;
            this.lblTitre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitre.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);

            // lblMessage
            this.lblMessage.Location = new System.Drawing.Point(40, 70);
            this.lblMessage.Size = new System.Drawing.Size(520, 30);
            this.lblMessage.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);

            // Champs
            this.lblAncien.Text = "Ancien mot de passe"; this.lblAncien.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold); this.lblAncien.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34); this.lblAncien.Location = new System.Drawing.Point(40, 115); this.lblAncien.Size = new System.Drawing.Size(300, 20);
            this.txtAncien.Location = new System.Drawing.Point(40, 137); this.txtAncien.Size = new System.Drawing.Size(520, 30); this.txtAncien.UseSystemPasswordChar = true; this.txtAncien.Font = new System.Drawing.Font("Segoe UI", 10);

            this.lblNouveau.Text = "Nouveau mot de passe"; this.lblNouveau.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold); this.lblNouveau.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34); this.lblNouveau.Location = new System.Drawing.Point(40, 185); this.lblNouveau.Size = new System.Drawing.Size(300, 20);
            this.txtNouveau.Location = new System.Drawing.Point(40, 207); this.txtNouveau.Size = new System.Drawing.Size(520, 30); this.txtNouveau.UseSystemPasswordChar = true; this.txtNouveau.Font = new System.Drawing.Font("Segoe UI", 10);

            this.lblConfirm.Text = "Confirmer le nouveau mot de passe"; this.lblConfirm.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold); this.lblConfirm.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34); this.lblConfirm.Location = new System.Drawing.Point(40, 255); this.lblConfirm.Size = new System.Drawing.Size(300, 20);
            this.txtConfirm.Location = new System.Drawing.Point(40, 277); this.txtConfirm.Size = new System.Drawing.Size(520, 30); this.txtConfirm.UseSystemPasswordChar = true; this.txtConfirm.Font = new System.Drawing.Font("Segoe UI", 10);

            // Politique
            this.lblPolitique.Text = "ℹ️  Min 8 caractères · 1 majuscule · 1 minuscule · 1 chiffre · 1 spécial (!@#$...) · pas d'espace";
            this.lblPolitique.Location = new System.Drawing.Point(40, 320);
            this.lblPolitique.Size = new System.Drawing.Size(520, 20);
            this.lblPolitique.Font = new System.Drawing.Font("Segoe UI", 8);
            this.lblPolitique.ForeColor = System.Drawing.Color.Gray;

            // Erreur
            this.lblErreur.Text = "";
            this.lblErreur.Location = new System.Drawing.Point(40, 348);
            this.lblErreur.Size = new System.Drawing.Size(520, 25);
            this.lblErreur.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);

            // Boutons
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.Location = new System.Drawing.Point(40, 390);
            this.btnAnnuler.Size = new System.Drawing.Size(150, 42);
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);

            this.btnValider.Text = "✔ Changer le mot de passe";
            this.btnValider.Location = new System.Drawing.Point(370, 390);
            this.btnValider.Size = new System.Drawing.Size(190, 42);
            this.btnValider.Click += new System.EventHandler(this.btnValider_Click);

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 460);
            this.Controls.Add(this.pnlTitre);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.lblAncien); this.Controls.Add(this.txtAncien);
            this.Controls.Add(this.lblNouveau); this.Controls.Add(this.txtNouveau);
            this.Controls.Add(this.lblConfirm); this.Controls.Add(this.txtConfirm);
            this.Controls.Add(this.lblPolitique);
            this.Controls.Add(this.lblErreur);
            this.Controls.Add(this.btnValider);
            this.Controls.Add(this.btnAnnuler);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Font = new System.Drawing.Font("Segoe UI", 9);
            this.Name = "frmChangerMotDePasse";
            this.Text = "Changer le mot de passe";
            this.pnlTitre.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlTitre;
        private System.Windows.Forms.Label lblTitre, lblMessage, lblAncien, lblNouveau, lblConfirm, lblPolitique, lblErreur;
        private System.Windows.Forms.TextBox txtAncien, txtNouveau, txtConfirm;
        private System.Windows.Forms.Button btnValider, btnAnnuler;
    }
}
