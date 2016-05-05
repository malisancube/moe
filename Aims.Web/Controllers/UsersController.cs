using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Core;
using Aims.Models;

namespace Aims.Web.Controllers
{
    public class UsersController : Controller
    {
        private readonly IEntityRepository<Person> _personRepository;

        public UsersController(IEntityRepository<Person> personRepository)
        {
            _personRepository = personRepository;
        }

        // GET: Users
        public ActionResult Index()
        {
            return View(_personRepository.GetAll().ToList());
        }

        public ActionResult Edit(Guid id)
        {
            var person = _personRepository.GetById(id);
            return View(person);
        }


        [HttpPost]
        public ActionResult Edit(Person person)
        {
            _personRepository.Edit(person, p => p.Id == person.Id);
            return RedirectToAction("Index");
        }
    }
}