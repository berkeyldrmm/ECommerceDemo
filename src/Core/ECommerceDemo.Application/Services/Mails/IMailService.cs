using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceDemo.Application.Services.Mails
{
    public interface IMailService
    {
        Task SendEmailAsync(string recieverEmail, string receiverNameSurname, string subject, string title, string body);
        Task SendRegistrationEmail(string recieverEmail, string receiverNameSurname);
    }
}
