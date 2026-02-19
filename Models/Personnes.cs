using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SenAgriculture.Models
{
    public class Client : Personne
    {
        [Required, MaxLength(100)]
        public string ProfessionClient { get; set; }
    }

    public class Facilitateur : Personne
    {
        [Required, MaxLength(150)]
        public string OrganisationFacilitateur { get; set; }
    }

    public class Cultuvateur : Facilitateur
    {
        [Required, MaxLength(100)]
        public string NineaCultuvateur { get; set; }

        [Required, MaxLength(100)]
        public string RccmCultuvateur { get; set; }
    }

    public class Agriculteur : Personne
    {
        [Required, MaxLength(200)]
        public string ExploitationAgriculteur { get; set; }

        [Required, MaxLength(200)]
        public string LocalisationAgriculteur { get; set; }

        public double SuperficieAgriculteur { get; set; }

        [Required, MaxLength(80)]
        public string TypeAgriculteur { get; set; }

        [Required, MaxLength(80)]
        public string RegionAgriculteur { get; set; }

        [Required, MaxLength(80)]
        public string DepartementAgriculteur { get; set; }

        [Required, MaxLength(80)]
        public string CommuneAgriculteur { get; set; }

        [Required, MaxLength(80)]
        public string VilleVillageAgriculteur { get; set; }

        public virtual ICollection<Produit> Produits { get; set; }
    }
}
