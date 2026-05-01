using BuildingBlocks.Shared.Core;
using System.Text;
using Infrastructure;
using Domain.Entities;
using Domain.ValueObjects;
using Infrastructure.Email;
using Application.Services;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using Application.Common.Interfaces;

public class SecurityCodeService : ISecurityCodeService
{
    private readonly ICacheService _cache;
    private readonly ResendOptions _options;
    private readonly IEmailService _emailService;
    public SecurityCodeService(
        ICacheService cache,
        IEmailService emailService,
        IOptions<ResendOptions> options)
    {
        _cache = cache;
        _options = options.Value;
        _emailService = emailService;
    }


    // ================= Records =================

    private record OtpData(string Code);
    private record EmailChangeOtpData(string NewEmail, string Code);
    private record TokenData(string UserId);
    private record EmailChangeTokenData(string NewEmail);



    // ================= OTP =================

    public async Task GenerateAndSendDeleteAccountOtpAsync(User user)
    {
        var email = user.Email.Value.ToLower().Trim();

        await SendOtpAsync(
            rateKey: $"DeleteAccount:Rate:{email}",
            otpKey: $"DeleteAccount:Otp:{email}",
            targetEmail: email);
    }

    public async Task GenerateAndSendEmailVerificationOtpAsync(User user)
    {
        var email = user.Email.Value.ToLower().Trim();

        await SendOtpAsync(
            rateKey: $"EmailVerify:Rate:{email}",
            otpKey: $"EmailVerify:Otp:{email}",
            targetEmail: email);
    }

    public async Task GenerateAndSendEmailChangeVerificationOtpAsync(User user, Email newEmail)
    {
        var currentEmail = user.Email.Value.ToLower().Trim();
        var targetEmail = newEmail.Value.ToLower().Trim();

        // 🔐 منع نفس الإيميل
        if (currentEmail == targetEmail)
            throw new InfrastructureException(
                "New email must be different from current email.",
                ErrorCodes.InvalidInput);

        await SendEmailChangeOtpAsync(
            rateKey: $"EmailChange:Rate:{currentEmail}",
            otpKey: $"EmailChange:Otp:{currentEmail}",
            newEmail: targetEmail);
    }

    public async Task<bool> VerifyDeleteAccountOtpAsync(string email, string otp)
    {
        email = email.ToLower().Trim();

        var key = $"DeleteAccount:Otp:{email}";
        var stored = await _cache.GetAsync<OtpData>(key);

        if (stored is null)
            return false;

        if (stored.Code != otp)
            return false;

        await _cache.RemoveAsync(key);

        return true;
    }

    public async Task<bool> VerifyOtpAsync(string email, string otp)
    {
        email = email.ToLower().Trim();

        var key = $"EmailVerify:Otp:{email}";

        var stored = await _cache.GetAsync<OtpData>(key);

        if (stored is null)
            return false;

        if (stored.Code != otp)
            return false;

        await _cache.RemoveAsync(key);

        return true;
    }

    // 🔥 خاص بتأكيد تغيير الإيميل
    public async Task<(bool IsValid, Email? NewEmail)> VerifyEmailChangeOtpAsync(User user, string otp)
    {
        var currentEmail = user.Email.Value.ToLower().Trim();

        var key = $"EmailChange:Otp:{currentEmail}";

        var stored = await _cache.GetAsync<EmailChangeOtpData>(key);

        if (stored is null)
            return (false, null);

        if (stored.Code != otp)
            return (false, null);

        await _cache.RemoveAsync(key);

        return (
            true,
            new Email(stored.NewEmail));
    }

    private async Task SendOtpAsync(string rateKey, string otpKey, string targetEmail)
    {
        if (await _cache.ExistsAsync(rateKey))
            throw new InfrastructureException(
                "You’ve requested too many codes.",
                ErrorCodes.TooManyRequests);

        await _cache.SetAsync(rateKey, true, TimeSpan.FromMinutes(2));

        var otp = GenerateOtp();

        await _cache.SetAsync(
            otpKey,
            new OtpData(otp),
            TimeSpan.FromMinutes(10));

        await _emailService.SendVerificationOtpAsync(targetEmail, otp);
    }

