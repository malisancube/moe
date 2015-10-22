namespace Aims.Areas.ModTraining.ViewModels
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Aims.Models;
    using Models;

    public class PartnerDetail
    {
        private readonly AimsDataContext db = new AimsDataContext();

        public Partner partner { get; set; }
        public IEnumerable<PartnerApportionment> partnerApportionments { get; set; }
        public IEnumerable<PartnerAttribute> partnerAttributes { get; set; }
        public IEnumerable<PartnerContact> partnerContacts { get; set; }
        public IEnumerable<CourseIntakePartnerApportionment> coursePartnerApportionment { get; set; }
        public IEnumerable<PartnerAttributeType> partnerAttributeType { get; set; }

        public Partner getPartnerById(Guid partnerId)
        {
            partner = db.Partners.Find(partnerId);
            return partner;
        }


        public IEnumerable<PartnerAttributeType> getPartnerAttributeType()
        {
            partnerAttributeType = (from pat in db.PartnerAttributeTypes select pat).ToList();
            return partnerAttributeType;
        }

        public IEnumerable<PartnerAttribute> getPartnerAttributeById(Guid partnerId)
        {
            partnerAttributes =
                (from pa in db.PartnerAttributes where pa.partnerId.Equals(partnerId) select pa).ToList();
            return partnerAttributes;
        }

        public IEnumerable<PartnerContact> getPartnerContactById(Guid partnerId)
        {
            partnerContacts = (from pc in db.PartnerContacts where pc.partnerId.Equals(partnerId) select pc).ToList();
            return partnerContacts;
        }

        public IEnumerable<PartnerApportionment> getPartnerApportionmentById(Guid partnerId)
        {
            partnerApportionments =
                (from pa in db.PartnerApportionments where pa.partnerId.Equals(partnerId) select pa).ToList();
            return partnerApportionments;
        }

        public IEnumerable<CourseIntakePartnerApportionment> getCourseIntakePartnerApportionmentById(Guid partnerId)
        {
            coursePartnerApportionment =
                (from cpa in db.CourseIntakePartnerApportionments where cpa.partnerId.Equals(partnerId) select cpa)
                    .ToList();
            return coursePartnerApportionment;
        }
    }
}