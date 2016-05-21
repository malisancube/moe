using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Aims.Areas.ModTraining.Models;

namespace Aims.Models
{
    public class ManagementUnitAdmin
    {
        [Key]
        public Guid managementUnitAdminId { get; set; }

        [Display(Name = "Person Name")]
        public Guid personId { get; set; }

        public Guid managingUnitId { get; set; }

        public virtual Person Persons { get; set; }
        public virtual ManagingUnit ManagingUnits { get; set; }
    }
}