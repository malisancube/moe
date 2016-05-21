using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Models;
using Aims.Areas.ModBusinessPlan.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Web.Areas.ModAmrefOffice.Models
{
    public class ApproveDepartmentUpdate: IEntity
    {
        [Key]
        [Column("ApproveDeparmentUpdateId")]
        public Guid Id { get; set; }

        [Display(Name = "Department")]
        [Required(ErrorMessage = "Department is a mandatory field")]
        public Guid officeDepartmentId { get; set; }

        [Display(Name = "Financial Year")]
        [Required(ErrorMessage = "Financial Year is a mandatory field")]
        public Guid financialYearId { get; set; }

        [Display(Name = "Month")]
        [Required(ErrorMessage = "Month is a mandatory field")]
        public String  month { get; set; }

        [Display(Name = "Approved by")]
        [Required(ErrorMessage = "Person Approving is a mandatory field")]
        public Guid personId { get; set; }
      
        public DateTime approvalDate { get; set; }

        [Display(Name = "Approve")]
        public bool approved { get; set; }

        [Display(Name ="Reject")]
        public bool rejected { get; set; }

        [Display(Name ="Comments")]
        public String comments { get; set; }

        public virtual OfficeDepartment OfficeDepartments { get; set; }
        public virtual FinancialYear FinancialYears { get; set; }
        public virtual Person People { get; set; }
    }
}