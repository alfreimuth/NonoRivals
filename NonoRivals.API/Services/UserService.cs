using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NonoRivals.API.Models;
using NonoRivals.API.Helpers;
using NonoRivals.BL.Models.Players;
using NonoRivals.BL.Managers;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace NonoRivals.API.Services
{
    public interface IUserService
    {
        AuthenticateResponse? Authenticate(AuthenticateRequest model);
        Task<IEnumerable<Player>> GetAll();
        Task<Player> GetById(Guid id);
    }

    public class UserService : IUserService
    {
        List<Player> _users;

        private readonly AppSettings _appSettings;
        private readonly DbContextOptions<NonoRivalsEntities> dbOptions;
        private readonly ILogger<UserService> logger;

        public UserService(ILogger<UserService> logger,
                           IOptions<AppSettings> appSettings,
                           DbContextOptions<NonoRivalsEntities> options)
        {
            this.logger = logger;
            _appSettings = appSettings.Value;
            dbOptions = options;

        }

        public AuthenticateResponse? Authenticate(AuthenticateRequest model)
        {
            var user = new PlayerManager(dbOptions)
                            .LoadAsync()
                            .Result
                            .SingleOrDefault(x => x.PlayerId == model.PlayerId
                                            && x.password == PlayerManager.GetHash(model.Password));

            // return null if user not found
            if (user == null) return null;

            // authentication successful so generate jwt token
            var token = generateJwtToken(user);

            return new AuthenticateResponse(user, token);
        }

        public async Task<IEnumerable<Player>> GetAll()
        {
            _users = new PlayerManager(dbOptions).LoadAsync().Result;
            return _users;
        }

        public async Task<Player> GetById(Guid id)
        {
            return new PlayerManager(dbOptions).LoadAsync().Result.FirstOrDefault(x => x.Id == id)!;
        }

        // helper methods

        private string generateJwtToken(Player user)
        {
            // generate token that is valid for 7 days
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_appSettings.Secret);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] { new Claim("id", user.Id.ToString()) }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            logger?.LogWarning("Token Generated: " + tokenHandler.WriteToken(token));
            return tokenHandler.WriteToken(token);
        }
    }
}
