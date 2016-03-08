using Aims.Areas.ModBusinessPlan.Models;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModBusinessPlan.ViewModels.TBP
{
    public class BusinessPlanVm
    {
        public BusinessPlan businessPlan { get; set; }

        public MainBusinessAreaVm businessAreas { get; set; }

        public AimsDataContext db = new AimsDataContext();

    }
}