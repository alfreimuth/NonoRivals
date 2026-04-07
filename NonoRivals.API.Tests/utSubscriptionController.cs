using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using Nonorivals.API.Test;
using NonoRivals.BL.Models.Brackets;
using NonoRivals.BL.Models.Players;
using System.Text;

namespace NonoRivals.API.Test
{
    [TestClass]
    public class utSubscriptionController : utBase<Subscription>
    {
        [TestMethod]
        public async Task LoadTestAsync()
        {
            var response = await client.GetStringAsync("Subscription");
            dynamic items = JsonConvert.DeserializeObject(response)!;
            List<Subscription> values = ((Newtonsoft.Json.Linq.JArray)items).ToObject<List<Subscription>>()!;

            Assert.IsTrue(values.Count >= 0);
        }

        [TestMethod]
        public async Task InsertTestAsync()
        {
            Guid ageBracketId = Guid.Empty;
            Guid zipBracketId = Guid.Empty;
            Guid playerId = Guid.Empty;

            try
            {
                ageBracketId = await CreateTestAgeBracketAsync();
                zipBracketId = await CreateTestZipBracketAsync();
                playerId = await CreateTestPlayerAsync(ageBracketId, zipBracketId);

                await base.InsertTestAsync<Subscription>(
                    new Subscription
                    {
                        PlayerId = playerId,
                        Status = SubscriptionStatus.Active,
                        StartDate = DateTime.UtcNow,
                        EndDate = null,
                        AutoRenew = true,
                        HoldUntil = null,
                        CreatedOn = DateTime.UtcNow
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
            Guid ageBracketId = Guid.Empty;
            Guid zipBracketId = Guid.Empty;
            Guid playerId = Guid.Empty;
            Guid subscriptionId = Guid.Empty;

            try
            {
                ageBracketId = await CreateTestAgeBracketAsync();
                zipBracketId = await CreateTestZipBracketAsync();
                playerId = await CreateTestPlayerAsync(ageBracketId, zipBracketId);
                subscriptionId = await CreateTestSubscriptionAsync(playerId);

                await base.DeleteTestAsync<Subscription>(e => e.Id == subscriptionId);
            }
            finally
            {
                await SafeDeleteAsync($"Subscription/{subscriptionId}/false");
                await SafeDeleteAsync($"Player/{playerId}/false");
                await SafeDeleteAsync($"AgeBracket/{ageBracketId}/false");
                await SafeDeleteAsync($"ZipBracket/{zipBracketId}/false");
            }
        }

        [TestMethod]
        public async Task LoadByIdTestAsync()
        {
            Guid ageBracketId = Guid.Empty;
            Guid zipBracketId = Guid.Empty;
            Guid playerId = Guid.Empty;
            Guid subscriptionId = Guid.Empty;

            try
            {
                ageBracketId = await CreateTestAgeBracketAsync();
                zipBracketId = await CreateTestZipBracketAsync();
                playerId = await CreateTestPlayerAsync(ageBracketId, zipBracketId);
                subscriptionId = await CreateTestSubscriptionAsync(playerId);

                await base.LoadByIdTestAsync<Subscription>(e => e.Id == subscriptionId);
            }
            finally
            {
                await SafeDeleteAsync($"Subscription/{subscriptionId}/false");
                await SafeDeleteAsync($"Player/{playerId}/false");
                await SafeDeleteAsync($"AgeBracket/{ageBracketId}/false");
                await SafeDeleteAsync($"ZipBracket/{zipBracketId}/false");
            }
        }

        [TestMethod]
        public async Task UpdateTestAsync()
        {
            Guid ageBracketId = Guid.Empty;
            Guid zipBracketId = Guid.Empty;
            Guid playerId = Guid.Empty;
            Guid subscriptionId = Guid.Empty;

            try
            {
                ageBracketId = await CreateTestAgeBracketAsync();
                zipBracketId = await CreateTestZipBracketAsync();
                playerId = await CreateTestPlayerAsync(ageBracketId, zipBracketId);
                subscriptionId = await CreateTestSubscriptionAsync(playerId);

                await base.UpdateTestAsync<Subscription>(
                    e => e.Id == subscriptionId,
                    new Subscription
                    {
                        PlayerId = playerId,
                        Status = SubscriptionStatus.HoldingForTournament,
                        StartDate = DateTime.UtcNow.AddDays(-1),
                        EndDate = DateTime.UtcNow.AddMonths(1),
                        AutoRenew = false,
                        HoldUntil = DateTime.UtcNow.AddDays(7),
                        CreatedOn = DateTime.UtcNow
                    });
            }
            finally
            {
                await SafeDeleteAsync($"Subscription/{subscriptionId}/false");
                await SafeDeleteAsync($"Player/{playerId}/false");
                await SafeDeleteAsync($"AgeBracket/{ageBracketId}/false");
                await SafeDeleteAsync($"ZipBracket/{zipBracketId}/false");
            }
        }

        private async Task<Guid> CreateTestSubscriptionAsync(Guid playerId)
        {
            Subscription subscription = new Subscription
            {
                PlayerId = playerId,
                Status = SubscriptionStatus.Active,
                StartDate = DateTime.UtcNow,
                EndDate = null,
                AutoRenew = true,
                HoldUntil = null,
                CreatedOn = DateTime.UtcNow
            };

            var content = new StringContent(
                JsonConvert.SerializeObject(subscription),
                Encoding.UTF8,
                "application/json");

            HttpResponseMessage response = await client.PostAsync("Subscription/false", content);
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