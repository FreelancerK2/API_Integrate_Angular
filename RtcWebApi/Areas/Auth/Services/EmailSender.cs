using Microsoft.AspNetCore.Identity;
using RtcWebApi.Areas.Auth.Models;

namespace RtcWebApi.Areas.Auth.Services
{
    public class EmailSender : IEmailSender<User>
    {
        public Task SendConfirmationLinkAsync(User user, string email, string confirmationLink)
        {
            // For now, just log the confirmation link
            Console.WriteLine($"Confirmation link for {email}: {confirmationLink}");
            return Task.CompletedTask;
        }

        public Task SendPasswordResetCodeAsync(User user, string email, string resetCode)
        {
            // For now, just log the reset code
            Console.WriteLine($"Password reset code for {email}: {resetCode}");
            return Task.CompletedTask;
        }

        public Task SendPasswordResetLinkAsync(User user, string email, string resetLink)
        {
            // For now, just log the reset link
            Console.WriteLine($"Password reset link for {email}: {resetLink}");
            return Task.CompletedTask;
        }
    }
}
