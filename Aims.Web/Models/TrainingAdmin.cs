using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Models
{
    public class TrainingAdmin
    {
        [Key]
        public Guid trainingAdminId { get; set; }

        [Display(Name = "Person Name")]
        public Guid personId { get; set; }

        public virtual Person Persons { get; set; }
    }
}