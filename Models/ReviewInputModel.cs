using System.ComponentModel.DataAnnotations;

namespace AspCoreFirstApp2526.Models
{
    public class ReviewInputModel
    {
        [Required(ErrorMessage = "L'auteur est obligatoire.")]
        [StringLength(60, ErrorMessage = "L'auteur ne doit pas dépasser 60 caractères.")]
        [Display(Name = "Auteur")]
        public string Author { get; set; } = string.Empty;

        [Range(1, 5, ErrorMessage = "La note doit être comprise entre 1 et 5.")]
        [Display(Name = "Note")]
        public int Rating { get; set; } = 5;

        [StringLength(1000, ErrorMessage = "Le commentaire ne doit pas dépasser 1000 caractères.")]
        [Display(Name = "Commentaire")]
        public string? Comment { get; set; }

        [Display(Name = "Étiquettes (séparées par des virgules)")]
        public string? Tags { get; set; }

        [Display(Name = "Contient des spoilers")]
        public bool Spoiler { get; set; }

        [StringLength(10)]
        [Display(Name = "Langue")]
        public string? Language { get; set; }
    }
}
