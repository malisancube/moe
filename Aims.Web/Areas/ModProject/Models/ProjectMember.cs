namespace Aims.Areas.ModProject.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;
    using Web.Areas.ModProject.Models;

    public class ProjectMember : IEntity
    {
        [Column("projectMemberId")]
        public Guid Id { get; set; }

        [Display(Name = "Project Name")]
        [Required(ErrorMessage = "The Project Name is a mandatory field")]
        public Guid projectId { get; set; }

        [Display(Name = "Project Staff Name")]
        [Required(ErrorMessage = "The Project Staff Name is a mandatory field")]
        public Guid personId { get; set; }

        [Display(Name = "Role of Staff Member")]
        [Required(ErrorMessage = "Role of Staff Member is a mandatory field")]
        public Guid projectRoleId { get; set; }

        [Display(Name = "Photo")]
        public String photo { get; set; }

        [Display(Name = "Is this role Active?")]
        public bool active { get; set; }

        public virtual Project Projects { get; set; }

        public virtual Person People { get; set; }

        public virtual ProjectRole ProjectRoles { get; set; }
    }
}