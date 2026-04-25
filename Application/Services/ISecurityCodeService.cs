using Domain.Entities;
using Domain.ValueObjects;

namespace Application.Services
{
    public interface ISecurityCodeService
    {
        Task GenerateAndSendEmailVerificationOtpAsync(User user);
        Task GenerateAndSendEmailVerificationUrlAsync(User user);

        Task<bool> VerifyOtpAsync(string email, string otp);
        Task<(bool IsValid, ID? UserId)> VerifyTokenAsync(string token);
    }
}