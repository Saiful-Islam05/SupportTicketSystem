using Microsoft.Extensions.Configuration;

namespace SupportTicketSystem.Infrastructure.Security;

public class JwtSettings
{
    public string Key { get; init; } = string.Empty;
    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
    public int ExpiryMinutes { get; init; } = 60;

    public static JwtSettings FromConfiguration(IConfiguration configuration)
    {
        var key = configuration["Jwt:Key"];

        if (string.IsNullOrWhiteSpace(key) || key.Length < 32)
            throw new InvalidOperationException("Jwt:Key must be at least 32 characters long.");

        return new JwtSettings
        {
            Key = key,
            Issuer = configuration["Jwt:Issuer"] ?? "SupportTicketSystem",
            Audience = configuration["Jwt:Audience"] ?? "SupportTicketSystemUsers",
            ExpiryMinutes = int.TryParse(configuration["Jwt:ExpiryMinutes"], out var minutes) ? minutes : 60
        };
    }
}