namespace HolidayTravels.Api.Services;

public interface IEmailService
{
    Task SendPasswordResetEmailAsync(string email, string resetToken, string callbackUrl);
}
