using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GovProj.Models
{
    public class FundingSource
    {
        public FundingSource()
        {
            ProjectFundings = new HashSet<ProjectFunding>();
        }

        [Key]
        public int FundingSourceId { get; set; }

        [Required]
        [StringLength(100)]
        public string FundingName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? FundingType { get; set; }

        [StringLength(100)]
        public string? ContactPerson { get; set; }

        [StringLength(100)]
        public string? ContactEmail { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? TotalBudget { get; set; }

        public bool Status { get; set; } = true;

        // Navigation
        public virtual ICollection<ProjectFunding> ProjectFundings { get; set; }
    }
}
