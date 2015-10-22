namespace Aims.Areas.ModFundraising.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using Aims.Models;
    using ModLocation.Models;

    public class FriendOfAmref
    {
        private readonly AimsDataContext db = new AimsDataContext();

        [Key]
        public Guid friendOfAmrefId { get; set; }

        [Display(Name = "Friend of Amref Name")]
        [Required(ErrorMessage = "This field is a mandatory field")]
        public String friendOfAmrefName { get; set; }

        [Display(Name = "Friend of Amref Type")]
        [Required(ErrorMessage = "This field is a mandatory field")]
        public Guid friendOfAmrefTypeId { get; set; }


        [Display(Name = "Country")]
        [Required(ErrorMessage = "Country is a mandatory field")]
        public String CountryName { get; set; }

        public Guid countryId { get; set; }

        public Guid setCountryId()
        {
            countryId = db.Countries.Where(c => c.countryName == CountryName).First().countryId;
            return countryId;
        }

        [Display(Name = "Amref Focal Person")]
        [Required(ErrorMessage = "Amref Focal Person is a mandatory field")]
        public String PersonName { get; set; }

        public Guid personId { get; set; }

        public Guid setPersonId()
        {
            personId = db.People.Where(p => p.FullName == PersonName).First().personId;
            return personId;
        }

        public virtual Person Persons { get; set; }
        public virtual Country Countries { get; set; }
        public virtual FriendOfAmrefType FriendOfAmrefTypes { get; set; }
    }
}