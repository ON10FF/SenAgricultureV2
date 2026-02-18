using System.ComponentModel.DataAnnotations;

namespace SenAgriculture.Models
{
    public class Personne
    {
        [Key]
        public int IdPersonne { get; set; }

        [Required, MaxLength(100)]
        public string NomCompletPersonne { get; set; }

        [Required, MaxLength(300)]
        public string AddressePersonne { get; set; }

        [Required, MaxLength(80)]
        public string EmailPersonne { get; set; }

        [Required, MaxLength(20)]
        public string TelPersonne { get; set; }

        [Required, MaxLength(50)]
        public string IdentifiantPersonne { get; set; }

        [Required, MaxLength(300)]
        public string MotDePassePersonne { get; set; }

        public bool DoitChangerMotDePasse { get; set; } = false;
    }
}
