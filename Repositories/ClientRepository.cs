using SenAgriculture.Models;
using System.Collections.Generic;
using System.Linq;

namespace SenAgriculture.Repositories
{
    public class ClientRepository : IRepository<Client>
    {
        public List<Client> GetAll()
        {
            using (var db = new AgricultureContext())
                return db.Clients.ToList();
        }

        public Client GetById(int id)
        {
            using (var db = new AgricultureContext())
                return db.Clients.Find(id);
        }

        public Client GetByIdentifiant(string identifiant)
        {
            using (var db = new AgricultureContext())
                return db.Clients.FirstOrDefault(c => c.IdentifiantPersonne == identifiant);
        }

        public Client GetByEmail(string email)
        {
            using (var db = new AgricultureContext())
                return db.Clients.FirstOrDefault(c => c.EmailPersonne == email);
        }

        public bool IdentifiantExiste(string identifiant, int? excludeId = null)
        {
            using (var db = new AgricultureContext())
                return db.Personnes.Any(p =>
                    p.IdentifiantPersonne == identifiant &&
                    (excludeId == null || p.IdPersonne != excludeId));
        }

        public void Add(Client entity)
        {
            using (var db = new AgricultureContext())
            { db.Clients.Add(entity); db.SaveChanges(); }
        }

        public void Update(Client entity)
        {
            using (var db = new AgricultureContext())
            {
                var existing = db.Clients.Find(entity.IdPersonne);
                if (existing != null)
                {
                    existing.NomCompletPersonne = entity.NomCompletPersonne;
                    existing.EmailPersonne = entity.EmailPersonne;
                    existing.TelPersonne = entity.TelPersonne;
                    existing.AddressePersonne = entity.AddressePersonne;
                    existing.ProfessionClient = entity.ProfessionClient;
                    existing.MotDePassePersonne = entity.MotDePassePersonne;
                    existing.DoitChangerMotDePasse = entity.DoitChangerMotDePasse;
                    db.SaveChanges();
                }
            }
        }

        public void Delete(int id)
        {
            using (var db = new AgricultureContext())
            {
                var client = db.Clients.Find(id);
                if (client != null) { db.Clients.Remove(client); db.SaveChanges(); }
            }
        }
    }
}
