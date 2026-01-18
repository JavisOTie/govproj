using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GovProj.Models
{
    public class SubCounty
    {
        public SubCounty()
        {
            Wards = new HashSet<Ward>();
        }

        [Key]
        public int SubCountyId { get; set; }

        [Required]
        [StringLength(100)]
        public string SubCountyName { get; set; } = string.Empty;

        [Required]
        public int CountyId { get; set; }

        public int? AreaSize { get; set; }
        public int? Population { get; set; }

        [StringLength(100)]
        public string? AdministratorName { get; set; }

        public bool Status { get; set; } = true;

        // Navigation
        public virtual County County { get; set; } = null!;
        public virtual ICollection<Ward> Wards { get; set; }
    }
}
