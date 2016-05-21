using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Web;
using System.Web.Http;

namespace Aims.Models
{
    public class ActivityLog
    {
        public Guid activityLogId { get; set; }
        public String ObjectName { get; set; }
        public String userIdentity { get; set; }
        public DateTime activityTime { get; set; }
        public String activity { get; set; }
        public Guid recordId { get; set; }
        public void saveActivityLog(String className, String user, String activity, Guid recordId)
        {
            AimsDataContext db = new AimsDataContext();
            ActivityLog al = new ActivityLog();
            al.activityLogId = Guid.NewGuid();
            al.ObjectName = className;
            al.userIdentity = user;
            al.activityTime = DateTime.Now;
            al.activity = activity;
            al.recordId = recordId;

            db.ActivityLogs.Add(al);
            db.SaveChanges();

        }
    }
}