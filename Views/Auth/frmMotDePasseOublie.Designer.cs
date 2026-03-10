namespace SenAgriculture.Views.Auth
{
    partial class frmMotDePasseOublie
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.pnlTitre = new System.Windows.Forms.Panel();
            this.lblTitre = new System.Windows.Forms.Label();
            this.lblInstruction = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblStatut = new System.Windows.Forms.Label();
            this.btnEnvoyer = new System.Windows.Forms.Button();
            this.btnRetour = new System.Windows.Forms.Button();
            this.pnlTitre.SuspendLayout();
            this.SuspendLayout();

            this.pnlTitre.Controls.Add(this.lblTitre);
            this.pnlTitre.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitre.Height = 55;

            this.lblTitre.Text = "🔑  Mot de passe oublié";
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.White;
            this.lblTitre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitre.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);

            this.lblInstruction.Text = "Saisissez votre adresse email. Vous recevrez un mot de passe temporaire.";
            this.lblInstruction.Location = new System.Drawing.Point(40, 80);
            this.lblInstruction.Size = new System.Drawing.Size(520, 30);
            this.lblInstruction.Font = new System.Drawing.Font("Segoe UI", 10);
            this.lblInstruction.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);

            this.lblEmail.Text = "Adresse email";
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.lblEmail.Location = new System.Drawing.Point(40, 130);
            this.lblEmail.Size = new System.Drawing.Size(300, 20);

            this.txtEmail.Location = new System.Drawing.Point(40, 152);
            this.txtEmail.Size = new System.Drawing.Size(520, 32);
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10);
            this.txtEmail.Name = "txtEmail";

            this.lblStatut.Text = "";
            this.lblStatut.Location = new System.Drawing.Point(40, 200);
            this.lblStatut.Size = new System.Drawing.Size(520, 25);
            this.lblStatut.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);

            this.btnEnvoyer.Text = "📧 Envoyer le mot de passe temporaire";
            this.btnEnvoyer.Location = new System.Drawing.Point(200, 245);
            this.btnEnvoyer.Size = new System.Drawing.Size(360, 42);
            this.btnEnvoyer.Click += new System.EventHandler(this.btnEnvoyer_Click);

            this.btnRetour.Text = "← Retour connexion";
            this.btnRetour.Location = new System.Drawing.Point(40, 245);
            this.btnRetour.Size = new System.Drawing.Size(150, 42);
            this.btnRetour.Click += new System.EventHandler(this.btnRetour_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 320);
            this.Controls.Add(this.pnlTitre);
            this.Controls.Add(this.lblInstruction);
            this.Controls.Add(this.lblEmail); this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblStatut);
            this.Controls.Add(this.btnEnvoyer);
            this.Controls.Add(this.btnRetour);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Font = new System.Drawing.Font("Segoe UI", 9);
            this.Name = "frmMotDePasseOublie";
            this.Text = "Mot de passe oublié";
            this.pnlTitre.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlTitre;
        private System.Windows.Forms.Label lblTitre, lblInstruction, lblEmail, lblStatut;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnEnvoyer, btnRetour;
    }
}
