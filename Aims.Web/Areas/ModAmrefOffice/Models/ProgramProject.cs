using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModProject.Models;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModAmrefOffice.Models
{
    public class ProgramProject:IEntity
    {
        [Key]
        [Column("programProjectId")]
        public Guid Id { get; set; }

        [Display(Name ="Project Title")]
        [Required(ErrorMessage ="Project Title is a mandatory field")]
        public Guid projectId { get; set; }

        [Display(Name ="Program")]
        [Required(ErrorMessage ="Program is a mandatory field")]
        public Guid officeProgramId { get; set; }

        [ForeignKey("officeProgramId")]
        public virtual OfficeProgram OfficePrograms { get; set; }

        [ForeignKey("projectId")]
        public virtual Project Projects { get; set; }
    }
}