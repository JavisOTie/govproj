using System.ComponentModel.DataAnnotations;

namespace GovProj.Models
{
    public class ProjectFeedback
    {
        [Key]
        public int FeedbackId { get; set; }

        [Required]
        public int ProjectId { get; set; }

        [StringLength(500)]
        public string? Comment { get; set; }

        public bool? IsCompleted { get; set; }

        [Required]
        [StringLength(100)]
        public string SubmittedBy { get; set; } = string.Empty;

        [DataType(DataType.DateTime)]
        public DateTime SubmittedOn { get; set; } = DateTime.Now;

        // Navigation
        public virtual Project Project { get; set; } = null!;
    }
}
