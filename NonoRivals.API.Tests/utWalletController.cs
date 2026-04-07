using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using Nonorivals.API.Test;
using NonoRivals.BL.Models.Brackets;
using NonoRivals.BL.Models.Players;
using System.Text;

namespace NonoRivals.API.Test
{
    [TestClass]
    public class utWalletController : utBase<Wallet>
    {
        [TestMethod]
        public async Task LoadTestAsync()
        {
            var response = await client.GetStringAsync("Wallet");
            dynamic items = JsonConvert.DeserializeObject(response)!;
            List<Wallet> values = ((Newtonsoft.Json.Linq.JArray)items).ToObject<List<Wallet>>()!;

            Assert.IsTrue(values.Count >= 0);
        }

        [TestMethod]
        public async Task InsertTestAsync()
        {
            Guid playerId = Guid.Empty;
            Guid ageBracketId = Guid.Empty;
            Guid zipBracketId = Guid.Empty;

            try
            {
                ageBracketId = await CreateTestAgeBracketAsync();
                zipBracketId = await CreateTestZipBracketAsync();
                playerId = await CreateTestPlayerAsync(ageBracketId, zipBracketId);

                await base.InsertTestAsync<Wallet>(
                    new Wallet
                    {
                        PlayerId = playerId,
                        Balance = 10,
                        PendingEarnings = 5,
                        LifetimeEarnings = 50,
                        LastUpdated = DateTime.UtcNow
                    });
            }
            finally
            {
                await SafeDeleteAsync($"Player/{playerId}/false");
                await SafeDeleteAsync($"AgeBracket/{ageBracketId}/false");
                await SafeDeleteAsync($"ZipBracket/{zipBracketId}/false");
            }
        }

        [TestMethod]
        public async Task DeleteTestAsync()
        {
            Guid playerId = Guid.Empty;
            Guid walletId = Guid.Empty;
            Guid ageBracketId = Guid.Empty;
            Guid zipBracketId = Guid.Empty;

            try
            {
                ageBracketId = await CreateTestAgeBracketAsync();
                zipBracketId = await CreateTestZipBracketAsync();
                playerId = await CreateTestPlayerAsync(ageBracketId, zipBracketId);
                walletId = await CreateTestWalletAsync(playerId);

                await base.DeleteTestAsync<Wallet>(e => e.Id == walletId);
            }
            finally
            {
                await SafeDeleteAsync($"Wallet/{walletId}/false");
                await SafeDeleteAsync($"Player/{playerId}/false");
                await SafeDeleteAsync($"AgeBracket/{ageBracketId}/false");
                await SafeDeleteAsync($"ZipBracket/{zipBracketId}/false");
            }
        }

        [TestMethod]
        public async Task LoadByIdTestAsync()
        {
            Guid playerId = Guid.Empty;
            Guid walletId = Guid.Empty;
            Guid ageBracketId = Guid.Empty;
            Guid zipBracketId = Guid.Empty;

            try
            {
                ageBracketId = await CreateTestAgeBracketAsync();
                zipBracketId = await CreateTestZipBracketAsync();
                playerId = await CreateTestPlayerAsync(ageBracketId, zipBracketId);
                walletId = await CreateTestWalletAsync(playerId);

                await base.LoadByIdTestAsync<Wallet>(e => e.Id == walletId);
            }
            finally
            {
                await SafeDeleteAsync($"Wallet/{walletId}/false");
                await SafeDeleteAsync($"Player/{playerId}/false");
                await SafeDeleteAsync($"AgeBracket/{ageBracketId}/false");
                await SafeDeleteAsync($"ZipBracket/{zipBracketId}/false");
            }
        }

