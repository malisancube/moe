using System;
using System.Collections.Generic;
using System.Linq;
usingusing System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;pace Aims.Areas.ModIndicator.Models
{
    public class Agency
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid agencyId { get; set; }

        [Display(Name = "Agency Name")]
        [Required(ErrorMessage = "Agency name is a mandatory field")]
        public String agencyName { get; set; }

        [Display(Name = "Status of the agency")]
        [Required(ErrorMessage = "The status of the agency is a mandatory field")]
        public Guid agencyStatusId { get; set; }

        public virtual AgencyStatus AgencyStatuses { get; set; }
        
    }
}