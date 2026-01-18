using System.ComponentModel.DataAnnotations;

namespace GovProj.Models
{
    public class ProjectSectorWardYear
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProjectId { get; set; }

        [Required]
        public int SectorId { get; set; }

        [Required]
        public int WardId { get; set; }

        [Required]
        public int Year { get; set; }

        // Navigation
        public virtual Project Project { get; set; } = null!;
        public virtual Sector Sector { get; set; } = null!;
        public virtual Ward Ward { get; set; } = null!;
    }
}
