using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModBusinessPlan.Models.CountryBusinessPlan;
using System.ComponentModel.DataAnnotations.Schema;
using Aims.Areas.ModAmrefOffice.Models;

namespace Aims.Areas.ModBusinessPlan.Models.OfficeBusinessPlan.ProgrammeBusinessPlan
{
    public class OfficeInterventionArea
    {
        [Key]
        [Column("officeInterventionAreaId")]
        public Guid officeInterventionAreaId { get; set; }

        [Display(Name ="Amref Office")]
        [Required(ErrorMessage ="Ämref Office is a mandatory field")]
        public Guid amrefOfficeId { get; set; }

        [Display(Name ="Key Intervention Area")]
        [Required(ErrorMessage ="Key Intervention Area is a mandatory field")]
        public Guid keyInterventionAreaId { get; set; }

        public virtual AmrefOffice AmrefOffices { get; set; }
        public virtual KeyInterventionArea  KeyInterventionAreas { get; set; }
    }
}