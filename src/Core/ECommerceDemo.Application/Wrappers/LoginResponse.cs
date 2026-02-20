namespace ECommerceDemo.Application.Wrappers;

public record LoginResponse(
    string Token,
    DateTime Expiration
);
