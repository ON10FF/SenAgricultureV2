using SenAgriculture.Helpers;
using SenAgriculture.Models;
using SenAgriculture.Repositories;
using SenAgriculture.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SenAgriculture.Views.Auth
{
    public partial class frmChangerMotDePasse : Form
    {
        private readonly Client _client;
        private readonly ClientRepository _repo = new ClientRepository();

        public frmChangerMotDePasse(Client client)
        {
            InitializeComponent();
            _client = client;
            StyleForm();
            lblMessage.Text = $"Bonjour {client.NomCompletPersonne}, vous devez changer votre mot de passe.";
        }

        private void StyleForm()
        {
            this.BackColor = Color.White;
            pnlTitre.BackColor = Color.FromArgb(34, 139, 34);
            lblTitre.ForeColor = Color.White;
            lblMessage.ForeColor = Color.FromArgb(34, 139, 34);

            btnValider.BackColor = Color.FromArgb(34, 139, 34);
            btnValider.ForeColor = Color.White;
            btnValider.FlatStyle = FlatStyle.Flat;
            btnValider.FlatAppearance.BorderSize = 0;
            btnValider.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnValider.Cursor = Cursors.Hand;

            btnAnnuler.BackColor = Color.FromArgb(200, 50, 50);
            btnAnnuler.ForeColor = Color.White;
            btnAnnuler.FlatStyle = FlatStyle.Flat;
            btnAnnuler.FlatAppearance.BorderSize = 0;
            btnAnnuler.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnAnnuler.Cursor = Cursors.Hand;
        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            string ancien = txtAncien.Text;
            string nouveau = txtNouveau.Text;
            string confirm = txtConfirm.Text;

            // Vérifier l'ancien mot de passe
            if (!PasswordSecurity.Verifier(ancien, _client.MotDePassePersonne))
            {
                lblErreur.Text = "Ancien mot de passe incorrect.";
                lblErreur.ForeColor = Color.Red;
                txtAncien.Clear();
                txtAncien.Focus();
                return;
            }

            // Vérifier la confirmation
            if (nouveau != confirm)
            {
                lblErreur.Text = "Les deux mots de passe ne correspondent pas.";
                lblErreur.ForeColor = Color.Red;
                txtConfirm.Clear();
                return;
            }

            // Valider la politique
            var (valide, message) = PasswordSecurity.Valider(nouveau, _client.IdentifiantPersonne);
            if (!valide)
            {
                lblErreur.Text = message;
                lblErreur.ForeColor = Color.Red;
                return;
            }

            try
            {
                _client.MotDePassePersonne = PasswordSecurity.Hasher(nouveau);
                _client.DoitChangerMotDePasse = false;
                _repo.Update(_client);

                Logger.LogInfo("ChangerMotDePasse", $"Mot de passe changé pour : {_client.IdentifiantPersonne}");

                MessageBox.Show("Mot de passe changé avec succès !", "Succès",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Ouvrir le MDI
                var mdi = new frmMDI(_client.NomCompletPersonne);
                mdi.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                Logger.LogErreur("ChangerMotDePasse", ex);
                lblErreur.Text = "Erreur lors de la sauvegarde.";
                lblErreur.ForeColor = Color.Red;
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
