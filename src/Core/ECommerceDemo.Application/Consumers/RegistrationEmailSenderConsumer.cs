using ECommerceDemo.Application.Services.Mails;
using ECommerceDemo.Domain.Events;
using MassTransit;

namespace ECommerceDemo.Application.Consumers;

public class RegistrationEmailSenderConsumer : IConsumer<SendRegistrationEmailEvent>
{
    private readonly IMailService _mailService;

    public RegistrationEmailSenderConsumer(IMailService mailService)
    {
        _mailService = mailService;
    }

    public async Task Consume(ConsumeContext<SendRegistrationEmailEvent> context)
    {
        var message = context.Message;

        await _mailService.SendRegistrationEmail(message.RecieverEmail, message.ReceiverNameSurname);
    }
}
