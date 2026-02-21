using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SenAgriculture.Models
{
    public class Categorie
    {
        [Key]
        public int IdCategorie { get; set; }

        [Required, MaxLength(100)]
        public string Libelle { get; set; }

        [MaxLength(2000)]
        public string DescriptionCategorie { get; set; }

        public virtual ICollection<Produit> Produits { get; set; }
    }

    public class UniteMesure
    {
        [Key]
        public int IdUnite { get; set; }

        [Required, MaxLength(10)]
        public string CodeUnite { get; set; }

        [Required, MaxLength(100)]
        public string LibelleUnite { get; set; }
    }

    public class Produit
    {
        [Key]
        public int IdProduit { get; set; }

        [Required, MaxLength(100)]
        public string LibelleProduit { get; set; }

        [Required, MaxLength(5000)]
        public string DescriptionProduit { get; set; }

        public double PrixUnitaireMin { get; set; }
        public double PrixUnitaireMax { get; set; }

        public int IdUniteMesure { get; set; }
        [ForeignKey("IdUniteMesure")]
        public virtual UniteMesure UniteMesure { get; set; }

        public int CategorieId { get; set; }
        [ForeignKey("CategorieId")]
        public virtual Categorie Categorie { get; set; }
    }
}
