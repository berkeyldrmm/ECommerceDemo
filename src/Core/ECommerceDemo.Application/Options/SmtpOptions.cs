namespace ECommerceDemo.Application.Options;

public class SmtpOptions
{
    public string SenderEmail { get; set; }
    public string ApplicationCode { get; set; }
    public string Host { get; set; }
    public bool Ssl { get; set; }
    public int Port { get; set; }
}