        [TestMethod]
        public async Task UpdateTestAsync()
        {
            Guid playerId = Guid.Empty;
            Guid walletId = Guid.Empty;
            Guid ageBracketId = Guid.Empty;
            Guid zipBracketId = Guid.Empty;

            try
            {
                ageBracketId = await CreateTestAgeBracketAsync();
                zipBracketId = await CreateTestZipBracketAsync();
                playerId = await CreateTestPlayerAsync(ageBracketId, zipBracketId);
                walletId = await CreateTestWalletAsync(playerId);

                await base.UpdateTestAsync<Wallet>(
                    e => e.Id == walletId,
                    new Wallet
                    {
                        PlayerId = playerId,
                        Balance = 100,
                        PendingEarnings = 20,
                        LifetimeEarnings = 200,
                        LastUpdated = DateTime.UtcNow
                    });
            }
            finally
            {
                await SafeDeleteAsync($"Wallet/{walletId}/false");
                await SafeDeleteAsync($"Player/{playerId}/false");
                await SafeDeleteAsync($"AgeBracket/{ageBracketId}/false");
                await SafeDeleteAsync($"ZipBracket/{zipBracketId}/false");
            }
        }

        private async Task<Guid> CreateTestWalletAsync(Guid playerId)
        {
            Wallet wallet = new Wallet
            {
                PlayerId = playerId,
                Balance = 10,
                PendingEarnings = 5,
                LifetimeEarnings = 50,
                LastUpdated = DateTime.UtcNow
            };

            var content = new StringContent(
                JsonConvert.SerializeObject(wallet),
                Encoding.UTF8,
                "application/json");

            HttpResponseMessage response = await client.PostAsync("Wallet/false", content);
            response.EnsureSuccessStatusCode();

            string result = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Guid>(result);
        }

        private async Task<Guid> CreateTestPlayerAsync(Guid ageBracketId, Guid zipBracketId)
        {
            Player player = new Player
            {
                PlayerId = $"PID_{Guid.NewGuid()}",
                Username = $"user_{Guid.NewGuid():N}".Substring(0, 12),
                Email = $"test_{Guid.NewGuid():N}@example.com",
                Zip = 54911,
                BirthDate = new DateOnly(2005, 1, 1),
                password = "Test123!",
                AgeBracketId = ageBracketId,
                ZipBracketId = zipBracketId,
                CurrentTournamentScore = 0,
                ThemeId = 1
            };

            var content = new StringContent(
                JsonConvert.SerializeObject(player),
                Encoding.UTF8,
                "application/json");

            HttpResponseMessage response = await client.PostAsync("Player/false", content);
            response.EnsureSuccessStatusCode();

            string result = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Guid>(result);
        }

        private async Task<Guid> CreateTestAgeBracketAsync()
        {
            AgeBracket bracket = new AgeBracket
            {
                Name = $"AgeBracket_{Guid.NewGuid()}",
                MinAge = 8,
                MaxAge = 10,
                PlayerIds = new List<Guid>()
            };

            var content = new StringContent(
                JsonConvert.SerializeObject(bracket),
                Encoding.UTF8,
                "application/json");

            HttpResponseMessage response = await client.PostAsync("AgeBracket/false", content);
            response.EnsureSuccessStatusCode();

            string result = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Guid>(result);
        }

        private async Task<Guid> CreateTestZipBracketAsync()
        {
            ZipBracket bracket = new ZipBracket
            {
                Description = $"ZipBracket_{Guid.NewGuid()}",
                MinZip = 54911,
                MaxZip = 54915,
                PlayerIds = new List<Guid>()
            };

            var content = new StringContent(
                JsonConvert.SerializeObject(bracket),
                Encoding.UTF8,
                "application/json");

            HttpResponseMessage response = await client.PostAsync("ZipBracket/false", content);
            response.EnsureSuccessStatusCode();

            string result = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Guid>(result);
        }

        private async Task SafeDeleteAsync(string route)
        {
            if (route.Contains(Guid.Empty.ToString()))
                return;

            try
            {
                await client.DeleteAsync(route);
            }
            catch
            {
            }
        }
    }
}