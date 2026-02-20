namespace ECommerceDemo.Application.Dtos.User;

public class GetAllUsersDto
{
    public Guid Id { get; set; }
    public string NameSurname { get; set; }
    public string Username { get; set; }
    public string? PhoneNumber { get; set; }
    public string Email { get; set; }
}
