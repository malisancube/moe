namespace Aims.Areas.ModReport.ViewModels
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Aims.Models;
    using ModAmrefOffice.Models;
    using ModBusinessPlan.Models;

    public class ReportUtils
    {
        private readonly AimsDataContext db = new AimsDataContext();
        public List<StrategicDirection> sd { get; set; }
        public List<HealthSystemBlock> hsb { get; set; }
        public FinancialYear financialYear { get; set; }
        public List<StrategicDirection> strategicDirections { get; set; }
        public List<HealthSystemBlock> healthSystemBlocks { get; set; }
        public StrategicDirection strategicDirection { get; set; }
        public HealthSystemBlock healthSystemBlock { get; set; }
        public int percentage;
        public AmrefOffice amrefOffice { get; set; }

        public List<StrategicDirection> allStrategicDirections()
        {
            strategicDirections = new List<StrategicDirection>();
            strategicDirections = db.StrategicDirections.ToList();
            return strategicDirections;
        }

        public List<FinancialYear> allFinancialYears()
        {
            var financialYears = new List<FinancialYear>();
            financialYears = db.FinancialYears.ToList();

            return financialYears;
        }

        public List<AmrefOffice> getAllAmrefOffices()
        {
            var ao = new List<AmrefOffice>();
            ao = (from a in db.ProjectImplementingOffices select a.AmrefOffices).Distinct().ToList();
            return ao;
        }

        public List<HealthSystemBlock> allHealthSystemBlocks()
        {
            healthSystemBlocks = new List<HealthSystemBlock>();
            healthSystemBlocks = db.HealthSystemBlocks.ToList();

            return healthSystemBlocks;
        }

        public FinancialYear getCurrentFinancialYear()
        {
            var financialYear = new FinancialYear();
            var today = DateTime.Today;
            var month = today.Month;
            if (month >= 10 && month <= 12)
            {
                financialYear =
                    (from f in db.FinancialYears where (f.startDate.Year - today.Year) == 0 select f).FirstOrDefault();
            }
            else if (month >= 1 && month <= 9)
            {
                financialYear =
                    (from f in db.FinancialYears where (f.endDate.Year - today.Year) == 0 select f).FirstOrDefault();
            }

            return financialYear;
        }

        public FinancialYear getPreviousFinancialYear()
        {
            var currentYear = new FinancialYear();
            var fy = new FinancialYear();
            currentYear = getCurrentFinancialYear();
            fy =
                (from f in db.FinancialYears where (currentYear.endDate.Year - f.endDate.Year) == 1 select f)
                    .FirstOrDefault();
            if (fy == null)
            {
                fy = currentYear;
            }
            return fy;
        }

        public FinancialYear getPreviousFinancialYear(Guid financialYearId)
        {
            var currentYear = new FinancialYear();
            var fy = new FinancialYear();
            currentYear = db.FinancialYears.Find(financialYearId);
            fy =
                (from f in db.FinancialYears where (currentYear.endDate.Year - f.endDate.Year) == 1 select f)
                    .FirstOrDefault();
            if (fy == null)
            {
                fy = currentYear;
            }
            return fy;
        }

        public float getPercentage(float numerator, float denominator)
        {
            float percent;
            if (denominator == 0.0)
            {
                percent = 0;
            }
            else
            {
                var ratio = numerator/denominator;
                percent = (float) (ratio*100.0);
            }
            percent = (int) Math.Round(percent, 0);

            return percent;
        }
    }
}