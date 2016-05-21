using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModProposal.Models;


namespace Aims.Areas.ModProposal.Controllers
{
    public class HomeController : AimsController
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
