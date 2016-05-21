using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Areas.ModFundraise.Models;
using Aims.Models;
using Aims.Areas.ModFundraising.Models;

namespace Aims.Areas.ModFundraise.ViewModels
{
    public class OrganisationDetail
    {
        
        public AimsDataContext db=new AimsDataContext();
        public Organisation Organisations;
        public List<OrganisationContact> OrganisationContacts;
        public List<OrganisationActivity> OrganisationActivities;
        public List<FriendOfAmrefOrganisationContactPerson> ContactPerson;


        public List<OrganisationContact> getAllOrganisationContactsbyOrgId(Guid OrganisationId)
        {
            OrganisationContacts = (from oc in db.OrganisationContacts where oc.organisationId.Equals(OrganisationId) select oc).ToList();

            return OrganisationContacts;
        }

        public List<OrganisationActivity> getAllOrganisationActivityByOrgId(Guid organisationId) 
        {
            OrganisationActivities = (from oa in db.OrganisationActivities where oa.organisationId.Equals(organisationId) select oa).ToList();

            return OrganisationActivities;
        }

        public List<FriendOfAmrefOrganisationContactPerson> getFoaContactPersonByOrgId(Guid organisationId) 
        {
            ContactPerson = (from cp in db.FriendOfAmrefOrganisationContactPersons where cp.organisationId.Equals(organisationId) select cp).ToList();

            return ContactPerson;
        
        }

        public OrganisationDetail getAllOrganisationDetailByOrgId(Guid organisationId) 
        {
            OrganisationDetail od = new OrganisationDetail();
            od.Organisations = db.Organisations.Find(organisationId);
            od.OrganisationContacts = od.getAllOrganisationContactsbyOrgId(organisationId);
            od.ContactPerson = od.getFoaContactPersonByOrgId(organisationId);
            od.OrganisationActivities = od.getAllOrganisationActivityByOrgId(organisationId);

            return od;
        }
    }
}