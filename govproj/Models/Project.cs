using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace GovProj.Models
{
    public class Project
    {
        public Project()
        {
            ProjectSectorWardYears = new HashSet<ProjectSectorWardYear>();
            ProjectFundings = new HashSet<ProjectFunding>();
            ProjectFeedbacks = new HashSet<ProjectFeedback>();
            StatusHistories = new HashSet<ProjectStatusHistory>();
        }

        [Key]
        public int ProjectId { get; set; }

        [Required]
        [StringLength(150)]
        public string ProjectName { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal? ProjectCost { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? ConstructionIncurred { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime CommencementDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? CompletionDate { get; set; }

        [Required]
        [StringLength(50)]
        public string ProjectStatus { get; set; } = "Started"; // Started, InProgress, Completed

        public string? Remarks { get; set; }

        public string? SourceOfFund { get; set; }

        // Navigation
        public virtual ICollection<ProjectSectorWardYear> ProjectSectorWardYears { get; set; }
        public virtual ICollection<ProjectFunding> ProjectFundings { get; set; }
        public virtual ICollection<ProjectFeedback> ProjectFeedbacks { get; set; }
        public virtual ICollection<ProjectStatusHistory> StatusHistories { get; set; }
    }
}
