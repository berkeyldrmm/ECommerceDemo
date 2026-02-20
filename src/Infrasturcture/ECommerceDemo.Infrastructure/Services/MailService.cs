using Microsoft.Extensions.Options;
using MimeKit;
using MailKit.Net.Smtp;
using ECommerceDemo.Application.Services.Mails;
using ECommerceDemo.Application.Options;

namespace ECommerceDemo.Infrastructure.Services;

public class MailService : IMailService
{
    private readonly SmtpOptions _smtpOptions;
    private readonly RegisterEmailOptions _registerEmailOptions;

    public MailService(IOptions<SmtpOptions> smtpOptions, IOptions<RegisterEmailOptions> registerEmailOptions)
    {
        _smtpOptions = smtpOptions.Value;
        _registerEmailOptions = registerEmailOptions.Value;
    }

    public async Task SendEmailAsync(string recieverEmail, string receiverNameSurname, string subject, string title, string body)
    {
        using MimeMessage mimeMessage = new MimeMessage();
        MailboxAddress mailboxAddressFrom = new MailboxAddress(title, _smtpOptions.SenderEmail);
        MailboxAddress mailboxAddressTo = new MailboxAddress(receiverNameSurname, recieverEmail);
        mimeMessage.From.Add(mailboxAddressFrom);
        mimeMessage.To.Add(mailboxAddressTo);

        BodyBuilder bodyBuilder = new BodyBuilder();
        bodyBuilder.TextBody = body;
        mimeMessage.Body = bodyBuilder.ToMessageBody();
        mimeMessage.Subject = subject;

        using SmtpClient client = new SmtpClient();
        await client.ConnectAsync(_smtpOptions.Host, _smtpOptions.Port, _smtpOptions.Ssl);
        await client.AuthenticateAsync(_smtpOptions.SenderEmail, _smtpOptions.ApplicationCode);
        await client.SendAsync(mimeMessage);
        await client.DisconnectAsync(true);
    }

    public async Task SendRegistrationEmail(string recieverEmail, string receiverNameSurname)
    {
        await SendEmailAsync(recieverEmail, receiverNameSurname, _registerEmailOptions.Subject, _registerEmailOptions.Title, _registerEmailOptions.Body);
    }
}
