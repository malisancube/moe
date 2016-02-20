using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Principal;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using Aims.Models;
using Aims.Utility;

namespace Aims.Web.Controllers
{
    using System.Threading.Tasks;
    using Aims.Areas.ModProject.Models;
    using Core;
    using Core.Mail;
    using Core.Mail.Models;
    using Core.Queues.Models;
    using Messaging;
    using Queues;
    using Storage;

    public class TestServicesController : AimsController
    {
        private readonly IEntityRepository<Project> _projectRepository;
        private readonly IFileStorage _storage;
        private readonly IMessagePublisher _messagePublisher;
        private readonly ICacheClient _cacheClient;
        private readonly IQueue<ProjectCommand> _projectCommandQueue;
        private readonly IQueue<MailMessage> _mailQueue;
        private readonly IMailer _mailer;
        private readonly ILogger _logger;

        public ILogger Logger
        {
            get
            {
                return _logger;
            }
        }

        // GET: Empty

        public TestServicesController(
            IEntityRepository<Project> projectRepository, 
            IFileStorage storage,
            IMailer mailer,
            IMessagePublisher messagePublisher,
            ICacheClient cacheClient,
            IQueue<ProjectCommand> projectCommandQueue,
            IQueue<MailMessage> mailQueue,
            ILogger logger)
        {
            _projectRepository = projectRepository;
            _storage = storage;
            _messagePublisher = messagePublisher;
            _cacheClient = cacheClient;
            _projectCommandQueue = projectCommandQueue;
            _mailQueue = mailQueue;
            _mailer = mailer;
            _logger = logger;
        }

        public ActionResult Index()
        {
            return View();
        }


        //public ActionResult Index(Project project)
        //{
        //    // this adds new project to database and caches it
        //    _projectRepository.Add(project, true);
        //    _projectRepository.Save();
        //    Logger.Info("Saving Project");
        //    return View();
        //}

        public ActionResult SendApprovalRequestMail()
        {
            Guid projectId = Guid.NewGuid();
            var approvalRequest = new ProjectEmailModel
            {
                User = "Oliver Mwalo",
                FinancialYear = "2015/2016",
                Month = "February",
                ProjectName = "Polio Vaccination (Machakos)",
                ProjectUrl = $"/projectActuals/approval?projectId={projectId}",
                EmailAddress = "oliver.mwalo@amref.org",
                BaseUrl = "http://aims:89/"
            };
            _mailer.SendProjectApprovalRequest(approvalRequest);
            return RedirectToAction("Index");
        }

        public ActionResult SendApprovalResponseMail()
        {
            Guid projectId = Guid.NewGuid();
            var approvalResponse = new ProjectEmailModel
            {
                User = "Oliver Mwalo",
                FinancialYear = "2015/2016",
                Month = "February",
                ProjectName = "Polio Vaccination (Machakos)",
                ProjectUrl = $"/projectActuals/approval?projectId={projectId}",
                EmailAddress = "oliver.mwalo@amref.org"
            };
            _mailer.SendProjectApprovalResponse(approvalResponse);
            return RedirectToAction("Index");
        }

        public ActionResult SecurityContextProbe()
        {
            if (GetSecurityContext().IsAuthorisedFor(u => true))
            {
                
            }

            var context = GetSecurityContext();
            var test = Resolver;
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult NotifyAndSendMail()
        {
            var notification = new TaskNotification { Critical = true, Date = DateTimeOffset.UtcNow, Message = "Do your work!" };

            // This publishes the notification to any subscriber listening. This will work nicely with SignalR for users that would be logged in
            _messagePublisher.Publish(notification);

            // This sends an email which is designated as notification, applying the model using the razor engine
            _mailer.SendNotificationEmail(new UserModel());

            // You can read from the queue. It has an api to inspect the internals
            var numbeOfEmailnQueue = _mailQueue.GetQueueCount();
           
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult PlayWithCache()
        {
            // this demostrates how to use the cache manually Set and Get
            var notification = _cacheClient.Get<TaskNotification>("system-notification");
            _cacheClient.Set("system-notification", notification);

            // Store object to file. Can be used for files, images and objects
            _storage.SaveObject("notifications", notification);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult SaveToQueue()
        {
            // This enqueues the command with object to be worked on by background jobs. Because its a queue we can determine more queue related things 
            // Check the bootstraper for this registration
            _projectCommandQueue.Enqueue(new ProjectCommand(new Project()));

            return RedirectToAction("Index");
        }

    }

    public class AimsController : Controller
    {
        private const string userPattern = @"(?<domain>[a-zA-Z0-9]*)[/\\/](?<firstname>[a-zA-Z0-9]*).(?<lastname>[a-zA-Z0-9]*)";

        [Inject]
        public IDependencyResolver Resolver { get; set; }

        [Inject]
        public IEntityRepository<UserRole> UserRoleRepository { get; set; }

        public SecurityContext GetSecurityContext()
        {
            var context = new SecurityContext();
            var user = User.Identity.Name;
            if (string.IsNullOrEmpty(user))
            {
                context.UserName = "anonymous";
                context.LoggedIn = false;
                return context;
            }

            Debugger.Break();

            var regex = new Regex(userPattern);
            var match = regex.Match(user);
            context.Domain = match.Groups["domain"].Value;
            context.FirstName = match.Groups["firstname"].Value;
            context.LastName = match.Groups["lastname"].Value;

            //var roles = UserRoleRepository
            //    .AllIncluding(p => p.Role)
            //    .Where(p => p.Person.emailAddress == user)
            //    .Select(p => new
            //    {
            //        RoleName = p.Role.roleName,
            //        ObjectId = p.TargetObjectId
            //    })
            //    .ToList();

            //context.Roles = roles
            //    .Select(p => p.RoleName)
            //    .Distinct().ToList();



            return context;
        }

        protected bool TryCreatePrincipal(string emailAddress, string password, out IPrincipal principal)
        {
            principal = null;

            var userRepository = Resolver.GetService<IEntityRepository<Person>>();
            if (userRepository == null)
            {
                return false;
            }

            return true;
        }
    }


    public class SecurityContext
    {
        public bool IsAuthorisedFor(Func<object, bool> func)
        {
            return true;
        }

        public string UserName { get; set; }
        public bool LoggedIn { get; set; }
        public List<string> Roles { get; set; }
        public string Domain { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }

    public class ProjectCommand
    {
        private readonly Project _project;

        public ProjectCommand(Project project)
        {
            _project = project;
        }
    }

    public class TaskNotification
    {
        public bool Critical { get; set; }
        public DateTimeOffset Date { get; set; }
        public object Message { get; set; }
    }
}