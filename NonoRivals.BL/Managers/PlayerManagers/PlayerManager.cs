using System.Security.Cryptography;
using System.Text;

namespace NonoRivals.BL
{
    public class LoginFailureException : Exception
    {
        public LoginFailureException() : base("Cannot log in with these credentials.")
        {
        }

        public LoginFailureException(string message) : base(message)
        {
        }
    }
    public class PlayerManager : GenericManager<tblPlayer>
    {
        public PlayerManager(DbContextOptions<NonoRivalsEntities> options, ILogger logger)
            : base(options, logger) { }
        public PlayerManager(DbContextOptions<NonoRivalsEntities> options) : base(options) { }
        

        public static string GetHash(string password)
        {
            using (var hasher = SHA1.Create())
            {
                var hashbytes = Encoding.UTF8.GetBytes(password);
                return Convert.ToBase64String(hasher.ComputeHash(hashbytes));
            }
        }

        public async Task<Guid> InsertAsync(Player player, bool rollback = false)
        {
            try
            {
                tblPlayer row = Map<Player, tblPlayer>(player);
                return await base.InsertAsync(row, null, rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<int> UpdateAsync(Player player, bool rollback = false)
        {
            try
            {
                tblPlayer row = Map<Player, tblPlayer>(player);
                return await base.UpdateAsync(row, null, rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<Player>> LoadAsync()
        {
            try
            {
                List<Player> rows = new List<Player>();

                (await base.LoadAsync())
                    .ForEach(e => rows.Add(Map<tblPlayer, Player>(e)));

                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Player> LoadPlayerByIdAsync(Guid id)
        {
            try
            {
                tblPlayer row = await base.LoadByIdAsync(id);
                return Map<tblPlayer, Player>(row);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<bool> Login(Player user)
        {
            try
            {
                if (!string.IsNullOrEmpty(user.PlayerId))
                {
                    if (!string.IsNullOrEmpty(user.password))
                    {
                        using (NonoRivalsEntities dc = new NonoRivalsEntities(options))
                        {
                            tblPlayer tblPlayer = dc.tblPlayers.FirstOrDefault(u => u.Id == user.Id)!;
                            if (tblPlayer != null)
                            {
                                if (tblPlayer.password == GetHash(user.password))
                                {
                                    // Login successful
                                    user.Id = tblPlayer.Id;
                                    user.Username = tblPlayer.Username;
                                    return true;
                                }
                                else
                                {
                                    throw new LoginFailureException();
                                }
                            }
                            else
                            {
                                throw new LoginFailureException("PlayerId was not found.");
                            }
                        }
                    }
                    else
                    {
                        throw new LoginFailureException("Password was not entered.");
                    }
                }
                else
                {
                    throw new LoginFailureException("PlayerId was not entered.");
                }
            }
            catch (LoginFailureException)
            {
                throw;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}