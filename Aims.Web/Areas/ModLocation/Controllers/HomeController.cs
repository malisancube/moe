using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;

namespace Aims.Areas.ModLocation.Controllers
{
    public class HomeController : AimsController
    {
        //
        // GET: /LocationHierarchy/Home/

        public ActionResult Index()
        {
            return View();
        }

    }
}
