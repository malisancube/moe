using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModIndicator.Models;
using Aims.Models;
using Aims.Utility;
using Aims.Web.Areas.ModAmrefOffice.Models;
using Aims.Web.Areas.ModIndicator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using System.Data.Entity;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;
using System.Reflection;
using Aims.ViewModel;
using Aims.Areas.ModProject.ViewModels;
using Aims.Areas.ModProject.Models;
using Aims.Web.Areas.ModAmrefOffice.ViewModels;
using Aims.Core;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModReport.ViewModels;
using Aims.Areas.ModProposal.Models;
using Newtonsoft.Json;
using Aims.Web.Areas.ModMonitoring.Models;
using Aims.Areas.ModMonitoring.ViewModel;



namespace Aims.Web.Areas.ModAmrefOffice.ViewModels
{
    public class CSAReport
    {
        private AimsDataContext db = new AimsDataContext();
       
        public AmrefOffice amrefOffice { get; set; }

        public List<OfficeDepartment> departments { get; set; }

        public List<Disaggregator> disaggregatorTitles { get; set; }

        public List<Indicator> departmentIndicators { get; set; }
        public List<Theme> themes { get; set; }

        public List<DepartmentIndicatorValue> departmentIndicatorValues { get; set; }

        public List<IndicatorDisaggregator> indicatorDisaggregators { get; set; }

        public List<Disaggregator> getDisaggregatorTitles(Guid indicatorId)
        {

            disaggregatorTitles = new List<Disaggregator>();

            disaggregatorTitles = db.IndicatorDisaggregators.Where(d => d.indicatorId == indicatorId).OrderBy(d=>d.order).Select(d => d.Disaggregators).ToList();

            return disaggregatorTitles;
        }

        public List<IndicatorDisaggregator> getDepartmentIndicatorValues(Guid indicatorId)
        {

            indicatorDisaggregators = new List<IndicatorDisaggregator>();
            indicatorDisaggregators = db.IndicatorDisaggregators.Where(i => i.indicatorId == indicatorId).ToList();

            return indicatorDisaggregators;
        }

        public List<Theme> getThemesFromDepartmentId(Guid officeDepartmentId)
        {
            themes = new List<Theme>();
            List<Guid> themeIds = new List<Guid>();
            themeIds = db.DepartmentThemeIndicators.Where(i => i.OfficeDepartments.departmentId== officeDepartmentId).Select(t => t.themeId).ToList();
            foreach (var item in themeIds)
            {
                Theme t=new Theme();
                t = db.Themes.Where(tt => tt.Id == item).FirstOrDefault();
                if (t != null)
                {
                    if(!(themes.Contains(t)))
                    { 
                    themes.Add(t);
                    }
                }
            }
            themes.DistinctBy(i => i.themeName);
            return themes;
        }

        public List<OfficeDepartment> getOfficeDepartments(Guid officeId)
        {
            departments = new List<OfficeDepartment>();
            departments = db.OfficeDepartments.Where(o => o.amrefOfficeId == officeId).ToList();
            return departments;
        }


        public List<Indicator> getOfficeDepartmentIndicator(Guid officeDepartmentId, Guid themeId)
        {
            departmentIndicators = new List<Indicator>();
            List<Indicator> allIndicators = new List<Indicator>();
            allIndicators = db.DepartmentThemeIndicators.Where(t => t.officeDepartmentId == officeDepartmentId && t.themeId == themeId).Select(t => t.Indicators).ToList();
            foreach (var item in allIndicators)
            {
                if (departmentIndicators.Contains(item))
                {
                    continue;
                }
                else
                {
                    departmentIndicators.Add(item);
                }
            }
            departmentIndicators.OrderBy(d => d.indicatorName);
            return departmentIndicators;
                        
        }


        public List<Disaggregator> getIndicatorDisaggregators(Guid indicatorId, Guid themeId, Guid officeDepartmentId, String month, Guid financialYearId)
        {
            List<DepartmentIndicatorValue> indicators = new List<DepartmentIndicatorValue>();
            indicators = db.DepartmentIndicatorValues.Where(d => d.financialYearId == financialYearId && d.indicatorId == indicatorId && d.month.Trim() == month.Trim() && d.OfficeDepartmentId == officeDepartmentId).ToList();
            disaggregatorTitles = new List<Disaggregator>();

            foreach (var item in indicators.SelectMany(i => JsonConvert.DeserializeObject<List<Disaggregator>>(i.DisaggregatorValue)).ToList())
            {
                Disaggregator d = new Disaggregator();
                d.Id = item.Id;
                d.disaggregatorDescription = item.disaggregatorDescription;
                
                disaggregatorTitles.Add(d);
                
            }
            
            return disaggregatorTitles;
        }

        public List<DisaggregatorValue> getValues(Guid indicatorId, Guid themeId, Guid officeDepartmentId, String month, Guid financialYearId)
        {
            List<DepartmentIndicatorValue> indicators = new List<DepartmentIndicatorValue>();
            List<DisaggregatorValue> dvs = new List<DisaggregatorValue>();
            indicators = db.DepartmentIndicatorValues.Where(d => d.financialYearId == financialYearId && d.indicatorId == indicatorId && d.month.Trim() == month.Trim() && d.OfficeDepartmentId == officeDepartmentId).ToList();

            foreach (var item in indicators.SelectMany(i => JsonConvert.DeserializeObject<List<Disaggregator>>(i.DisaggregatorValue)).ToList())
            {
                if(item!=null)
                { 
                DisaggregatorValue dv= new DisaggregatorValue();

                dv.disaggregatorId = item.Id;
                dv.disaggregator = item.disaggregatorDescription;
                dv.value = item.ActualValue;
                    dvs.Add(dv);
                }
            }

            return dvs;

        }

        public OfficeDepartment getOfficeDepartment(Guid officeId, Guid departmentId)
        {
            OfficeDepartment od = new OfficeDepartment();
            od = db.OfficeDepartments.Where(o => o.amrefOfficeId == officeId && o.departmentId == departmentId).FirstOrDefault();

            return od;
        }


    }
}
