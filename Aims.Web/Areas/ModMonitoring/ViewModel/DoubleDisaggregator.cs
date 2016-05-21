using Aims.Areas.ModIndicator.Models;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModMonitoring.ViewModel
{
    public class DoubleDisaggregator
    {
        private AimsDataContext db = new AimsDataContext();
        public Disaggregator disaggregator1 { get; set; }
        public Disaggregator disaggregator2 { get; set; }

        public List<DoubleDisaggregator> combineDisaggregators(List<Disaggregator> d1, List<Disaggregator> d2)
        {
            List<DoubleDisaggregator> dd = new List<DoubleDisaggregator>();

            dd = (from d in d1
                      from de in d2
                      select new DoubleDisaggregator
                      { disaggregator1 = d, disaggregator2 = de }).ToList();
            
            return dd;

        }

       

    }
}