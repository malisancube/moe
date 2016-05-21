using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Areas.ModTraining.Models;
using Aims.Models;

namespace Aims.Areas.ModTraining.ViewModels
{
    public class SponsorDetail
    {
        AimsDataContext db=new AimsDataContext();

        public Sponsor sponsor {get;set;}
        public IEnumerable<SponsorAttribute> sponsorAttributes { get; set; }
        public IEnumerable<SponsorAddress> sponsorAddress { get; set;}
        public IEnumerable<StudentCourseSponsor> sponsoredStudents { get; set; }


        public Sponsor getSponsorById(Guid sponsorId) 
        {
            sponsor = db.Sponsors.Find(sponsorId);

            return sponsor;
        }

        public IEnumerable<SponsorAttribute> getAttributeById(Guid sponsorId)
        {
            sponsorAttributes = (from sa in db.SponsorAttributes where sa.sponsorId.Equals(sponsorId) select sa).ToList();
            return sponsorAttributes;
        }
        public IEnumerable<SponsorAddress> getAddressById(Guid sponsorId)
        {
            sponsorAddress = (from sa in db.SponsorAddresses where sa.sponsorId.Equals(sponsorId) select sa).ToList();
            return sponsorAddress;
        }
        public IEnumerable<StudentCourseSponsor> getSponsoredStudents(Guid sponsorId)
        {
            sponsoredStudents = (from ss in db.StudentCourseSponsors where ss.sponsorId.Equals(sponsorId) select ss).ToList();
            return sponsoredStudents;
        }


    }
}