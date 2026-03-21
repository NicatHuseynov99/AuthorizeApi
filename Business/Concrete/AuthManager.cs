using Business.Abstract;
using Business.Security.Jwt;
using Core.Utilities.Results;
using Core.Utilities.Security.Hashing;
using DataAccess.Abstract;
using Entities.Concrete;
using Entities.Dtos.Auth;

namespace Business.Concrete
{
    public class AuthManager : IAuthService
    {
        private readonly IUserDal _userDal;
        private readonly ITokenHelper _tokenHelper;

        public AuthManager(IUserDal userDal, ITokenHelper tokenHelper)
        {
            _userDal = userDal;
            _tokenHelper = tokenHelper;
        }


        // Registers a new user by hashing the password and saving to the database
        public async Task<IResult> RegisterAsync(RegisterDto dto)
        {
            var existingUser = await _userDal.GetAsync(u => u.Email == dto.Email);
            if (existingUser != null)
                return new ErrorResult("This email is already registered.");

            byte[] passwordHash, passwordSalt;
            HashingHelper.CreatePasswordHash(dto.Password, out passwordHash, out
passwordSalt);

            var user = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                CreatedAt = DateTime.UtcNow
            };

            await _userDal.AddAsync(user);
            return new SuccessResult("Registration successful.");
        }


        // Validates user credentials and returns a JWT token if successful
        public async Task<IDataResult<TokenResponseDto>> LoginAsync(LoginDto dto)
        {
            var user = await _userDal.GetAsync(u => u.Email == dto.Email);
            if (user == null)
                return new ErrorDataResult<TokenResponseDto>("User not found.");

            if (!HashingHelper.VerifyPasswordHash(dto.Password, user.PasswordHash,
user.PasswordSalt))
                return new ErrorDataResult<TokenResponseDto>("Password is incorrect.");

            var token = _tokenHelper.CreateToken(user);

            var response = new TokenResponseDto
            {
                Token = token.Token,
                Expiration = token.Expiration
            };

            return new SuccessDataResult<TokenResponseDto>(response, "Loginsuccessful.");
          }


    }
}
