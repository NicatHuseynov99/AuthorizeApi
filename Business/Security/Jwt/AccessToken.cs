namespace Business.Security.Jwt
{
    // Represents the token object returned to the user after successful login
    public class AccessToken
    {
        public string Token { get; set; }
        public DateTime Expiration { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; }
    }
}
