namespace Aims.Web.Areas.ModAmrefOffice.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Areas.ModAmrefOffice.Models;
    using Aims.Models;

    public class OfficeDepartment : IEntity
    {
        [Key]
        [Column("officeDepartmentId")]
        public Guid Id { get; set; }

        [Display(Name = "Department")]
        [Required(ErrorMessage = "Name of the department is a mandatory field")]
        public Guid departmentId { get; set; }


        [Display(Name = "Amref Office")]
        [Required(ErrorMessage = "Amref Office is a mandatory field")]
        public Guid amrefOfficeId { get; set; }

        [Display(Name ="Head of Department")]
        [Required(ErrorMessage ="Head of department is a mandatory field")]
        public Guid personId { get; set; }

        [ForeignKey("departmentId")]
        public virtual Department Departments { get; set; }
        [ForeignKey("amrefOfficeId")]
        public virtual AmrefOffice AmrefOffices { get; set; }
        [ForeignKey("personId")]
        public virtual Person People { get; set; }
    }
}