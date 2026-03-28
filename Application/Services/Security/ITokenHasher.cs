namespace Application.Services.Security
{
    public interface ITokenHasher
    {
        string Hash(string plainText);
        bool Verify(string plainText, string hashedText);
    }
}