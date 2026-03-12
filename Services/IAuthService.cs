using DevSimple.Entities;

namespace DevSimple.Services
{
    public interface IAuthService
    {
        string GenerateJwtToken(User user);
        void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt);
        bool VerifyPasswordHash(string password, byte[] passwordHash, byte[] passwordSalt);
    }
}