using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModProposal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModReport.Models
{
    public class ItemCount
    {
        public String itemName;

        public List<String> currency = new List<string>();

        public List<FinancialYear> financialYears { get; set; }

        public int itemNumber = new int();

        public int statusNumber { get; set; }

        public List<CurrencyAmount> budget = new List<CurrencyAmount>();
        
         }
}