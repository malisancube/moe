using System;
using System.Collections.Generic;
using System.ComponentMusing System;
    using System.ComponentModel.DataAnnotations;
namespace Aims.Areas.ModProject.Models
{
    public class Category
    {
        [Key]
        public Guid categoryId { get; set; }

        public String categoryName { get; set; }
    }
}