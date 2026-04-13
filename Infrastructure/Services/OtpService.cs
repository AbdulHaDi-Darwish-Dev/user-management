using Shared;
using System.Text;
using Infrastructure;
using Domain.Entities;
using Domain.ValueObjects;
using Infrastructure.Email;
using Application.Services;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using Application.Common.Interfaces;

public class OtpService : IOtpService
{
    private readonly ICacheService _cache;
    private readonly ResendOptions _options;
    private readonly IEmailService _emailService;
    public OtpService(
        ICacheService cache,
        IEmailService emailService,
        IOptions<ResendOptions> options)
    {
        _cache = cache;
        _options = options.Value;
        _emailService = emailService;
    }

    private record OtpData(string Code);
    private record TokenData(string UserId);

    // ================= OTP =================

    public async Task GenerateAndSendEmailVerificationOtpAsync(User user)
    {
        var email = user.Email.Value.ToLower().Trim();

        var rateKey = $"EmailVerify:Rate:{email}";

        if (await _cache.ExistsAsync(rateKey))
            throw new InfrastructureException(
                "You’ve requested too many codes. Please wait 2 minutes before trying again.",
                ErrorCodes.TooManyRequests);

        await _cache.SetAsync(rateKey, true, TimeSpan.FromMinutes(2));

        var key = $"EmailVerify:Otp:{email}";

        var otp = GenerateOtp();

        await _cache.SetAsync(key, new OtpData(otp), TimeSpan.FromMinutes(10));

        await _emailService.SendVerificationOtpAsync(email, otp);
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

    // ================= TOKEN =================

    public async Task GenerateAndSendEmailVerificationUrlAsync(User user)
    {
        var rateKey = $"EmailVerify:Rate:{user.Id.Value}";

        if (await _cache.ExistsAsync(rateKey))
            throw new InfrastructureException(
                "You’ve requested too many codes. Please wait 2 minutes before trying again.",
                ErrorCodes.TooManyRequests);

        await _cache.SetAsync(rateKey, true, TimeSpan.FromMinutes(2));

        var token = GenerateToken();
        var hashed = HashToken(token);

        var key = $"EmailVerify:Token:{hashed}";

        var data = new TokenData(user.Id.Value);

        await _cache.SetAsync(key, data, TimeSpan.FromMinutes(10));

        var link =
            $"{_options.BaseUrl}/verify-email?token={token}";

        await _emailService.SendVerificationLinkAsync(user.Email.Value, link);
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