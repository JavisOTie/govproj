using System.ComponentModel.DataAnnotations;

namespace GovProj.Models
{
    public class ProjectStatusHistory
    {
        [Key]
        public int StatusHistoryId { get; set; }

        [Required]
        public int ProjectId { get; set; }

        [Required]
        [StringLength(50)]
        public string OldStatus { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string NewStatus { get; set; } = string.Empty;

        [StringLength(100)]
        public string? ChangedBy { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime ChangeDate { get; set; } = DateTime.Now;

        public string? Remarks { get; set; }

        // Navigation
        public virtual Project Project { get; set; } = null!;
    }
}
