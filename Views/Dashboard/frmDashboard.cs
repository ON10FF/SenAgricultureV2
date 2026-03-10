using SenAgriculture.Helpers;
using SenAgriculture.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SenAgriculture.Views.Dashboard
{
    public partial class frmDashboard : Form
    {
        AgricultureContext db = new AgricultureContext();

        public frmDashboard() { InitializeComponent(); StyleForm(); }

        private void StyleForm()
        {
            this.BackColor = Color.FromArgb(240, 245, 240);
            StyleHelper.StylerDataGrid(dgDernieresCommandes);
        }

        private void frmDashboard_Load(object sender, EventArgs e) => ChargerDashboard();

        private void ChargerDashboard()
        {
            try
            {
                // Compteurs
                int nbClients      = db.Clients.Count();
                int nbAgriculteurs = db.Agriculteurs.Count();
                int nbProduits     = db.Produits.Count();
                int nbCommandes    = db.Commandes.Count();
                int nbValidees     = db.Commandes.Count(c => c.IsValidee);
                double totalVentes = db.DetailsCommandes
                    .Where(d => d.Commande.IsValidee)
                    .Sum(d => (double?)(d.Quantite * d.PrixUnitaire)) ?? 0;

                // Alertes stock bas (< 10 unités)
                int nbStockBas = db.Stocks
                    .GroupBy(s => s.IdProduit)
                    .Count(g => g.Sum(s => s.QuantiteStock) < 10);

                // Mise à jour des cartes
                lblNbClients.Text      = nbClients.ToString();
                lblNbAgriculteurs.Text = nbAgriculteurs.ToString();
                lblNbProduits.Text     = nbProduits.ToString();
                lblNbCommandes.Text    = $"{nbValidees}/{nbCommandes}";
                lblTotalVentes.Text    = $"{totalVentes:N0} FCFA";
                lblStockBas.Text       = nbStockBas > 0
                    ? $"⚠️ {nbStockBas} produit(s) en rupture !"
                    : "✅ Stocks OK";
                lblStockBas.ForeColor  = nbStockBas > 0 ? Color.Crimson : Color.DarkGreen;

                // Dernières commandes
                dgDernieresCommandes.DataSource = db.Commandes
                    .OrderByDescending(c => c.DateCommande)
                    .Take(10)
                    .Select(c => new {
                        c.IdCommande,
                        Client  = c.Client.NomCompletPersonne,
                        c.DateCommande,
                        Statut  = c.IsValidee ? "✅ Validée" : (c.IsCommande ? "🔄 En cours" : "📝 Brouillon"),
                        Total   = c.Details.Sum(d => d.Quantite * d.PrixUnitaire)
                    }).ToList();

                Logger.LogInfo("Dashboard", "Tableau de bord chargé avec succès.");
            }
            catch (Exception ex)
            {
                Logger.LogErreur("frmDashboard.Charger", ex);
            }
        }

        private void btnActualiser_Click(object sender, EventArgs e) => ChargerDashboard();
    }
}
