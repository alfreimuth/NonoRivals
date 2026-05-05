using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NonoRivals.API.Helpers;
using NonoRivals.API.Models;
using NonoRivals.BL.Managers;
using NonoRivals.BL.Models.Players;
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
            using var context = new NonoRivalsEntities(dbOptions);

            var dbPlayer = context.tblPlayers
                .FirstOrDefault(p => p.Username.ToLower() == model.Username.ToLower());

            if (dbPlayer == null)
                return null;

            if (dbPlayer.password != PlayerManager.GetHash(model.Password))
                return null;

            var player = new Player
            {
                Id = dbPlayer.Id,
                Username = dbPlayer.Username,
                Email = dbPlayer.Email,
                Zip = dbPlayer.Zip,
                BirthDate = dbPlayer.BirthDate,
                password = dbPlayer.password,
                AgeBracketId = dbPlayer.AgeBracketId,
                ZipBracketId = dbPlayer.ZipBracketId,
                AgeZipBracketId = dbPlayer.AgeZipBracketId,
                TournamentId = dbPlayer.TournamentId,
                LeaderboardId = dbPlayer.LeaderboardId,
                CurrentTournamentScore = dbPlayer.CurrentTournamentScore,
                ThemeId = dbPlayer.ThemeId,
                League = dbPlayer.League,
                PendingLeague = dbPlayer.PendingLeague,
                PendingLeagueEffectiveDateUtc = dbPlayer.PendingLeagueEffectiveDateUtc
            };

            var token = generateJwtToken(player);

            return new AuthenticateResponse(player, token);
        }

        public async Task<IEnumerable<Player>> GetAll()
        {
            PlayerManager manager = new PlayerManager(dbOptions, logger);
            return await manager.LoadAsync();
        }

        public async Task<Player> GetById(Guid id)
        {
            PlayerManager manager = new PlayerManager(dbOptions, logger);
            var players = await manager.LoadAsync();
            return players.FirstOrDefault(x => x.Id == id)!;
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
