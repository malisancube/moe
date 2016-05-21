using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModProposal.Models;
using Aims.Core;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text.RegularExpressions;
using System.Web.Mvc;

namespace Aims.Web.Controllers
{

    public enum ResourceItem
    {
        HQ = 0,
        CEO = 1,
        CPO = 2,
        Country = 3,
        Program = 4,
        Proposal = 5,
        Project = 6,
        BusinessPlan = 7,
        Indicator = 8,
        Donor = 9
    }

}