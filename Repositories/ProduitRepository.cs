using SenAgriculture.Models;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace SenAgriculture.Repositories
{
    public class ProduitRepository : IRepository<Produit>
    {
        public List<Produit> GetAll()
        {
            using (var db = new AgricultureContext())
                return db.Produits
                    .Include(p => p.Categorie)
                    .Include(p => p.UniteMesure)
                    .ToList();
        }

        public Produit GetById(int id)
        {
            using (var db = new AgricultureContext())
                return db.Produits
                    .Include(p => p.Categorie)
                    .Include(p => p.UniteMesure)
                    .FirstOrDefault(p => p.IdProduit == id);
        }

        public void Add(Produit entity)
        {
            using (var db = new AgricultureContext())
            { db.Produits.Add(entity); db.SaveChanges(); }
        }

        public void Update(Produit entity)
        {
            using (var db = new AgricultureContext())
            {
                var existing = db.Produits.Find(entity.IdProduit);
                if (existing != null)
                {
                    existing.LibelleProduit = entity.LibelleProduit;
                    existing.DescriptionProduit = entity.DescriptionProduit;
                    existing.PrixUnitaireMin = entity.PrixUnitaireMin;
                    existing.PrixUnitaireMax = entity.PrixUnitaireMax;
                    existing.CategorieId = entity.CategorieId;
                    existing.IdUniteMesure = entity.IdUniteMesure;
                    db.SaveChanges();
                }
            }
        }

        public void Delete(int id)
        {
            using (var db = new AgricultureContext())
            {
                var prod = db.Produits.Find(id);
                if (prod != null) { db.Produits.Remove(prod); db.SaveChanges(); }
            }
        }

        public List<Produit> GetByCategorie(int idCategorie)
        {
            using (var db = new AgricultureContext())
                return db.Produits
                    .Include(p => p.Categorie)
                    .Include(p => p.UniteMesure)
                    .Where(p => p.CategorieId == idCategorie)
                    .ToList();
        }
    }
}
