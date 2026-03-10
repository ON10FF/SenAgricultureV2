using SenAgriculture.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SenAgriculture.Views
{
    public partial class frmStock : Form
    {
        AgricultureContext db = new AgricultureContext();

        public frmStock()
        {
            InitializeComponent();
            StyleForm();
        }

        private void StyleForm()
        {
            this.BackColor = StyleHelper.GrisClair;
            StyleHelper.StylerDataGrid(dgStock);
            StyleHelper.StylerBouton(btnAjouter, StyleHelper.VertPrincipal);
            StyleHelper.StylerBouton(btnSupprimer, StyleHelper.Rouge);
            StyleHelper.StylerBouton(btnEffacer, Color.Gray);
        }

        private void frmStock_Load(object sender, EventArgs e)
        {
            cmbProduit.DataSource = db.Produits.ToList();
            cmbProduit.DisplayMember = "LibelleProduit";
            cmbProduit.ValueMember = "IdProduit";
            ChargerStock();
        }

        private void ChargerStock()
        {
            dgStock.DataSource = db.Stocks.Select(s => new {
                s.Id,
                Produit = s.Produit.LibelleProduit,
                s.QuantiteStock,
                s.Pu,
                s.Date,
                s.DateDispo
            }).ToList();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (cmbProduit.SelectedValue == null) return;
            if (!int.TryParse(txtQuantite.Text, out int qte) || qte <= 0)
            {
                MessageBox.Show("Quantité invalide.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!double.TryParse(txtPu.Text, out double pu) || pu <= 0)
            {
                MessageBox.Show("Prix unitaire invalide.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                db.Stocks.Add(new Stock
                {
                    IdProduit = (int)cmbProduit.SelectedValue,
                    QuantiteStock = qte,
                    Pu = pu,
                    Date = DateTime.Now,
                    DateDispo = dtpDateDispo.Value,
                    DatePaiement = DateTime.Now
                });
                db.SaveChanges();
                txtQuantite.Clear(); txtPu.Clear();
                ChargerStock();
                MessageBox.Show("Stock approvisionné avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dgStock.CurrentRow == null) return;
            if (MessageBox.Show("Confirmer la suppression ?", "Suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int id = (int)dgStock.CurrentRow.Cells["Id"].Value;
                var stock = db.Stocks.Find(id);
                if (stock != null) { db.Stocks.Remove(stock); db.SaveChanges(); ChargerStock(); }
            }
        }

        private void btnEffacer_Click(object sender, EventArgs e)
        {
            txtQuantite.Clear(); txtPu.Clear(); ChargerStock();
        }
    }
}
