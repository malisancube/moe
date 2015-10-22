namespace Aims.Areas.ModReport.Models
{
    using System;
    using System.Collections.Generic;
    using ModBusinessPlan.Models;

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