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


        public virtual Department Departments { get; set; }
        public virtual AmrefOffice AmrefOffices { get; set; }
    }
}