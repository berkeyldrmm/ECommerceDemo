namespace ECommerceDemo.Application.Wrappers;

public record MessageResponse(int Status, string Message, string? Error);