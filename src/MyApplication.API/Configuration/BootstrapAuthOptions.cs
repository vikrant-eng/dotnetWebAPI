namespace MyApplication.API.Configuration;

public sealed class BootstrapAuthOptions
{
    public const string SectionName = "BootstrapAuth";
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}
