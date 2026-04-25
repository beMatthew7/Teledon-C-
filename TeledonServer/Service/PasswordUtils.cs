namespace TeledonServer.Service;

public static class PasswordUtils
{
    private const int SaltRounds = 12;


    public static string HashPassword(string plainPassword)
    {
        return BCrypt.Net.BCrypt.HashPassword(plainPassword, SaltRounds);
    }


    public static bool VerifyPassword(string plainPassword, string hashed)
    {
        try
        {
            if (string.IsNullOrEmpty(hashed)) return false;
            
            return BCrypt.Net.BCrypt.Verify(plainPassword, hashed);
        }
        catch (Exception)
        {
            return false;
        }
    }
}