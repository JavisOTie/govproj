using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GovProj.Models
{
    public class County
    {
        public County()
        {
            SubCounties = new HashSet<SubCounty>();
        }

        [Key]
        public int CountyId { get; set; }

        [Required(ErrorMessage = "County name is required")]
        [StringLength(100)]
        public string CountyName { get; set; } = string.Empty;

        [StringLength(10)]
        public string? CountyCode { get; set; }

        [StringLength(50)]
        public string? Region { get; set; }

        public int? Population { get; set; }

        [StringLength(100)]
        public string? GovernorName { get; set; }

        public bool Status { get; set; } = true;

        // Navigation property
        public virtual ICollection<SubCounty> SubCounties { get; set; }
    }
}
