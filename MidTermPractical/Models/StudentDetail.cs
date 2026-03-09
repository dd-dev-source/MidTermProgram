using System.ComponentModel.DataAnnotations;

namespace MidTermPractical.Models
{
    public class StudentDetail
    {
        [Key]
        public int Id { get; set; } 

        [Required]
        [StringLength(50, MinimumLength = 5)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [Range(18,65)]
        public string Age { get; set; }

        [Required]
        public string Gender { get; set; }

        public string? City { get; set; }

        [Required]
        public string Course { get; set; }

        [Required]
        [StringLength(15, MinimumLength = 10)]
        public string Phone { get; set; }
    }
}
