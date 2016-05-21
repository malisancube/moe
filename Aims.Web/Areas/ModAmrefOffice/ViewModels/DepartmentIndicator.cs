using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModIndicator.Models;
using Aims.Models;
using Aims.Web.Areas.ModAmrefOffice.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModAmrefOffice.ViewModels
{
    public class DepartmentIndicator : IEntity
    {
        [Key]
        public Guid Id { get; set; }

        private AimsDataContext db = new AimsDataContext();

        public Indicator indicator { get; set; }

        public  Theme theme { get; set; }

        public List<Disaggregator> disaggregators { get; set; }

        public Guid departmentThemeIndicatorId { get; set; }

        public OfficeDepartment officeDepartment { get; set; }

        public String month { get; set; }

        public FinancialYear financialYear { get; set; }

        public string ActualValue { get; set; }

        public List<Disaggregator> getDisaggregatorByIndicatorId(Guid indicatorId)
        {
            disaggregators = new List<Disaggregator>();
            disaggregators = db.IndicatorDisaggregators.Where(i => i.indicatorId == indicatorId).Select(i => i.Disaggregators).ToList();
            
            return disaggregators;
        }

        public List<Indicator> getIndicatorsByTheme(Guid themeId)
        {
            List<Indicator> indicators = new List<Indicator>();

            indicators = db.DepartmentThemeIndicators.Where(t => t.themeId == themeId).Select(t => t.Indicators).ToList();

            return indicators;

        }

        public Disaggregator disaggregatorFromPosition(Guid indicatorId, int position)
        {
            Disaggregator d = new Disaggregator();
            d=db.IndicatorDisaggregators.Where(i => i.indicatorId == indicatorId && i.order == position).FirstOrDefault().Disaggregators;

            return d;
        }
    }
}