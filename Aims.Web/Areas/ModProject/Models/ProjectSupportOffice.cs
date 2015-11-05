using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModAmrefOffice.Models;
using Aims.Models;
using System.ComponentModel.DataAnnotations.Schema;
namespace Aims.Areas.ModProject.Models
{
    public class ProjectSupportOffice
    {
        private AimsDataContext db = new AimsDataContext();
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid projectSupportOfficeId { get; set; }

        public Guid projectId { get; set; }

        public Guid amrefOfficeId { get; set; }
       
        public virtual AmrefOffice AmrefOffices { get; set; }

        public virtual Project Projects { get; set; }
    }
}