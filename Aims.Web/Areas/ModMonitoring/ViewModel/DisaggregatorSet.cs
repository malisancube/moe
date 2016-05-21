using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Aims.Areas.ModIndicator.Models;
using Aims.Models;

namespace Aims.Areas.ModMonitoring.ViewModel
{
    public class DisaggregatorSet : IEntity
    {
        [Key]
        public Guid Id { get; set; }
        public  Disaggregator disaggregator1 { get; set; }
      public  Disaggregator disaggregator2 { get; set; }
      public string ActualValue { get; set; }
    }
}