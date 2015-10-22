using Aims.Models;
using System;
using System.Collections.Generic;
using Sysusing System.Linq;
    using System.Web.Mvc;
    using Aims.Models;.ModProposal.Models;


namespace Aims.Areas.ModProposal.Controllers
{
    public class HomeController : Controller
    {
        //
        // GET: /Project/Home/
        private AimsDataContext db = new AimsDataContext();
 
        public ActionResult Index()
        {
            
           
            var proposals = db.Proposals.ToList();
            return View(proposals);
        }

      
     

       

    }
}
