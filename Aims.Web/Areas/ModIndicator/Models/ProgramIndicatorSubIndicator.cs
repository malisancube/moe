using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModAmrefOffice.Models;

namespace Aims.Web.Areas.ModIndicator.Models
{
    public class ProgramIndicatorSubIndicator
    {
        [Key]
        [Column("programIndicatorSubIndicatorId")]
        public Guid Id { get; set; }

        [Display(Name ="Office Program")]
        [Required(ErrorMessage ="Office Program is a mandatory field")]
        public Guid officeProgramId { get; set; }

        [Display(Name ="Key Indicator")]
        [Required(ErrorMessage ="key indicator is a mandatory field")]
        public Guid indicatorSubIndicatorId { get; set; }


        public virtual OfficeProgram OfficePrograms { get; set; }

        public virtual IndicatorSubIndicator IndicatorSubIndicators { get; set; }
    }
}
