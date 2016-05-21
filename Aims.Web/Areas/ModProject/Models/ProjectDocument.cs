 //using Aims.Areas.DocumentStorage.Models;

namespace Aims.Areas.ModProject.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;

    public class ProjectDocument : IEntity
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Key]
        [Column("projectDocumentId")]
        public Guid Id { get; set; }

        [Display(Name = "Project Document Name")]
        [Required(ErrorMessage = "Project Document Name is a mandatory field")]
        public String projectDocumentName { get; set; }

        [Display(Name = "Project Name")]
        [Required(ErrorMessage = "Project Name is a mandatory field")]
        public Guid projectId { get; set; }

        [Display(Name = "Author")]
        [Required(ErrorMessage = "Author is a mandatory field")]
        public String author { get; set; }

        [Display(Name = "FileName")]
        public String fileName { get; set; }

        [Display(Name = "Year")]
        [Required(ErrorMessage = "Year is a mandatory field")]
        public int year { get; set; }

        [Display(Name = "Document Category")]
        [Required(ErrorMessage = "Document Category is a mandatory field")]
        public Guid categoryId { get; set; }

        public bool requireAuthorisation { get; set; }

        public virtual Category Categories { get; set; }
        public virtual Project Projects { get; set; }
    }
}