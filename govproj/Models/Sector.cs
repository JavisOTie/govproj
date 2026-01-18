using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GovProj.Models
{
    public class Sector
    {
        public Sector()
        {
            ProjectSectorWardYears = new HashSet<ProjectSectorWardYear>();
        }

        [Key]
        public int SectorId { get; set; }

        [Required]
        [StringLength(100)]
        public string SectorName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool Status { get; set; } = true;

        // Navigation
        public virtual ICollection<ProjectSectorWardYear> ProjectSectorWardYears { get; set; }
    }
}
