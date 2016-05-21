using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net.Mail;

namespace Aims.Models
{
    public class MailManager
    {
        public void sendMessage(string to, string from, string message)
        {
        MailMessage msg = new MailMessage();
      //  msg.From = "aims@amref.org";
       // msg.To=
        }
    }
}