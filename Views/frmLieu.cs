using SenAgriculture.Helpers;
using SenAgriculture.Models;
using System;
using System.Linq;
using System.Windows.Forms;
using Color = System.Drawing.Color;

namespace SenAgriculture.Views
{
    public partial class frmLieu : Form
    {
        AgricultureContext db = new AgricultureContext();

        public frmLieu()
        {
            InitializeComponent();
            StyleForm();
        }

        private void StyleForm()
        {
            this.BackColor = Color.FromArgb(245, 245, 245);
            StyleHelper.StylerDataGrid(dgRegion);
            StyleHelper.StylerDataGrid(dgDepartement);
            StyleHelper.StylerBouton(btnAjouterRegion, StyleHelper.VertPrincipal);
            StyleHelper.StylerBouton(btnSupprimerRegion, StyleHelper.Rouge);
            StyleHelper.StylerBouton(btnAjouterDept, StyleHelper.VertPrincipal);
            StyleHelper.StylerBouton(btnSupprimerDept, StyleHelper.Rouge);
        }

        private void frmLieu_Load(object sender, EventArgs e)
        {
            ChargerRegions();
        }

        private void ChargerRegions()
        {
            dgRegion.DataSource = db.Regions.Select(r => new {
                r.IdRegion,
                r.NomRegion,
                NbDepartements = r.Departements.Count()
            }).ToList();
        }

        private void ChargerDepartements(int idRegion)
        {
            dgDepartement.DataSource = db.Departements
                .Where(d => d.IdRegion == idRegion)
                .Select(d => new { d.IdDepartement, d.Nom })
                .ToList();
        }

        private void dgRegion_SelectionChanged(object sender, EventArgs e)
        {
            if (dgRegion.CurrentRow == null) return;
            int idRegion = (int)dgRegion.CurrentRow.Cells["IdRegion"].Value;
            ChargerDepartements(idRegion);
            txtNomDept.Tag = idRegion; // Stocker l'id région sélectionnée
        }

        // ─── Régions ──────────────────────────────────────────────────────

        private void btnAjouterRegion_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNomRegion.Text))
            {
                MessageBox.Show("Le nom de la région est obligatoire.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                db.Regions.Add(new SenAgriculture.Models.Region { NomRegion = txtNomRegion.Text.Trim() });
                db.SaveChanges();
                txtNomRegion.Clear();
                ChargerRegions();
            }
            catch (Exception ex)
            {
                Logger.LogErreur("AjouterRegion", ex);
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSupprimerRegion_Click(object sender, EventArgs e)
        {
            if (dgRegion.CurrentRow == null) return;
            int id = (int)dgRegion.CurrentRow.Cells["IdRegion"].Value;
            if (MessageBox.Show("Supprimer cette région et tous ses départements ?", "Confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    var depts = db.Departements.Where(d => d.IdRegion == id).ToList();
                    db.Departements.RemoveRange(depts);
                    var region = db.Regions.Find(id);
                    if (region != null) db.Regions.Remove(region);
                    db.SaveChanges();
                    dgDepartement.DataSource = null;
                    ChargerRegions();
                }
                catch (Exception ex)
                {
                    Logger.LogErreur("SupprimerRegion", ex);
                    MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ─── Départements ─────────────────────────────────────────────────

        private void btnAjouterDept_Click(object sender, EventArgs e)
        {
            if (dgRegion.CurrentRow == null)
            {
                MessageBox.Show("Sélectionnez d'abord une région.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtNomDept.Text))
            {
                MessageBox.Show("Le nom du département est obligatoire.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                int idRegion = (int)dgRegion.CurrentRow.Cells["IdRegion"].Value;
                db.Departements.Add(new Departement
                {
                    Nom = txtNomDept.Text.Trim(),
                    IdRegion = idRegion
                });
                db.SaveChanges();
                txtNomDept.Clear();
                ChargerDepartements(idRegion);
                ChargerRegions();
            }
            catch (Exception ex)
            {
                Logger.LogErreur("AjouterDepartement", ex);
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSupprimerDept_Click(object sender, EventArgs e)
        {
            if (dgDepartement.CurrentRow == null) return;
            int id = (int)dgDepartement.CurrentRow.Cells["IdDepartement"].Value;
            if (MessageBox.Show("Supprimer ce département ?", "Confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    var dept = db.Departements.Find(id);
                    if (dept != null) { db.Departements.Remove(dept); db.SaveChanges(); }
                    int idRegion = (int)dgRegion.CurrentRow.Cells["IdRegion"].Value;
                    ChargerDepartements(idRegion);
                    ChargerRegions();
                }
                catch (Exception ex)
                {
                    Logger.LogErreur("SupprimerDepartement", ex);
                    MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}