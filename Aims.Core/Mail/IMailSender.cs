namespace Aims.Core.Mail
{
    #region References

    using System.Threading.Tasks;
    using Queues.Models;

    #endregion

    public interface IMailSender
    {
        Task SendAsync(MailMessage model);
    }
}