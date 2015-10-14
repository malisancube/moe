
namespace RazorSharpEmail
{
    using System.Collections.Generic;
    using System.Net.Mail;

    using RazorEngine.Templating;

    public class EmailTemplate<T> : TemplateBase<T>
    {
        public EmailTemplate()
        {
            this.Attachments = new List<Attachment>();
        }

        public List<Attachment> Attachments { get; private set; }
    }
}