
namespace RazorSharpEmail
{
    using System.Net.Mail;

    public interface IEmailGenerator
    {
        MailMessage GenerateMessage<TModel>(TModel model, string templateName = null);

        TemplatedEmail Generate<TModel>(TModel model, string templateName = null);

        MailMessage GenerateMessage(TemplatedEmail templatedEmail);
    }
}