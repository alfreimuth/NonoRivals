using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using Nonorivals.API.Test;
using NonoRivals.BL.Models.Brackets;
using NonoRivals.BL.Models.Players;
using System.Text;

namespace NonoRivals.API.Test
{
    [TestClass]
    public class utPlayerController : utBase<Player>
    {
        [TestMethod]
        public async Task LoadTestAsync()
        {
            var response = await client.GetStringAsync("Player");
            dynamic items = JsonConvert.DeserializeObject(response)!;
            List<Player> values = ((Newtonsoft.Json.Linq.JArray)items).ToObject<List<Player>>()!;

            Assert.IsTrue(values.Count > 0);
        }

        [TestMethod]
        public async Task InsertTestAsync()
        {
            Guid ageBracketId = Guid.Empty;
            Guid zipBracketId = Guid.Empty;

            try
            {
                ageBracketId = await CreateTestAgeBracketAsync();
                zipBracketId = await CreateTestZipBracketAsync();

                await base.InsertTestAsync<Player>(
                    new Player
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
                    });
            }
            finally
            {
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

            try
            {
                ageBracketId = await CreateTestAgeBracketAsync();
                zipBracketId = await CreateTestZipBracketAsync();
                playerId = await CreateTestPlayerAsync(ageBracketId, zipBracketId);

                await base.DeleteTestAsync<Player>(e => e.Id == playerId);
            }
            finally
            {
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

            try
            {
                ageBracketId = await CreateTestAgeBracketAsync();
                zipBracketId = await CreateTestZipBracketAsync();
                playerId = await CreateTestPlayerAsync(ageBracketId, zipBracketId);

                await base.LoadByIdTestAsync<Player>(e => e.Id == playerId);
            }
            finally
            {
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

            try
            {
                ageBracketId = await CreateTestAgeBracketAsync();
                zipBracketId = await CreateTestZipBracketAsync();
                playerId = await CreateTestPlayerAsync(ageBracketId, zipBracketId);

                await base.UpdateTestAsync<Player>(
                    e => e.Id == playerId,
                    new Player
                    {
                        PlayerId = $"UPDATED_{Guid.NewGuid()}",
                        Username = $"updated_{Guid.NewGuid():N}".Substring(0, 12),
                        Email = $"updated_{Guid.NewGuid():N}@example.com",
                        Zip = 54922,
                        BirthDate = new DateOnly(2004, 5, 5),
                        password = "Updated123!",
                        AgeBracketId = ageBracketId,
                        ZipBracketId = zipBracketId,
                        CurrentTournamentScore = 10,
                        ThemeId = 2
                    });
            }
            finally
            {
                await SafeDeleteAsync($"Player/{playerId}/false");
                await SafeDeleteAsync($"AgeBracket/{ageBracketId}/false");
                await SafeDeleteAsync($"ZipBracket/{zipBracketId}/false");
            }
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