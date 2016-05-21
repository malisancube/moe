namespace Aims.Web.Areas.ModAmrefOffice.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;

    public class Department : IEntity
    {
        [Key]
        [Column("departmentId")]
        public Guid Id { get; set; }

        [Display(Name = "Name of department")]
        [Required(ErrorMessage = "Name of the department is a mandatory field")]
        public String DepartmentName { get; set; }

        [Display(Name = "Global Head")]
        public Guid? personId { get; set; }

        public virtual Person People { get; set; }
    }
}