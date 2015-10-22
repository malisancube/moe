namespace Aims.Areas.ModTraining.Controllers
{
    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Web.Mvc;
    using Aims.Models;
    using Models;

    public class UnitController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();
        //
        // GET: /ModTraining/Unit/

        public ActionResult Index()
        {
            var units = db.Units.ToList();
            return View(units);
        }

        //
        // GET: /ModTraining/Unit/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /ModTraining/Unit/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /ModTraining/Unit/Create

        [HttpPost]
        public ActionResult Create(Unit unit)
        {
            if (ModelState.IsValid)
            {
                var name = db.Units.Where(u => u.unitName == unit.unitName).Select(u => u.unitName).FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Unit with name[" + name + "] Exists";
                    return View("Create");
                }
                unit.unitId = Guid.NewGuid();
                db.Units.Add(unit);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Success!! Unit Added Successfully";
                return RedirectToAction("Index");
            }

            return View(unit);
        }

        //
        // GET: /ModTraining/Unit/Edit/5

        public ActionResult Edit(Guid id)
        {
            var unit = db.Units.Find(id);
            return View(unit);
        }

        //
        // POST: /ModTraining/Unit/Edit/5

        [HttpPost]
        public ActionResult Edit(Unit unit)
        {
            if (ModelState.IsValid)
            {
                var name =
                    db.Units.Where(u => u.unitName == unit.unitName && u.unitId != unit.unitId)
                        .Select(u => u.unitName)
                        .FirstOrDefault();
                if (!String.IsNullOrEmpty(name))
                {
                    TempData["FailMessage"] = "Failed!! Unit with name[" + name + "] Exists";
                    return View("Edit");
                }
                db.Entry(unit).State = EntityState.Modified;
                db.SaveChanges();
                TempData["SuccessMessage"] = "Success!! Unit Added Successfully";
                return RedirectToAction("Index");
            }
            return View(unit);
        }

        //
        // GET: /ModTraining/Unit/Delete/5

        public ActionResult Delete(Guid id)
        {
            var unit = db.Units.Find(id);
            return View(unit);
        }

        //
        // POST: /ModTraining/Unit/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            var unit = db.Units.Find(id);
            db.Units.Remove(unit);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Success!! Unit Deleted Successfully";
            return RedirectToAction("Index");
        }
    }
}