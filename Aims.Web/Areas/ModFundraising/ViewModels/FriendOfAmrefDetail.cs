namespace Aims.Areas.ModFundraise.ViewModels
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Aims.Models;
    using Models;
    using ModFundraising.Models;

    public class FriendOfAmrefDetail
    {
        private readonly AimsDataContext db = new AimsDataContext();
        public FriendOfAmref friendOfAmref { get; set; }
        public IEnumerable<FriendOfAmrefContact> friendOfAmrefContacts { get; set; }
        public IEnumerable<FrAction> fundRaisingActions { get; set; }
        public IEnumerable<FriendOfAmrefExternalContact> friendExternalContacts { get; set; }
        public IEnumerable<FriendOfAmrefOrganisationContactPerson> friendOrganisationContact { get; set; }

        public FriendOfAmref getFriendById(Guid friendOfAmrefId)
        {
            friendOfAmref = db.FriendOfAmrefs.Find(friendOfAmrefId);
            return friendOfAmref;
        }

        public IEnumerable<FriendOfAmrefContact> getFriendContactById(Guid friendOfAmrefId)
        {
            friendOfAmrefContacts =
                (from fac in db.FriendOfAmrefContacts where fac.friendOfAmrefId.Equals(friendOfAmrefId) select fac)
                    .ToList();
            return friendOfAmrefContacts;
        }

        public IEnumerable<FrAction> getFundraisingActionById(Guid friendOfAmrefId)
        {
            fundRaisingActions =
                (from fra in db.FrActions where fra.friendOfAmrefId.Equals(friendOfAmrefId) select fra).ToList();
            return fundRaisingActions;
        }

        public IEnumerable<FriendOfAmrefExternalContact> getExternalContactById(Guid friendOfAmrefId)
        {
            friendExternalContacts =
                db.FriendOfAmrefExternalContacts.Where(f => f.friendOfAmrefId == friendOfAmrefId).ToList();
            return friendExternalContacts;
        }

        public IEnumerable<FriendOfAmrefOrganisationContactPerson> getOrganisationContactPersonById(Guid friendOfAmrefId)
        {
            friendOrganisationContact =
                db.FriendOfAmrefOrganisationContactPersons.Where(f => f.friendOfAmrefId.Equals(friendOfAmrefId))
                    .ToList();
            return friendOrganisationContact;
        }
    }
}