using SenAgriculture.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace SenAgriculture.Repositories
{
    public class CommandeRepository : IRepository<Commande>
    {
        public List<Commande> GetAll()
        {
            using (var db = new AgricultureContext())
                return db.Commandes.Include(c => c.Client).ToList();
        }

        public Commande GetById(int id)
        {
            using (var db = new AgricultureContext())
                return db.Commandes
                    .Include(c => c.Client)
                    .Include(c => c.Details)
                    .FirstOrDefault(c => c.IdCommande == id);
        }

        public void Add(Commande entity)
        {
            using (var db = new AgricultureContext())
            { db.Commandes.Add(entity); db.SaveChanges(); }
        }

        public void Update(Commande entity)
        {
            using (var db = new AgricultureContext())
            {
                var existing = db.Commandes.Find(entity.IdCommande);
                if (existing != null)
                {
                    existing.IsCommande = entity.IsCommande;
                    existing.IsValidee = entity.IsValidee;
                    db.SaveChanges();
                }
            }
        }

        public void Delete(int id)
        {
            using (var db = new AgricultureContext())
            {
                var details = db.DetailsCommandes.Where(d => d.IdCommande == id).ToList();
                db.DetailsCommandes.RemoveRange(details);
                var cmd = db.Commandes.Find(id);
                if (cmd != null) db.Commandes.Remove(cmd);
                db.SaveChanges();
            }
        }

        /// <summary>
        /// Valide une commande et décrémente le stock — avec TRANSACTION
        /// </summary>
        public void ValiderCommande(int idCommande)
        {
            using (var db = new AgricultureContext())
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    var commande = db.Commandes
                        .Include(c => c.Details)
                        .FirstOrDefault(c => c.IdCommande == idCommande);

                    if (commande == null)
                        throw new Exception("Commande introuvable.");

                    if (commande.IsValidee)
                        throw new Exception("Cette commande est déjà validée.");

                    // Vérifier et décrémenter le stock pour chaque ligne
                    foreach (var detail in commande.Details)
                    {
                        var stock = db.Stocks
                            .Where(s => s.IdProduit == detail.IdProduit)
                            .OrderByDescending(s => s.Date)
                            .FirstOrDefault();

                        if (stock == null)
                            throw new Exception($"Aucun stock trouvé pour le produit #{detail.IdProduit}.");

                        if (stock.QuantiteStock < detail.Quantite)
                        {
                            var produit = db.Produits.Find(detail.IdProduit);
                            throw new Exception($"Stock insuffisant pour : {produit?.LibelleProduit}. " +
                                $"Disponible : {stock.QuantiteStock}, demandé : {detail.Quantite}.");
                        }

                        stock.QuantiteStock -= detail.Quantite;
                    }

                    commande.IsValidee = true;
                    commande.IsCommande = true;

                    db.SaveChanges();
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw; // Remonter l'exception au formulaire
                }
            }
        }
    }
}
