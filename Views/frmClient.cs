using SenAgriculture.Helpers;
using SenAgriculture.Models;
using SenAgriculture.Services;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SenAgriculture.Views
{
    public partial class frmClient : Form
    {
        AgricultureContext db = new AgricultureContext();

        public frmClient()
        {
            InitializeComponent();
            StyleForm();
        }

        private void StyleForm()
        {
            this.BackColor = StyleHelper.GrisClair;
            StyleHelper.StylerDataGrid(dgClient);
            StyleHelper.StylerBouton(btnAjouter, StyleHelper.VertPrincipal);
            StyleHelper.StylerBouton(btnModifier, Color.FromArgb(255, 140, 0));
            StyleHelper.StylerBouton(btnSupprimer, StyleHelper.Rouge);
            StyleHelper.StylerBouton(btnSelectionner, Color.FromArgb(70, 130, 180));
            StyleHelper.StylerBouton(btnEffacer, Color.Gray);
        }

        private void frmClient_Load(object sender, EventArgs e) => ChargerClients();

        private void ChargerClients()
        {
            try
            {
                dgClient.DataSource = db.Clients.Select(c => new {
                    c.IdPersonne,
                    c.NomCompletPersonne,
                    c.IdentifiantPersonne,
                    c.EmailPersonne,
                    c.TelPersonne,
                    c.AddressePersonne,
                    c.ProfessionClient,
                    DoitChanger = c.DoitChangerMotDePasse ? "Oui" : "Non"
                }).ToList();
            }
            catch (Exception ex) { Logger.LogErreur("frmClient.Charger", ex); }
        }

        private void EffacerChamps()
        {
            txtNom.Clear(); txtIdentifiant.Clear(); txtEmail.Clear();
            txtTel.Clear(); txtAdresse.Clear(); txtProfession.Clear();
            ChargerClients(); txtNom.Focus();
        }

        private bool Valider()
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text) || string.IsNullOrWhiteSpace(txtIdentifiant.Text))
            {
                MessageBox.Show("Le nom et l'identifiant sont obligatoires.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (txtIdentifiant.Text.Trim().Length < 4)
            {
                MessageBox.Show("L'identifiant doit contenir au moins 4 caractères.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (!Valider()) return;
            if (db.Personnes.Any(p => p.IdentifiantPersonne == txtIdentifiant.Text.Trim()))
            {
                MessageBox.Show("Cet identifiant existe déjà.", "Doublon",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                // ✅ Mot de passe temporaire SÉCURISÉ (PBKDF2)
                string mdpTemp = PasswordSecurity.GenererMotDePasseTemporaire();
                db.Clients.Add(new Client
                {
                    NomCompletPersonne    = txtNom.Text.Trim(),
                    IdentifiantPersonne   = txtIdentifiant.Text.Trim(),
                    MotDePassePersonne    = PasswordSecurity.Hasher(mdpTemp),
                    EmailPersonne         = txtEmail.Text.Trim(),
                    TelPersonne           = txtTel.Text.Trim(),
                    AddressePersonne      = txtAdresse.Text.Trim(),
                    ProfessionClient      = txtProfession.Text.Trim(),
                    DoitChangerMotDePasse = true
                });
                db.SaveChanges();
                EffacerChamps();
                MessageBox.Show(
                    $"✅ Client ajouté avec succès !\n\n" +
                    $"Mot de passe temporaire : {mdpTemp}\n\n" +
                    $"Communiquez-le au client. Il devra le changer à la prochaine connexion.",
                    "Client créé", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Logger.LogErreur("frmClient.Ajouter", ex);
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dgClient.CurrentRow == null || !Valider()) return;
            try
            {
                int id = (int)dgClient.CurrentRow.Cells["IdPersonne"].Value;
                var client = db.Clients.Find(id);
                if (client != null)
                {
                    client.NomCompletPersonne = txtNom.Text.Trim();
                    client.EmailPersonne      = txtEmail.Text.Trim();
                    client.TelPersonne        = txtTel.Text.Trim();
                    client.AddressePersonne   = txtAdresse.Text.Trim();
                    client.ProfessionClient   = txtProfession.Text.Trim();
                    db.SaveChanges();
                    EffacerChamps();
                    MessageBox.Show("Client modifié avec succès !", "Succès",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                Logger.LogErreur("frmClient.Modifier", ex);
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dgClient.CurrentRow == null) return;
            if (MessageBox.Show("Confirmer la suppression ?", "Suppression",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                int id = (int)dgClient.CurrentRow.Cells["IdPersonne"].Value;
                var client = db.Clients.Find(id);
                if (client != null) { db.Clients.Remove(client); db.SaveChanges(); EffacerChamps(); }
            }
            catch (Exception ex)
            {
                Logger.LogErreur("frmClient.Supprimer", ex);
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSelectionner_Click(object sender, EventArgs e)
        {
            if (dgClient.CurrentRow == null) return;
            txtNom.Text         = dgClient.CurrentRow.Cells["NomCompletPersonne"].Value?.ToString();
            txtIdentifiant.Text = dgClient.CurrentRow.Cells["IdentifiantPersonne"].Value?.ToString();
            txtEmail.Text       = dgClient.CurrentRow.Cells["EmailPersonne"].Value?.ToString();
            txtTel.Text         = dgClient.CurrentRow.Cells["TelPersonne"].Value?.ToString();
            txtAdresse.Text     = dgClient.CurrentRow.Cells["AddressePersonne"].Value?.ToString();
            txtProfession.Text  = dgClient.CurrentRow.Cells["ProfessionClient"].Value?.ToString();
        }

        private void btnEffacer_Click(object sender, EventArgs e) => EffacerChamps();
    }
}
