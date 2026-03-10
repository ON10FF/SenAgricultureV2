namespace SenAgriculture.Migrations
{
    using SenAgriculture.Models;
    using System.Data.Entity.Migrations;

    internal sealed class Configuration : DbMigrationsConfiguration<AgricultureContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
            AutomaticMigrationDataLossAllowed = false;
        }

        protected override void Seed(AgricultureContext context)
        {
            // Seed Unités de mesure
            context.UniteMesures.AddOrUpdate(u => u.CodeUnite,
                new UniteMesure { CodeUnite = "KG", LibelleUnite = "Kilogramme" },
                new UniteMesure { CodeUnite = "T", LibelleUnite = "Tonne" },
                new UniteMesure { CodeUnite = "L", LibelleUnite = "Litre" },
                new UniteMesure { CodeUnite = "SAC", LibelleUnite = "Sac" },
                new UniteMesure { CodeUnite = "U", LibelleUnite = "Unité" }
            );

            // Seed Catégories
            context.Categories.AddOrUpdate(c => c.Libelle,
                new Categorie { Libelle = "Céréales", DescriptionCategorie = "Riz, Mil, Maïs, Sorgho..." },
                new Categorie { Libelle = "Légumes", DescriptionCategorie = "Tomates, Oignons, Poivrons..." },
                new Categorie { Libelle = "Fruits", DescriptionCategorie = "Mangues, Oranges, Pastèques..." },
                new Categorie { Libelle = "Tubercules", DescriptionCategorie = "Manioc, Patate douce..." },
                new Categorie { Libelle = "Légumineuses", DescriptionCategorie = "Arachides, Niébé..." }
            );

            // Seed Régions
            context.Regions.AddOrUpdate(r => r.NomRegion,
                new Region { NomRegion = "Dakar" },
                new Region { NomRegion = "Thiès" },
                new Region { NomRegion = "Saint-Louis" },
                new Region { NomRegion = "Ziguinchor" },
                new Region { NomRegion = "Kaolack" }
            );

            context.SaveChanges();
        }
    }
}
