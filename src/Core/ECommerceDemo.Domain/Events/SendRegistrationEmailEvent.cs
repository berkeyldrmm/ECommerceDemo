namespace ECommerceDemo.Domain.Events;

public class SendRegistrationEmailEvent
{
    public string RecieverEmail { get; set; }
    public string ReceiverNameSurname { get; set; }
}
