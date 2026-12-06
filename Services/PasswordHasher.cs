public class PasswordHasher : IPasswordHasher
{
    public string Hash(string password)
    {
      return  BCrypt.Net.BCrypt.HashPassword(password);
       
    }

    public bool verify(string password, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(password, hash);
         
    }
}