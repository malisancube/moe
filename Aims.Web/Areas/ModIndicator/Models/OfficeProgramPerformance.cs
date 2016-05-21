using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModIndicator.Models;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Web.Areas.ModIndicator.Models
{
    public class OfficeProgramPerformance
    {
        [Key]
        [Column("officeProgramPerformanceId")]
        public Guid Id { get; set; }

        public Guid officeProgramId { get; set; }

        public Guid indicatorId { get; set; }

        public Guid disaggregator1 { get; set; }

        public Guid disaggregator2 { get; set; }

        public int indicatorValue { get; set; }

        public String month { get; set; }

        public Guid financialYearId { get; set; }

        public Guid personId { get; set; }

        public DateTime  dateEntered { get; set; }


        public virtual OfficeProgram OfficePrograms { get; set; }

        public virtual Indicator Indicators { get; set; }

        public virtual Disaggregator Disaggregators { get; set; }

        public virtual FinancialYear FinancialYears { get; set; }

        public virtual Person  People { get; set; }
    }
}