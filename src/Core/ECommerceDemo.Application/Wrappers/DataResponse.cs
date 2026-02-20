namespace ECommerceDemo.Application.Wrappers;

public record DataResponse<T>(int status, string message, string? error, T data);