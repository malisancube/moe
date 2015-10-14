
namespace RazorSharpEmail
{
    using System.Collections.Generic;
    using System.Net.Mail;

    public class TemplatedEmail
    {
        public TemplatedEmail()
        {
            this.Attachments = new List<Attachment>();
        }

        public string Subject { get; set; }

        public string PlainTextBody { get; set; }

        public string HtmlBody { get; set; }

        public List<Attachment> Attachments { get; private set; }
    }
}