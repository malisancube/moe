using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Models
{
    public class HQAdmin
    {
        [Key]
        public Guid hQAdminId { get; set; }

        [Display(Name="Person Name")]
        public Guid personId { get; set; }

        public virtual Person Persons { get; set; }
    }
}