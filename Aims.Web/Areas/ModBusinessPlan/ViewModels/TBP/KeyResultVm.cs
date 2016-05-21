using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using Aims.Areas.ModBusinessPlan.Models;
using Aims.Models;

namespace Aims.Web.Areas.ModBusinessPlan.ViewModels.TBP
{
    public class KeyResultVm
    {
        public FocusArea keyresultArea =new  FocusArea();
        public List<KeyInterventionArea> keyInterventionAreas = new List<KeyInterventionArea>();
        private AimsDataContext db = new AimsDataContext();
                  
    }
}