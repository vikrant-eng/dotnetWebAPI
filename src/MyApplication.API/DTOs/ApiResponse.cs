namespace MyApplication.API.DTOs;

public sealed record ApiResponse<T>(bool Success, string Message, T? Data = default, object? Errors = null)
{
    public static ApiResponse<T> Ok(T? data, string message = "Success") => new(true, message, data);
    public static ApiResponse<T> Fail(string message, object? errors = null) => new(false, message, default, errors);
}
