namespace Bajaj.corporate.Events.Domain.VM;

public class AuthenticationResponse
{
    public bool IsAuthenticated { get; set; }
    public string UserName { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public string AuthToken { get; set; } =string.Empty;

    public string message { get; set; } = string.Empty;
    
}