    private async Task SendEmailChangeOtpAsync(string rateKey, string otpKey, string newEmail)
    {
        if (await _cache.ExistsAsync(rateKey))
            throw new InfrastructureException(
                "You’ve requested too many email change attempts.",
                ErrorCodes.TooManyRequests);

        await _cache.SetAsync(rateKey, true, TimeSpan.FromMinutes(2));

        var otp = GenerateOtp();

        var data = new EmailChangeOtpData(
            NewEmail: newEmail,
            Code: otp);

        await _cache.SetAsync(
            otpKey,
            data,
            TimeSpan.FromMinutes(10));

        // 📩 الإرسال للإيميل الجديد فقط
        await _emailService.SendVerificationOtpAsync(newEmail, otp);
    }


    // ================= TOKEN =================

    public async Task GenerateAndSendEmailVerificationUrlAsync(User user)
    {
        var email = user.Email.Value.ToLower().Trim();

        var rateKey = $"EmailVerify:Rate:{email}";

        if (await _cache.ExistsAsync(rateKey))
            throw new InfrastructureException(
                "You’ve requested too many codes.",
                ErrorCodes.TooManyRequests);

        await _cache.SetAsync(rateKey, true, TimeSpan.FromMinutes(2));

        var token = GenerateToken();
        var hashed = HashToken(token);

        var key = $"EmailVerify:Token:{hashed}";

        await _cache.SetAsync(
            key,
            new TokenData(user.Id.Value),
            TimeSpan.FromMinutes(10));

        var link = $"{_options.BaseUrl}/verify-email?token={token}";

        await _emailService.SendVerificationLinkAsync(email, link);
    }

    public async Task GenerateAndSendEmailChangeVerificationUrlAsync(User user, Email newEmail)
    {
        var currentEmail = user.Email.Value.ToLower().Trim();
        var targetEmail = newEmail.Value.ToLower().Trim();

        if (currentEmail == targetEmail)
            throw new InfrastructureException(
                "New email must be different from current email.",
                ErrorCodes.InvalidInput);

        var rateKey = $"EmailChange:Rate:{currentEmail}";

        if (await _cache.ExistsAsync(rateKey))
            throw new InfrastructureException(
                "You’ve requested too many codes.",
                ErrorCodes.TooManyRequests);

        await _cache.SetAsync(rateKey, true, TimeSpan.FromMinutes(2));

        var token = GenerateToken();
        var hashed = HashToken(token);

        var key = $"EmailChange:Token:{hashed}";

        var data = new EmailChangeTokenData(NewEmail: targetEmail);

        await _cache.SetAsync(
            key,
            data,
            TimeSpan.FromMinutes(10));

        var link = $"{_options.BaseUrl}/change-email/confirm?token={token}";

        await _emailService.SendVerificationLinkAsync(targetEmail, link);
    }

    public async Task<(bool IsValid, ID? UserId)> VerifyTokenAsync(string token)
    {
        var hashed = HashToken(token);

        var key = $"EmailVerify:Token:{hashed}";

        var stored = await _cache.GetAsync<TokenData>(key);

        if (stored is null)
            return (false, null);

        await _cache.RemoveAsync(key);

        return (true, ID.From(stored.UserId));
    }

    public async Task<(bool IsValid, Email? NewEmail)> VerifyEmailChangeTokenAsync(string token)
    {
        var hashed = HashToken(token);

        var key = $"EmailChange:Token:{hashed}";

        var stored = await _cache.GetAsync<EmailChangeTokenData>(key);

        if (stored is null)
            return (false, null);

        await _cache.RemoveAsync(key);

        return (
            true,
            new Email(stored.NewEmail));
    }

    // ================= HELPERS =================

    private string GenerateOtp()
    {
        var bytes = new byte[4];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);

        var value = BitConverter.ToUInt32(bytes, 0) % 900000 + 100000;
        return value.ToString();
    }

    private string GenerateToken(int size = 32)
    {
        var bytes = new byte[size];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);

        return Convert.ToBase64String(bytes)
            .Replace("+", "")
            .Replace("/", "")
            .Replace("=", "");
    }

    private string HashToken(string token)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(token));

        return Convert.ToBase64String(bytes);
    }
}