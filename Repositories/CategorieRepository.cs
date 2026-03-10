using SenAgriculture.Models;
using System.Collections.Generic;
using System.Linq;

namespace SenAgriculture.Repositories
{
    public class CategorieRepository : IRepository<Categorie>
    {
        public List<Categorie> GetAll()
        {
            using (var db = new AgricultureContext())
                return db.Categories.ToList();
        }

        public Categorie GetById(int id)
        {
            using (var db = new AgricultureContext())
                return db.Categories.Find(id);
        }

        public void Add(Categorie entity)
        {
            using (var db = new AgricultureContext())
            {
                db.Categories.Add(entity);
                db.SaveChanges();
            }
        }

        public void Update(Categorie entity)
        {
            using (var db = new AgricultureContext())
            {
                var existing = db.Categories.Find(entity.IdCategorie);
                if (existing != null)
                {
                    existing.Libelle = entity.Libelle;
                    existing.DescriptionCategorie = entity.DescriptionCategorie;
                    db.SaveChanges();
                }
            }
        }

        public void Delete(int id)
        {
            using (var db = new AgricultureContext())
            {
                var cat = db.Categories.Find(id);
                if (cat != null) { db.Categories.Remove(cat); db.SaveChanges(); }
            }
        }
    }
}
