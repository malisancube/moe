using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Models
{
    public class Simulator
    {
        [Key]
        public Guid simulatorId { get; set; }

        public Guid adminId { get; set; }

        public Guid personId { get; set; }

        public bool status { get; set; }

        public virtual Person Persons { get; set; }
    }
}