namespace Application.Services;

public class AdminConfig
{
    public AdminConfig(long password)
    {
        AdminPassword = password;
    }
    
    public long AdminPassword { get; init; }
}