using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModAmrefOffice.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Areas.ModBusinessPlan.Models
{
    public class ProgramInterventionArea
    {
        [Column("programInterventionAreaId")]
        [Key]
        public Guid  Id{ get; set; }

        [Display(Name="Program")]
        [Required(ErrorMessage="Program is a mandatory field")]
        public Guid officeProgramId { get; set; }

        [Display(Name="Key Intervention Area")]
        public Guid keyInterventionAreaId { get; set; }

       
        public virtual KeyInterventionArea keyInterventionAreas { get; set; }

      
        public virtual OfficeProgram OfficePrograms { get; set; }

    }
}