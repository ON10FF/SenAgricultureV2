using SenAgriculture.Helpers;
using SenAgriculture.Models;
using SenAgriculture.Services;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SenAgriculture.Views.Personnes
{
    public partial class frmCultivateur : Form
    {
        AgricultureContext db = new AgricultureContext();

        public frmCultivateur() { InitializeComponent(); StyleForm(); }

        private void StyleForm()
        {
            this.BackColor = StyleHelper.GrisClair;
            StyleHelper.StylerDataGrid(dgCultivateur);
            StyleHelper.StylerBouton(btnAjouter,     StyleHelper.VertPrincipal);
            StyleHelper.StylerBouton(btnModifier,    Color.FromArgb(255, 140, 0));
            StyleHelper.StylerBouton(btnSupprimer,   StyleHelper.Rouge);
            StyleHelper.StylerBouton(btnSelectionner,Color.FromArgb(70, 130, 180));
            StyleHelper.StylerBouton(btnEffacer,     Color.Gray);
        }

        private void frmCultivateur_Load(object sender, EventArgs e)
        {
            ChargerFacilitateurs();
            ChargerCultivateurs();
        }

        private void ChargerFacilitateurs()
        {
            try
            {
                cmbFacilitateur.DataSource    = db.Facilitateurs.ToList();
                cmbFacilitateur.DisplayMember = "NomCompletPersonne";
                cmbFacilitateur.ValueMember   = "IdPersonne";
            }
            catch (Exception ex) { Logger.LogErreur("frmCultivateur.ChargerFacilitateurs", ex); }
        }

        private void ChargerCultivateurs()
        {
            try
            {
                dgCultivateur.DataSource = db.Cultuvateurs.Select(c => new {
                    c.IdPersonne,
                    c.NomCompletPersonne,
                    c.EmailPersonne,
                    c.TelPersonne,
                    c.NineaCultuvateur,
                    c.RccmCultuvateur,
                    c.OrganisationFacilitateur
                }).ToList();
            }
            catch (Exception ex) { Logger.LogErreur("frmCultivateur.Charger", ex); }
        }

        private void EffacerChamps()
        {
            txtNom.Clear(); txtEmail.Clear(); txtTel.Clear();
            txtAdresse.Clear(); txtNinea.Clear(); txtRccm.Clear();
            ChargerCultivateurs(); txtNom.Focus();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text)) {
                MessageBox.Show("Le nom est obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            try
            {
                // Cultuvateur hérite de Facilitateur dans le modèle
                db.Cultuvateurs.Add(new Cultuvateur {
                    NomCompletPersonne       = txtNom.Text.Trim(),
                    IdentifiantPersonne      = txtEmail.Text.Trim().Split('@')[0] + "_cult",
                    MotDePassePersonne       = PasswordSecurity.Hasher(PasswordSecurity.GenererMotDePasseTemporaire()),
                    EmailPersonne            = txtEmail.Text.Trim(),
                    TelPersonne              = txtTel.Text.Trim(),
                    AddressePersonne         = txtAdresse.Text.Trim(),
                    OrganisationFacilitateur = cmbFacilitateur.SelectedItem is Facilitateur fac
                                               ? fac.OrganisationFacilitateur : "",
                    NineaCultuvateur         = txtNinea.Text.Trim(),
                    RccmCultuvateur          = txtRccm.Text.Trim()
                });
                db.SaveChanges(); EffacerChamps();
                MessageBox.Show("Cultivateur ajouté !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { Logger.LogErreur("frmCultivateur.Ajouter", ex); MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dgCultivateur.CurrentRow == null) return;
            try
            {
                int id = (int)dgCultivateur.CurrentRow.Cells["IdPersonne"].Value;
                var c = db.Cultuvateurs.Find(id);
                if (c != null) {
                    c.NomCompletPersonne   = txtNom.Text.Trim();
                    c.EmailPersonne        = txtEmail.Text.Trim();
                    c.TelPersonne          = txtTel.Text.Trim();
                    c.AddressePersonne     = txtAdresse.Text.Trim();
                    c.NineaCultuvateur     = txtNinea.Text.Trim();
                    c.RccmCultuvateur      = txtRccm.Text.Trim();
                    db.SaveChanges(); EffacerChamps();
                    MessageBox.Show("Cultivateur modifié !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex) { Logger.LogErreur("frmCultivateur.Modifier", ex); MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dgCultivateur.CurrentRow == null) return;
            if (MessageBox.Show("Confirmer la suppression ?", "Suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                int id = (int)dgCultivateur.CurrentRow.Cells["IdPersonne"].Value;
                var c = db.Cultuvateurs.Find(id);
                if (c != null) { db.Cultuvateurs.Remove(c); db.SaveChanges(); EffacerChamps(); }
            }
            catch (Exception ex) { Logger.LogErreur("frmCultivateur.Supprimer", ex); MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnSelectionner_Click(object sender, EventArgs e)
        {
            if (dgCultivateur.CurrentRow == null) return;
            txtNom.Text   = dgCultivateur.CurrentRow.Cells["NomCompletPersonne"].Value?.ToString();
            txtEmail.Text = dgCultivateur.CurrentRow.Cells["EmailPersonne"].Value?.ToString();
            txtTel.Text   = dgCultivateur.CurrentRow.Cells["TelPersonne"].Value?.ToString();
            txtNinea.Text = dgCultivateur.CurrentRow.Cells["NineaCultuvateur"].Value?.ToString();
            txtRccm.Text  = dgCultivateur.CurrentRow.Cells["RccmCultuvateur"].Value?.ToString();
        }

        private void btnEffacer_Click(object sender, EventArgs e) => EffacerChamps();
    }
}
