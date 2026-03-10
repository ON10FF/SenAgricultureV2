using SenAgriculture.Helpers;
using SenAgriculture.Models;
using SenAgriculture.Services;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SenAgriculture.Views.Personnes
{
    public partial class frmFacilitateur : Form
    {
        AgricultureContext db = new AgricultureContext();

        public frmFacilitateur() { InitializeComponent(); StyleForm(); }

        private void StyleForm()
        {
            this.BackColor = StyleHelper.GrisClair;
            StyleHelper.StylerDataGrid(dgFacilitateur);
            StyleHelper.StylerBouton(btnAjouter,     StyleHelper.VertPrincipal);
            StyleHelper.StylerBouton(btnModifier,    Color.FromArgb(255, 140, 0));
            StyleHelper.StylerBouton(btnSupprimer,   StyleHelper.Rouge);
            StyleHelper.StylerBouton(btnSelectionner,Color.FromArgb(70, 130, 180));
            StyleHelper.StylerBouton(btnEffacer,     Color.Gray);
        }

        private void frmFacilitateur_Load(object sender, EventArgs e) => ChargerFacilitateurs();

        private void ChargerFacilitateurs()
        {
            try
            {
                dgFacilitateur.DataSource = db.Facilitateurs.Select(f => new {
                    f.IdPersonne, f.NomCompletPersonne, f.EmailPersonne,
                    f.TelPersonne, f.OrganisationFacilitateur, f.AddressePersonne
                }).ToList();
            }
            catch (Exception ex) { Logger.LogErreur("frmFacilitateur.Charger", ex); }
        }

        private void EffacerChamps()
        {
            txtNom.Clear(); txtEmail.Clear(); txtTel.Clear();
            txtAdresse.Clear(); txtOrganisation.Clear();
            ChargerFacilitateurs(); txtNom.Focus();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text)) {
                MessageBox.Show("Le nom est obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            try
            {
                db.Facilitateurs.Add(new Facilitateur {
                    NomCompletPersonne       = txtNom.Text.Trim(),
                    IdentifiantPersonne      = txtEmail.Text.Trim().Split('@')[0] + "_fac",
                    MotDePassePersonne       = PasswordSecurity.Hasher(PasswordSecurity.GenererMotDePasseTemporaire()),
                    EmailPersonne            = txtEmail.Text.Trim(),
                    TelPersonne              = txtTel.Text.Trim(),
                    AddressePersonne         = txtAdresse.Text.Trim(),
                    OrganisationFacilitateur = txtOrganisation.Text.Trim()
                });
                db.SaveChanges(); EffacerChamps();
                MessageBox.Show("Facilitateur ajouté !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { Logger.LogErreur("frmFacilitateur.Ajouter", ex); MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dgFacilitateur.CurrentRow == null) return;
            try
            {
                int id = (int)dgFacilitateur.CurrentRow.Cells["IdPersonne"].Value;
                var f = db.Facilitateurs.Find(id);
                if (f != null) {
                    f.NomCompletPersonne       = txtNom.Text.Trim();
                    f.EmailPersonne            = txtEmail.Text.Trim();
                    f.TelPersonne              = txtTel.Text.Trim();
                    f.AddressePersonne         = txtAdresse.Text.Trim();
                    f.OrganisationFacilitateur = txtOrganisation.Text.Trim();
                    db.SaveChanges(); EffacerChamps();
                    MessageBox.Show("Facilitateur modifié !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex) { Logger.LogErreur("frmFacilitateur.Modifier", ex); MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dgFacilitateur.CurrentRow == null) return;
            if (MessageBox.Show("Confirmer la suppression ?", "Suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                int id = (int)dgFacilitateur.CurrentRow.Cells["IdPersonne"].Value;
                var f = db.Facilitateurs.Find(id);
                if (f != null) { db.Facilitateurs.Remove(f); db.SaveChanges(); EffacerChamps(); }
            }
            catch (Exception ex) { Logger.LogErreur("frmFacilitateur.Supprimer", ex); MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnSelectionner_Click(object sender, EventArgs e)
        {
            if (dgFacilitateur.CurrentRow == null) return;
            txtNom.Text          = dgFacilitateur.CurrentRow.Cells["NomCompletPersonne"].Value?.ToString();
            txtEmail.Text        = dgFacilitateur.CurrentRow.Cells["EmailPersonne"].Value?.ToString();
            txtTel.Text          = dgFacilitateur.CurrentRow.Cells["TelPersonne"].Value?.ToString();
            txtAdresse.Text      = dgFacilitateur.CurrentRow.Cells["AddressePersonne"].Value?.ToString();
            txtOrganisation.Text = dgFacilitateur.CurrentRow.Cells["OrganisationFacilitateur"].Value?.ToString();
        }

        private void btnEffacer_Click(object sender, EventArgs e) => EffacerChamps();
    }
}
