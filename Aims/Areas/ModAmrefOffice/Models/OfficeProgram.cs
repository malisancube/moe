using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;


namespace Aims.Areas.ModAmrefOffice.Models
{
    public class OfficeProgram
    {
        public Guid officeProgramId { get; set; }
        
        [Display(Name="Amref Office")]
        [Required(ErrorMessage="Amref Office is a mandatory Field")]
        public Guid amrefOfficeId { get; set; }


        [Display(Name = "Programme Name")]
        [Required(ErrorMessage = "Programe name is a mandatory field")]
        public String officeProgramName { get; set; }

        [Display(Name = "Is the program Active?")]
        public bool status { get; set; }
       
        public virtual AmrefOffice AmrefOffices { get; set; }
    }
}