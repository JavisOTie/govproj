using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GovProj.Models
{
    public class Ward
    {
        public Ward()
        {
            ProjectSectorWardYears = new HashSet<ProjectSectorWardYear>();
        }

        [Key]
        public int WardId { get; set; }

        [Required]
        [StringLength(100)]
        public string WardName { get; set; } = string.Empty;

        [Required]
        public int SubCountyId { get; set; }

        public int? CountyId { get; set; }
        public int? Population { get; set; }

        [StringLength(100)]
        public string? WardRepresentative { get; set; }

        public bool Status { get; set; } = true;

        // Navigation
        public virtual SubCounty SubCounty { get; set; } = null!;
        public virtual ICollection<ProjectSectorWardYear> ProjectSectorWardYears { get; set; }
    }
}
