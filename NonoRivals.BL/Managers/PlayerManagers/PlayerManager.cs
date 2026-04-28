using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NonoRivals.PL.Entities;
using NonoRivals.BL.Models.Players;

namespace NonoRivals.BL.Managers
{
    public class LoginFailureException : Exception
    {
        public LoginFailureException() : base("Cannot log in with these credentials.") { }
        public LoginFailureException(string message) : base(message) { }
    }

    public class PlayerManager : GenericManager<tblPlayer>
    {
        public PlayerManager(DbContextOptions<NonoRivalsEntities> options, ILogger logger)
            : base(options, logger) { }

        public PlayerManager(DbContextOptions<NonoRivalsEntities> options)
            : base(options) { }

        public static string GetHash(string password)
        {
            using var hasher = SHA1.Create();
            var hashbytes = Encoding.UTF8.GetBytes(password);
            return Convert.ToBase64String(hasher.ComputeHash(hashbytes));
        }

        public async Task<Guid> InsertAsync(Player player, bool rollback = false)
        {
            tblPlayer row = Map<Player, tblPlayer>(player);

            row.password = GetHash(player.password);

            return await base.InsertAsync(row, null, rollback);
        }

        public async Task<int> UpdateAsync(Player player, bool rollback = false)
        {
            tblPlayer row = Map<Player, tblPlayer>(player);
            return await base.UpdateAsync(row, null, rollback);
        }

        public async Task<List<Player>> LoadAsync()
        {
            var rows = await base.LoadAsync();
            return rows.Select(e => Map<tblPlayer, Player>(e)).ToList();
        }
        public async Task<List<Player>> LoadAsync(Expression<Func<tblPlayer, bool>> predicate)
        {
            var rows = await base.LoadAsync(predicate);
            return rows.Select(e => Map<tblPlayer, Player>(e)).ToList();
        }

        public async Task<Player> LoadPlayerByIdAsync(Guid id)
        {
            tblPlayer row = await base.LoadByIdAsync(id);
            return Map<tblPlayer, Player>(row);
        }

        public async Task<bool> Login(Player user)
        {
            if (string.IsNullOrEmpty(user.Username))
                throw new LoginFailureException("Username was not entered.");

            if (string.IsNullOrEmpty(user.password))
                throw new LoginFailureException("Password was not entered.");

            using var dc = new NonoRivalsEntities(options);

            // Find by username, not ID
            tblPlayer row = dc.tblPlayers.FirstOrDefault(u => u.Username == user.Username);

            if (row == null)
                throw new LoginFailureException("Username was not found.");

            if (row.password != GetHash(user.password))
                throw new LoginFailureException("Incorrect password.");

            // Map PL → BL
            user.Id = row.Id;
            user.Username = row.Username;

            return true;
        }
    }
}
