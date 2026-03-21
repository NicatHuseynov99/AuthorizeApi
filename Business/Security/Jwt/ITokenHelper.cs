using Entities.Concrete;

namespace Business.Security.Jwt
{
    // Interface that defines the contract for token creation
    public interface ITokenHelper
    {
        // Creates and returns a JWT access token for the given user
        AccessToken CreateToken(User user);
    }
}
