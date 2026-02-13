namespace HolidayTravels.Api.Services;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;

    public EmailService(ILogger<EmailService> logger)
    {
        _logger = logger;
    }

    public async Task SendPasswordResetEmailAsync(string email, string resetToken, string callbackUrl)
    {
        // TODO: Implement actual email sending using your preferred email service
        // (e.g., SendGrid, MailKit, AWS SES, etc.)
        
        _logger.LogInformation(
            "Password reset email would be sent to {Email}. Reset URL: {CallbackUrl}", 
            email, 
            callbackUrl);

        // For development: Log the token
        _logger.LogWarning("Password Reset Token: {Token}", resetToken);
        
        await Task.CompletedTask;
    }
}
