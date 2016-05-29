using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Web.Areas.ModAmrefOffice.ViewModels
{
  public  class DisaggregatorValue
    {
       public Guid disaggregatorId = Guid.NewGuid();

        public String disaggregator { get; set; }

        public string value { get; set; }

    }
}
