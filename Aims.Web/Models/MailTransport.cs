using System;
using System.Web;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Configuration;

namespace Aims.Models
{
    public class MailTransport
    {
        public void sendMessage(string toMail, string subject, string message)
        {
            //Reading sender email credentials from web.config
            var HostAdd = ConfigurationManager.AppSettings["MailHost"].ToString();
            var FromEmailId = ConfigurationManager.AppSettings["FromMail"].ToString();
            var HostPass = ConfigurationManager.AppSettings["MailPassword"].ToString();
            var StringPort = ConfigurationManager.AppSettings["MailPort"].ToString();
            int MailPort = Convert.ToInt32(StringPort);
            
            //creating the object of MailMessage
            MailMessage msg = new MailMessage();
            msg.From = new MailAddress(FromEmailId);
            msg.Subject = subject;
            msg.Body = message;
            msg.IsBodyHtml = true;

            //adding multiple email receipients logic
            String[] multiEmail = toMail.Split(',');
            foreach(string emailaddress in multiEmail)
            {
                msg.To.Add(new MailAddress(emailaddress));
            }
            //create object of smtp client
            SmtpClient smtp = new SmtpClient();
            smtp.Host = HostAdd;  //host of sending network/email
            smtp.EnableSsl = true;//network and security credentials

            NetworkCredential networkcred = new NetworkCredential();
            networkcred.UserName = msg.From.Address;
            networkcred.Password = HostPass;
            smtp.UseDefaultCredentials = true;
            smtp.Credentials = networkcred;
            smtp.Port = MailPort;
            try
            {
                smtp.Send(msg);
            }
            catch (SmtpFailedRecipientException ex)
            {
                throw ex;
            }
        }
    }
}
