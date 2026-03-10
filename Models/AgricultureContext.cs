using System.Data.Entity;

namespace SenAgriculture.Models
{
    public class AgricultureContext : DbContext
    {
        public AgricultureContext() : base("conSenAgriculture") { }

        public DbSet<Categorie> Categories { get; set; }
        public DbSet<UniteMesure> UniteMesures { get; set; }
        public DbSet<Produit> Produits { get; set; }
        public DbSet<Personne> Personnes { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Agriculteur> Agriculteurs { get; set; }
        public DbSet<Facilitateur> Facilitateurs { get; set; }
        public DbSet<Cultuvateur> Cultuvateurs { get; set; }
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<Commande> Commandes { get; set; }
        public DbSet<DetailsCommande> DetailsCommandes { get; set; }
        public DbSet<SenAgriculture.Models.Region> Regions { get; set; }
        public DbSet<Departement> Departements { get; set; }
    }
}