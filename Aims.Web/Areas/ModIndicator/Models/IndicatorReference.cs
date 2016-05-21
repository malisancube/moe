using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
//using Aims.Areas.DocumentStorage.Models;

namespace Aims.Areas.ModIndicator.Models
{
    public class IndicatorReference
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid indicatorReferenceId { get; set; }

        [Display(Name = "Indicator")]
        [Required(ErrorMessage = "Indicator is a mandatory field")]
        public Guid indicatorId { get; set; }

        [Display(Name = "Agency")]
        [Required(ErrorMessage = "Agency is a mandatory field")]
        public Guid agencyId { get; set; }

        [Display(Name = "Agency Document")]
        [Required(ErrorMessage = "Agency Document is a mandatory Document")]
        public String AgencyDocument { get; set; }

        [Display(Name = "Agency Document's URL")]
        public String agencyDocumentUrl { get; set; }
        
        [Display(Name = "Document Page number")]
        [Required(ErrorMessage = "Document Page number is a mandatory field")]
        public String pageNumber { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Display(Name = "Date URL was last accessed")]
        public DateTime DateLastAccessed { get; set; }

        [Display(Name = "Reference Status(check if active)")]
        public bool documentStatus { get; set; }


        public virtual Indicator Indicators { get; set; }
        //public virtual Document Documents { get; set; }
        public virtual Agency Agencies { get; set; }

    }
}