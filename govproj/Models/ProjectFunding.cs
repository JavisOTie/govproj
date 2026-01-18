using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GovProj.Models
{
    public class ProjectFunding
    {
        [Key]
        public int ProjectFundingId { get; set; }

        [Required(ErrorMessage = "Project is required")]
        public int ProjectId { get; set; }

        [Required(ErrorMessage = "Funding source is required")]
        public int FundingSourceId { get; set; }

        [Required(ErrorMessage = "Allocated amount is required")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue, ErrorMessage = "Allocated amount must be positive")]
        public decimal AllocatedAmount { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DisbursementDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue)]
        public decimal? BalanceRemaining { get; set; }

        public bool Status { get; set; } = true;

        // Navigation properties
        public virtual Project Project { get; set; } = null!;
        public virtual FundingSource FundingSource { get; set; } = null!;
    }
}
