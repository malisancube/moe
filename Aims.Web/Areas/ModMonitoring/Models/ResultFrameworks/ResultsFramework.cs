using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModProject.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Areas.ModMonitoring.Models
{
    public class ResultsFramework
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid resultsFrameworkId { get; set; }
        
        [Display(Name="Title of Result framework")]
        [Required(ErrorMessage="Title of the result framework is a mandatory field")]
        public String resultsFrameworkName { get; set; }
        
        [Display(Name="Project")]
        [Required(ErrorMessage="The project name is a mandatory field")]
        public Guid projectId { get; set; }

        [Display(Name="Purpose Statement")]
        [Required(ErrorMessage="Purpose statement is a mandatory field")]
        public String purposeStatement { get; set; }

        public virtual Project Projects { get; set; }
   
    }
}