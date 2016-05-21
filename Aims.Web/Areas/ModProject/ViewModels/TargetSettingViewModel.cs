using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Web.Areas.ModProject.ViewModels
{
    public class TargetSettingViewModel
    {
        public TargetSettingViewModel()
        {
            this.Indicators = new List<TargetIndicatorViewModel>();
        }

        public IList<TargetIndicatorViewModel> Indicators { get; set; }
        public string TargetDescription { get; set; }
    }

    public class TargetIndicatorViewModel
    {
        public string IndicatorName { get; set; }

        public int? Oct { get; set; }

        public int? Nov { get; set; }

        public int? Dec { get; set; }

        public int? Jan { get; set; }

        public int? Feb { get; set; }

        public int? Mar { get; set; }

        public int? Apr { get; set; }

        public int? May { get; set; }

        public int? Jun { get; set; }

        public int? Jul { get; set; }

        public int? Aug { get; set; }

        public int? Sep { get; set; }

    }
}
