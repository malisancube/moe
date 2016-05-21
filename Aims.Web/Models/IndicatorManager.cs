using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Models
{
    public class IndicatorManager
    {
        [Key]
        public Guid indicatorManagerId { get; set; }

        public Guid personId { get; set; }

        public Person Persons { get; set; }
    }
}