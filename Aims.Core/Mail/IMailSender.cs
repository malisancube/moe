
namespace Aims.Core.Mail
{
    using System.Threading.Tasks;

    using Aims.Core.Queues.Models;

    public interface IMailSender
    {
        Task SendAsync(MailMessage model);
    }
}