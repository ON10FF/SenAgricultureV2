using SenAgriculture.Helpers;
using SenAgriculture.Services;
using SenAgriculture.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SenAgriculture.Views.Personnes
{
    public partial class frmAgriculteur : Form
    {
        AgricultureContext db = new AgricultureContext();

        public frmAgriculteur()
        {
            InitializeComponent();
            StyleForm();
        }

        private void StyleForm()
        {
            this.BackColor = StyleHelper.GrisClair;
            StyleHelper.StylerDataGrid(dgAgriculteur);
            StyleHelper.StylerBouton(btnAjouter,     StyleHelper.VertPrincipal);
            StyleHelper.StylerBouton(btnModifier,    Color.FromArgb(255, 140, 0));
            StyleHelper.StylerBouton(btnSupprimer,   StyleHelper.Rouge);
            StyleHelper.StylerBouton(btnSelectionner,Color.FromArgb(70, 130, 180));
            StyleHelper.StylerBouton(btnEffacer,     Color.Gray);
        }

        private void frmAgriculteur_Load(object sender, EventArgs e) => ChargerAgriculteurs();

        private void ChargerAgriculteurs()
        {
            try
            {
                dgAgriculteur.DataSource = db.Agriculteurs.Select(a => new {
                    a.IdPersonne,
                    a.NomCompletPersonne,
                    a.EmailPersonne,
                    a.TelPersonne,
                    a.ExploitationAgriculteur,
                    a.TypeAgriculteur,
                    a.RegionAgriculteur,
                    a.DepartementAgriculteur,
                    a.SuperficieAgriculteur
                }).ToList();
            }
            catch (Exception ex) { Logger.LogErreur("frmAgriculteur.Charger", ex); }
        }

        private void EffacerChamps()
        {
            txtNom.Clear(); txtEmail.Clear(); txtTel.Clear(); txtAdresse.Clear();
            txtExploitation.Clear(); txtType.Clear(); txtRegion.Clear();
            txtDepartement.Clear(); txtCommune.Clear(); txtVille.Clear();
            txtSuperficie.Clear();
            ChargerAgriculteurs(); txtNom.Focus();
        }

        private bool Valider()
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                MessageBox.Show("Le nom est obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (!Valider()) return;
            try
            {
                double superficie = 0;
                double.TryParse(txtSuperficie.Text, out superficie);

                db.Agriculteurs.Add(new Agriculteur
                {
                    NomCompletPersonne       = txtNom.Text.Trim(),
                    IdentifiantPersonne      = txtEmail.Text.Trim().Split('@')[0] + "_agri",
                    MotDePassePersonne       = PasswordSecurity.Hasher(PasswordSecurity.GenererMotDePasseTemporaire()),
                    EmailPersonne            = txtEmail.Text.Trim(),
                    TelPersonne              = txtTel.Text.Trim(),
                    AddressePersonne         = txtAdresse.Text.Trim(),
                    ExploitationAgriculteur  = txtExploitation.Text.Trim(),
                    TypeAgriculteur          = txtType.Text.Trim(),
                    RegionAgriculteur        = txtRegion.Text.Trim(),
                    DepartementAgriculteur   = txtDepartement.Text.Trim(),
                    CommuneAgriculteur       = txtCommune.Text.Trim(),
                    VilleVillageAgriculteur  = txtVille.Text.Trim(),
                    SuperficieAgriculteur    = superficie,
                    LocalisationAgriculteur  = $"{txtRegion.Text.Trim()}, {txtDepartement.Text.Trim()}"
                });
                db.SaveChanges();
                EffacerChamps();
                MessageBox.Show("Agriculteur ajouté avec succès !", "Succès",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Logger.LogErreur("frmAgriculteur.Ajouter", ex);
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dgAgriculteur.CurrentRow == null || !Valider()) return;
            try
            {
                int id = (int)dgAgriculteur.CurrentRow.Cells["IdPersonne"].Value;
                var agri = db.Agriculteurs.Find(id);
                if (agri != null)
                {
                    double superficie = 0;
                    double.TryParse(txtSuperficie.Text, out superficie);
                    agri.NomCompletPersonne      = txtNom.Text.Trim();
                    agri.EmailPersonne           = txtEmail.Text.Trim();
                    agri.TelPersonne             = txtTel.Text.Trim();
                    agri.AddressePersonne        = txtAdresse.Text.Trim();
                    agri.ExploitationAgriculteur = txtExploitation.Text.Trim();
                    agri.TypeAgriculteur         = txtType.Text.Trim();
                    agri.RegionAgriculteur       = txtRegion.Text.Trim();
                    agri.DepartementAgriculteur  = txtDepartement.Text.Trim();
                    agri.CommuneAgriculteur      = txtCommune.Text.Trim();
                    agri.VilleVillageAgriculteur = txtVille.Text.Trim();
                    agri.SuperficieAgriculteur   = superficie;
                    agri.LocalisationAgriculteur = $"{txtRegion.Text.Trim()}, {txtDepartement.Text.Trim()}";
                    db.SaveChanges();
                    EffacerChamps();
                    MessageBox.Show("Agriculteur modifié !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                Logger.LogErreur("frmAgriculteur.Modifier", ex);
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dgAgriculteur.CurrentRow == null) return;
            if (MessageBox.Show("Confirmer la suppression ?", "Suppression",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                int id = (int)dgAgriculteur.CurrentRow.Cells["IdPersonne"].Value;
                var agri = db.Agriculteurs.Find(id);
                if (agri != null) { db.Agriculteurs.Remove(agri); db.SaveChanges(); EffacerChamps(); }
            }
            catch (Exception ex)
            {
                Logger.LogErreur("frmAgriculteur.Supprimer", ex);
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSelectionner_Click(object sender, EventArgs e)
        {
            if (dgAgriculteur.CurrentRow == null) return;
            txtNom.Text         = dgAgriculteur.CurrentRow.Cells["NomCompletPersonne"].Value?.ToString();
            txtEmail.Text       = dgAgriculteur.CurrentRow.Cells["EmailPersonne"].Value?.ToString();
            txtTel.Text         = dgAgriculteur.CurrentRow.Cells["TelPersonne"].Value?.ToString();
            txtExploitation.Text= dgAgriculteur.CurrentRow.Cells["ExploitationAgriculteur"].Value?.ToString();
            txtType.Text        = dgAgriculteur.CurrentRow.Cells["TypeAgriculteur"].Value?.ToString();
            txtRegion.Text      = dgAgriculteur.CurrentRow.Cells["RegionAgriculteur"].Value?.ToString();
            txtDepartement.Text = dgAgriculteur.CurrentRow.Cells["DepartementAgriculteur"].Value?.ToString();
            txtSuperficie.Text  = dgAgriculteur.CurrentRow.Cells["SuperficieAgriculteur"].Value?.ToString();
        }

        private void btnEffacer_Click(object sender, EventArgs e) => EffacerChamps();
    }
}
