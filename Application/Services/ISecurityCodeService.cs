using Domain.Entities;
using Domain.ValueObjects;

namespace Application.Services
{
    public interface ISecurityCodeService
    {
        Task GenerateAndSendDeleteAccountOtpAsync(User user);
        Task GenerateAndSendEmailVerificationOtpAsync(User user);
        Task GenerateAndSendEmailVerificationUrlAsync(User user);
        Task GenerateAndSendEmailChangeVerificationOtpAsync(User user, Email newEmail);
        Task GenerateAndSendEmailChangeVerificationUrlAsync(User user, Email newEmail);


        Task<bool> VerifyOtpAsync(string email, string otp);
        Task<(bool IsValid, ID? UserId)> VerifyTokenAsync(string token);
        Task<bool> VerifyDeleteAccountOtpAsync(string email, string otp);
        Task<(bool IsValid, Email? NewEmail)> VerifyEmailChangeOtpAsync(User user, string otp);
        Task<(bool IsValid, Email? NewEmail)> VerifyEmailChangeTokenAsync(string token);
    }
}