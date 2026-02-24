using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
// Alias pour éviter ambiguïté avec System.Drawing.Region
using DrawingRegion = System.Drawing.Region;

namespace SenAgriculture.Models
{
    public class Region
    {
        [Key]
        public int IdRegion { get; set; }

        [Required, MaxLength(100)]
        public string NomRegion { get; set; }

        public virtual ICollection<Departement> Departements { get; set; }
    }

    public class Departement
    {
        [Key]
        public int IdDepartement { get; set; }

        [Required, MaxLength(100)]
        public string Nom { get; set; }

        public int IdRegion { get; set; }
        [ForeignKey("IdRegion")]
        public virtual Region Region { get; set; }
    }

    public class Stock
    {
        [Key]
        public int Id { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;
        public DateTime DatePaiement { get; set; }
        public DateTime DateDispo { get; set; }

        [Required]
        public int QuantiteStock { get; set; }

        [Required]
        public double Pu { get; set; }

        public int IdProduit { get; set; }
        [ForeignKey("IdProduit")]
        public virtual Produit Produit { get; set; }
    }

    public class Commande
    {
        [Key]
        public int IdCommande { get; set; }

        public DateTime DateCommande { get; set; } = DateTime.Now;

        public bool IsCommande { get; set; } = false;

        public bool IsValidee { get; set; } = false;

        public int IdClient { get; set; }
        [ForeignKey("IdClient")]
        public virtual Client Client { get; set; }

        public virtual ICollection<DetailsCommande> Details { get; set; }
    }

    public class DetailsCommande
    {
        [Key]
        public int IdDetailsCommande { get; set; }

        public int Quantite { get; set; }
        public double PrixUnitaire { get; set; }

        public int IdCommande { get; set; }
        [ForeignKey("IdCommande")]
        public virtual Commande Commande { get; set; }

        public int IdProduit { get; set; }
        [ForeignKey("IdProduit")]
        public virtual Produit Produit { get; set; }
    }
}
