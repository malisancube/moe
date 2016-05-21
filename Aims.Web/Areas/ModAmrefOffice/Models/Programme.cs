using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Web.Areas.ModAmrefOffice.Models
{
    public class Programme : IEntity
    {
        [Key]
        [Column("programmeId")]
        public Guid Id { get; set; }

        [Display(Name ="Programme Name")]
        [Required(ErrorMessage ="Programme Name is a mandatory field")]
        public String programme { get; set; }

        [Display(Name ="Is the programme Active?")]
        public bool active { get; set; }

        
    }
}