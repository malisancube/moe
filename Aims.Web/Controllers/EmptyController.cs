using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Aims.Web.Controllers
{
    using Areas.ModProject.Models;
    using Core;
    using Core.Queues.Models;
    using Queues;
    using Storage;

    public class EmptyController : Controller
    {
        private readonly IEntityRepository<Project> _projectRepository;
        private readonly IFileStorage _storage;
        private readonly IQueue<MailMessage> _mailQueue;

        // GET: Empty
        public ActionResult Index(Project project)
        {
            _projectRepository.Add(project, true);
            _projectRepository.Save();
            return View();
        }

        public EmptyController(IEntityRepository<Project> projectRepository, 
            IFileStorage storage,
            IQueue<MailMessage> mailQueue)
        {
            _projectRepository = projectRepository;
            _storage = storage;
            _mailQueue = mailQueue;
        }
    }
}