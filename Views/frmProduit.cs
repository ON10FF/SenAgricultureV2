using SenAgriculture.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SenAgriculture.Views
{
    public partial class frmProduit : Form
    {
        AgricultureContext db = new AgricultureContext();

        public frmProduit()
        {
            InitializeComponent();
            StyleForm();
        }

        private void StyleForm()
        {
            this.BackColor = StyleHelper.GrisClair;
            StyleHelper.StylerDataGrid(dgProduit);
            StyleHelper.StylerBouton(btnAjouter, StyleHelper.VertPrincipal);
            StyleHelper.StylerBouton(btnModifier, Color.FromArgb(255, 140, 0));
            StyleHelper.StylerBouton(btnSupprimer, StyleHelper.Rouge);
            StyleHelper.StylerBouton(btnSelectionner, Color.FromArgb(70, 130, 180));
            StyleHelper.StylerBouton(btnEffacer, Color.Gray);
        }

        private void frmProduit_Load(object sender, EventArgs e)
        {
            ChargerCategories();
            ChargerUnites();
            ChargerProduits();
        }

        private void ChargerCategories()
        {
            cmbCategorie.DataSource = db.Categories.ToList();
            cmbCategorie.DisplayMember = "Libelle";
            cmbCategorie.ValueMember = "IdCategorie";
        }

        private void ChargerUnites()
        {
            cmbUnite.DataSource = db.UniteMesures.ToList();
            cmbUnite.DisplayMember = "LibelleUnite";
            cmbUnite.ValueMember = "IdUnite";
        }

        private void ChargerProduits()
        {
            dgProduit.DataSource = db.Produits.Select(p => new {
                p.IdProduit,
                p.LibelleProduit,
                Categorie = p.Categorie.Libelle,
                Unite = p.UniteMesure.LibelleUnite,
                p.PrixUnitaireMin,
                p.PrixUnitaireMax,
                p.DescriptionProduit
            }).ToList();
        }

        private void EffacerChamps()
        {
            txtLibelle.Clear();
            txtDescription.Clear();
            txtPrixMin.Clear();
            txtPrixMax.Clear();
            if (cmbCategorie.Items.Count > 0) cmbCategorie.SelectedIndex = 0;
            if (cmbUnite.Items.Count > 0) cmbUnite.SelectedIndex = 0;
            ChargerProduits();
            txtLibelle.Focus();
        }

        private bool ValiderSaisie()
        {
            if (string.IsNullOrWhiteSpace(txtLibelle.Text))
            {
                MessageBox.Show("Le libellé est obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            double min, max;
            if (!double.TryParse(txtPrixMin.Text, out min) || !double.TryParse(txtPrixMax.Text, out max))
            {
                MessageBox.Show("Les prix doivent être des nombres valides.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (min > max)
            {
                MessageBox.Show("Le prix minimum ne peut pas dépasser le prix maximum.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (!ValiderSaisie()) return;
            try
            {
                db.Produits.Add(new Produit
                {
                    LibelleProduit = txtLibelle.Text.Trim(),
                    DescriptionProduit = txtDescription.Text.Trim(),
                    PrixUnitaireMin = double.Parse(txtPrixMin.Text),
                    PrixUnitaireMax = double.Parse(txtPrixMax.Text),
                    CategorieId = (int)cmbCategorie.SelectedValue,
                    IdUniteMesure = (int)cmbUnite.SelectedValue
                });
                db.SaveChanges();
                EffacerChamps();
                MessageBox.Show("Produit ajouté avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dgProduit.CurrentRow == null || !ValiderSaisie()) return;
            try
            {
                int id = (int)dgProduit.CurrentRow.Cells["IdProduit"].Value;
                var prod = db.Produits.Find(id);
                if (prod != null)
                {
                    prod.LibelleProduit = txtLibelle.Text.Trim();
                    prod.DescriptionProduit = txtDescription.Text.Trim();
                    prod.PrixUnitaireMin = double.Parse(txtPrixMin.Text);
                    prod.PrixUnitaireMax = double.Parse(txtPrixMax.Text);
                    prod.CategorieId = (int)cmbCategorie.SelectedValue;
                    prod.IdUniteMesure = (int)cmbUnite.SelectedValue;
                    db.SaveChanges();
                    EffacerChamps();
                    MessageBox.Show("Produit modifié avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dgProduit.CurrentRow == null) return;
            if (MessageBox.Show("Confirmer la suppression ?", "Suppression",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int id = (int)dgProduit.CurrentRow.Cells["IdProduit"].Value;
                    var prod = db.Produits.Find(id);
                    if (prod != null) { db.Produits.Remove(prod); db.SaveChanges(); EffacerChamps(); }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSelectionner_Click(object sender, EventArgs e)
        {
            if (dgProduit.CurrentRow == null) return;
            txtLibelle.Text = dgProduit.CurrentRow.Cells["LibelleProduit"].Value?.ToString();
            txtDescription.Text = dgProduit.CurrentRow.Cells["DescriptionProduit"].Value?.ToString();
            txtPrixMin.Text = dgProduit.CurrentRow.Cells["PrixUnitaireMin"].Value?.ToString();
            txtPrixMax.Text = dgProduit.CurrentRow.Cells["PrixUnitaireMax"].Value?.ToString();
        }

        private void btnEffacer_Click(object sender, EventArgs e) => EffacerChamps();
    }
}
