using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModBusinessPlan.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Web.Areas.ModProject.Models
{
    public class ApproveProjectMonthlyActual:IEntity
    {
        [Key]
        [Column("approveProjectMonthlyActualid")]
        public Guid Id { get; set; }

        [Display(Name ="Project Title")]
        [Required(ErrorMessage ="Project Title is a mandatory field")]
        public Guid projectId { get; set; }

        [Display(Name = "Financial Year")]
        [Required(ErrorMessage = "Financial Year is a mandatory field")]
        public Guid financialYearId { get; set; }

        [Display(Name = "Month")]
        [Required(ErrorMessage = "Month is a mandatory field")]
        public String month { get; set; }

        [Display(Name = "Comments")]
         public String comments { get; set; }

        [Display(Name = "Approved By")]
        [Required(ErrorMessage = "Person Approving is a mandatory field")]
        public Guid personId { get; set; }

        [Display(Name ="Approve")]
        public bool approved { get; set; }

        public bool confirm { get; set; }

        public DateTime approvalDate { get; set; }

        public virtual Project Projects { get; set; }
        public virtual Person People { get; set; }

        public virtual FinancialYear FinancialYears { get; set; }
    }
}