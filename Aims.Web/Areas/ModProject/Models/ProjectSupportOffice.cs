namespace Aims.Areas.ModProject.Models
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;
    using ModAmrefOffice.Models;

    public class ProjectSupportOffice : IEntity
    {
        private AimsDataContext db = new AimsDataContext();

        [Column("projectSupportOfficeId")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid Id { get; set; }

        public Guid projectId { get; set; }

        public Guid amrefOfficeId { get; set; }

        public virtual AmrefOffice AmrefOffices { get; set; }

        public virtual Project Projects { get; set; }
    }
}