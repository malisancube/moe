using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModProject.Models
{
    public class Category
    {
        [Key]
        public Guid categoryId { get; set; }

        public String categoryName { get; set; }
    }
}