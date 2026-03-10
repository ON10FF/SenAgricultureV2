using SenAgriculture.Helpers;
using SenAgriculture.Models;
using SenAgriculture.Repositories;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SenAgriculture.Views
{
    public partial class frmCommande : Form
    {
        AgricultureContext db = new AgricultureContext();
        private readonly CommandeRepository _repo = new CommandeRepository();

        public frmCommande()
        {
            InitializeComponent();
            StyleForm();
        }

        private void StyleForm()
        {
            this.BackColor = StyleHelper.GrisClair;
            StyleHelper.StylerDataGrid(dgCommande);
            StyleHelper.StylerDataGrid(dgDetails);
            StyleHelper.StylerBouton(btnNouvelleCommande, StyleHelper.VertPrincipal);
            StyleHelper.StylerBouton(btnAjouterProduit, Color.FromArgb(70, 130, 180));
            StyleHelper.StylerBouton(btnValider, StyleHelper.VertFonce);
            StyleHelper.StylerBouton(btnSupprimer, StyleHelper.Rouge);
        }

        private void frmCommande_Load(object sender, EventArgs e)
        {
            try
            {
                cmbClient.DataSource    = db.Clients.ToList();
                cmbClient.DisplayMember = "NomCompletPersonne";
                cmbClient.ValueMember   = "IdPersonne";

                cmbProduit.DataSource    = db.Produits.ToList();
                cmbProduit.DisplayMember = "LibelleProduit";
                cmbProduit.ValueMember   = "IdProduit";

                ChargerCommandes();
            }
            catch (Exception ex) { Logger.LogErreur("frmCommande.Load", ex); }
        }

        private void ChargerCommandes()
        {
            try
            {
                dgCommande.DataSource = db.Commandes.Select(c => new {
                    c.IdCommande,
                    Client    = c.Client.NomCompletPersonne,
                    c.DateCommande,
                    Statut    = c.IsValidee ? "✅ Validée" : (c.IsCommande ? "🔄 En cours" : "📝 Brouillon")
                }).ToList();
            }
            catch (Exception ex) { Logger.LogErreur("frmCommande.ChargerCommandes", ex); }
        }

        private void btnNouvelleCommande_Click(object sender, EventArgs e)
        {
            if (cmbClient.SelectedValue == null) return;
            try
            {
                var cmd = new Commande
                {
                    IdClient     = (int)cmbClient.SelectedValue,
                    DateCommande = DateTime.Now,
                    IsCommande   = false
                };
                db.Commandes.Add(cmd);
                db.SaveChanges();
                ChargerCommandes();
                MessageBox.Show($"Commande #{cmd.IdCommande} créée !", "Succès",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Logger.LogErreur("frmCommande.NouvelleCommande", ex);
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAjouterProduit_Click(object sender, EventArgs e)
        {
            if (dgCommande.CurrentRow == null || cmbProduit.SelectedValue == null) return;
            if (!int.TryParse(txtQte.Text, out int qte) || qte <= 0)
            {
                MessageBox.Show("Quantité invalide.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                int idCmd  = (int)dgCommande.CurrentRow.Cells["IdCommande"].Value;
                var cmd    = db.Commandes.Find(idCmd);
                if (cmd != null && cmd.IsValidee)
                {
                    MessageBox.Show("Impossible de modifier une commande déjà validée.", "Erreur",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var produit    = db.Produits.Find((int)cmbProduit.SelectedValue);

                // ✅ Vérification stock disponible AVANT d'ajouter
                int stockDispo = db.Stocks
                    .Where(s => s.IdProduit == produit.IdProduit)
                    .Sum(s => (int?)s.QuantiteStock) ?? 0;

                if (stockDispo < qte)
                {
                    MessageBox.Show(
                        $"⚠️ Stock insuffisant pour : {produit.LibelleProduit}\n" +
                        $"Disponible : {stockDispo} | Demandé : {qte}",
                        "Stock insuffisant", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                db.DetailsCommandes.Add(new DetailsCommande
                {
                    IdCommande   = idCmd,
                    IdProduit    = produit.IdProduit,
                    Quantite     = qte,
                    PrixUnitaire = produit.PrixUnitaireMin
                });
                if (cmd != null) cmd.IsCommande = true;
                db.SaveChanges();
                ChargerDetails(idCmd);
                ChargerCommandes();
                txtQte.Clear();
            }
            catch (Exception ex)
            {
                Logger.LogErreur("frmCommande.AjouterProduit", ex);
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChargerDetails(int idCommande)
        {
            try
            {
                dgDetails.DataSource = db.DetailsCommandes
                    .Where(d => d.IdCommande == idCommande)
                    .Select(d => new {
                        d.IdDetailsCommande,
                        Produit      = d.Produit.LibelleProduit,
                        d.Quantite,
                        PrixUnitaire = d.PrixUnitaire,
                        Total        = d.Quantite * d.PrixUnitaire
                    }).ToList();

                double total = db.DetailsCommandes
                    .Where(d => d.IdCommande == idCommande)
                    .Sum(d => (double?)(d.Quantite * d.PrixUnitaire)) ?? 0;
                lblTotal.Text = $"Total : {total:N0} FCFA";
            }
            catch (Exception ex) { Logger.LogErreur("frmCommande.ChargerDetails", ex); }
        }

        private void dgCommande_SelectionChanged(object sender, EventArgs e)
        {
            if (dgCommande.CurrentRow == null) return;
            int idCmd = (int)dgCommande.CurrentRow.Cells["IdCommande"].Value;
            ChargerDetails(idCmd);
        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            if (dgCommande.CurrentRow == null) return;
            int idCmd = (int)dgCommande.CurrentRow.Cells["IdCommande"].Value;
            if (MessageBox.Show(
                "Valider cette commande ?\nLe stock sera décrémenté et la commande ne pourra plus être modifiée.",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                // ✅ Utilise la transaction du CommandeRepository
                _repo.ValiderCommande(idCmd);
                ChargerCommandes();
                dgDetails.DataSource = null;
                lblTotal.Text = "Total : 0 FCFA";
                MessageBox.Show("✅ Commande validée et stock mis à jour !", "Succès",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Logger.LogErreur("frmCommande.Valider", ex);
                MessageBox.Show("Erreur de validation :\n" + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dgCommande.CurrentRow == null) return;
            int idCmd = (int)dgCommande.CurrentRow.Cells["IdCommande"].Value;
            var cmd   = db.Commandes.Find(idCmd);
            if (cmd != null && cmd.IsValidee)
            {
                MessageBox.Show("Impossible de supprimer une commande validée.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Supprimer cette commande ?", "Suppression",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                _repo.Delete(idCmd);
                dgDetails.DataSource = null;
                lblTotal.Text = "Total : 0 FCFA";
                ChargerCommandes();
            }
            catch (Exception ex)
            {
                Logger.LogErreur("frmCommande.Supprimer", ex);
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
