using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModProposal.Models;
using Aims.Core;
using Aims.Models;

namespace Aims.Web.Controllers
{
    public class UsersController : Controller
    {
        private readonly IEntityRepository<Person> _personRepository;
        private readonly IEntityRepository<Proposal> _proposalRepository;
        private readonly IEntityRepository<OfficeProgram> _officeProgramRepository;

        public UsersController(IEntityRepository<Person> personRepository,
            IEntityRepository<Proposal> proposalRepository,
            IEntityRepository<OfficeProgram> officeProgramRepository )
        {
            _personRepository = personRepository;
            _proposalRepository = proposalRepository;
            _officeProgramRepository = officeProgramRepository;
        }

        // GET: Users
        public async Task<ActionResult> Index(int pageIndex = 1, int pagesize = 10)
        {
            var list = await _personRepository.Paginate(pageIndex, pagesize, p => p.FirstMidName);
            return View(list);
        }

        public ActionResult Edit(Guid id)
        {
            var person = _personRepository
                .AllIncluding(u => u.Roles)
                .First(u => u.Id == id);
            return View(person);
        }


        [HttpPost]
        public ActionResult Edit(Person person)
        {
            _personRepository.Edit(person, p => p.Id == person.Id);
            ViewBag.ResourceItems = Enum.GetNames(typeof (ResourceItem));
            ViewBag.Proposals = _proposalRepository.GetAll();
            ViewBag.Programs = _officeProgramRepository.GetAll();

            return RedirectToAction("Index");
        }
    }
}