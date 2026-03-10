using SenAgriculture.Helpers;
using SenAgriculture.Repositories;
using SenAgriculture.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SenAgriculture.Views.Auth
{
    public partial class frmMotDePasseOublie : Form
    {
        private readonly ClientRepository _repo = new ClientRepository();

        public frmMotDePasseOublie()
        {
            InitializeComponent();
            StyleForm();
        }

        private void StyleForm()
        {
            this.BackColor = Color.White;
            pnlTitre.BackColor = Color.FromArgb(34, 139, 34);
            lblTitre.ForeColor = Color.White;

            btnEnvoyer.BackColor = Color.FromArgb(34, 139, 34);
            btnEnvoyer.ForeColor = Color.White;
            btnEnvoyer.FlatStyle = FlatStyle.Flat;
            btnEnvoyer.FlatAppearance.BorderSize = 0;
            btnEnvoyer.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnEnvoyer.Cursor = Cursors.Hand;

            btnRetour.BackColor = Color.Gray;
            btnRetour.ForeColor = Color.White;
            btnRetour.FlatStyle = FlatStyle.Flat;
            btnRetour.FlatAppearance.BorderSize = 0;
            btnRetour.Cursor = Cursors.Hand;
        }

        private void btnEnvoyer_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(email))
            {
                lblStatut.Text = "Veuillez saisir votre adresse email.";
                lblStatut.ForeColor = Color.Red;
                return;
            }

            try
            {
                btnEnvoyer.Enabled = false;
                btnEnvoyer.Text = "Envoi en cours...";

                var client = _repo.GetByEmail(email);

                if (client != null)
                {
                    // Générer mot de passe temporaire
                    string mdpTemp = PasswordSecurity.GenererMotDePasseTemporaire();

                    // Hasher et sauvegarder
                    client.MotDePassePersonne = PasswordSecurity.Hasher(mdpTemp);
                    client.DoitChangerMotDePasse = true;
                    _repo.Update(client);

                    // Envoyer l'email
                    EmailService.EnvoyerMotDePasseTemp(email, mdpTemp);

                    Logger.LogInfo("MotDePasseOublie", $"Email envoyé à : {email}");
                }

                // Message générique (ne pas indiquer si l'email existe)
                lblStatut.Text = "✅ Si ce compte existe, un email a été envoyé.";
                lblStatut.ForeColor = Color.FromArgb(34, 139, 34);
                txtEmail.Clear();
            }
            catch (Exception ex)
            {
                Logger.LogErreur("MotDePasseOublie", ex);
                lblStatut.Text = "Erreur lors de l'envoi. Vérifiez la configuration email.";
                lblStatut.ForeColor = Color.Red;
            }
            finally
            {
                btnEnvoyer.Enabled = true;
                btnEnvoyer.Text = "📧 Envoyer le mot de passe temporaire";
            }
        }

        private void btnRetour_Click(object sender, EventArgs e)
        {
            new frmConnexion().Show();
            this.Close();
        }
    }
}
