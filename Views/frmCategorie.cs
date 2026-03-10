using SenAgriculture.Helpers;
using SenAgriculture.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SenAgriculture.Views
{
    public partial class frmCategorie : Form
    {
        public frmCategorie()
        {
            InitializeComponent();
            StyleForm();
        }

        private void StyleForm()
        {
            this.BackColor = StyleHelper.GrisClair;
            StyleHelper.StylerDataGrid(dgCategorie);
            StyleHelper.StylerBouton(btnAjouter,    StyleHelper.VertPrincipal);
            StyleHelper.StylerBouton(btnModifier,   Color.FromArgb(255, 140, 0));
            StyleHelper.StylerBouton(btnSupprimer,  StyleHelper.Rouge);
            StyleHelper.StylerBouton(btnSelectionner, Color.FromArgb(70, 130, 180));
            StyleHelper.StylerBouton(btnEffacer,    Color.Gray);
        }

        private void frmCategorie_Load(object sender, EventArgs e) => ChargerCategories();

        private void ChargerCategories()
        {
            try
            {
                using (var db = new AgricultureContext())
                    dgCategorie.DataSource = db.Categories
                        .Select(c => new { c.IdCategorie, c.Libelle, c.DescriptionCategorie })
                        .ToList();
            }
            catch (Exception ex) { Logger.LogErreur("frmCategorie.Charger", ex); }
        }

        private void EffacerChamps()
        {
            txtLibelle.Clear(); txtDescription.Clear();
            ChargerCategories(); txtLibelle.Focus();
        }

        private bool ValiderSaisie()
        {
            if (string.IsNullOrWhiteSpace(txtLibelle.Text))
            {
                MessageBox.Show("Le libellé est obligatoire.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLibelle.Focus(); return false;
            }
            return true;
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (!ValiderSaisie()) return;
            try
            {
                using (var db = new AgricultureContext())
                {
                    db.Categories.Add(new Categorie
                    {
                        Libelle              = txtLibelle.Text.Trim(),
                        DescriptionCategorie = txtDescription.Text.Trim()
                    });
                    db.SaveChanges();
                }
                EffacerChamps();
                MessageBox.Show("Catégorie ajoutée !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Logger.LogErreur("frmCategorie.Ajouter", ex);
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dgCategorie.CurrentRow == null || !ValiderSaisie()) return;
            try
            {
                int id = (int)dgCategorie.CurrentRow.Cells["IdCategorie"].Value;
                using (var db = new AgricultureContext())
                {
                    var cat = db.Categories.Find(id);
                    if (cat != null)
                    {
                        cat.Libelle              = txtLibelle.Text.Trim();
                        cat.DescriptionCategorie = txtDescription.Text.Trim();
                        db.SaveChanges();
                    }
                }
                EffacerChamps();
                MessageBox.Show("Catégorie modifiée !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Logger.LogErreur("frmCategorie.Modifier", ex);
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dgCategorie.CurrentRow == null) return;
            if (MessageBox.Show("Confirmer la suppression ?", "Suppression",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                int id = (int)dgCategorie.CurrentRow.Cells["IdCategorie"].Value;
                using (var db = new AgricultureContext())
                {
                    var cat = db.Categories.Find(id);
                    if (cat != null) { db.Categories.Remove(cat); db.SaveChanges(); }
                }
                EffacerChamps();
            }
            catch (Exception ex)
            {
                Logger.LogErreur("frmCategorie.Supprimer", ex);
                MessageBox.Show("Impossible de supprimer : cette catégorie est peut-être utilisée par des produits.",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSelectionner_Click(object sender, EventArgs e)
        {
            if (dgCategorie.CurrentRow == null) return;
            txtLibelle.Text     = dgCategorie.CurrentRow.Cells["Libelle"].Value?.ToString();
            txtDescription.Text = dgCategorie.CurrentRow.Cells["DescriptionCategorie"].Value?.ToString();
        }

        private void btnEffacer_Click(object sender, EventArgs e) => EffacerChamps();
    }
}
