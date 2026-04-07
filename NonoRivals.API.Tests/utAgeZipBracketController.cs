using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using Nonorivals.API.Test;
using NonoRivals.BL.Models.Brackets;
using System.Text;

namespace NonoRivals.API.Test
{
    [TestClass]
    public class utAgeZipBracketController : utBase<AgeZipBracket>
    {
        [TestMethod]
        public async Task LoadTestAsync()
        {
            await base.LoadTestAsync<AgeZipBracket>(3);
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

                await base.InsertTestAsync<AgeZipBracket>(
                    new AgeZipBracket
                    {
                        AgeBracketId = ageBracketId,
                        ZipBracketId = zipBracketId,
                        PlayerIds = new List<Guid>()
                    });
            }
            finally
            {
                if (ageBracketId != Guid.Empty)
                    await client.DeleteAsync($"AgeBracket/{ageBracketId}/false");

                if (zipBracketId != Guid.Empty)
                    await client.DeleteAsync($"ZipBracket/{zipBracketId}/false");
            }
        }

        [TestMethod]
        public async Task DeleteTestAsync()
        {
            await base.DeleteTestAsync<AgeZipBracket>(e => e.AgeBracketId != Guid.Empty && e.ZipBracketId != Guid.Empty);
        }

        [TestMethod]
        public async Task LoadByIdTestAsync()
        {
            await base.LoadByIdTestAsync<AgeZipBracket>(e => e.AgeBracketId != Guid.Empty && e.ZipBracketId != Guid.Empty);
        }

        [TestMethod]
        public async Task UpdateTestAsync()
        {
            Guid ageBracketId = Guid.Empty;
            Guid zipBracketId = Guid.Empty;

            try
            {
                ageBracketId = await CreateTestAgeBracketAsync();
                zipBracketId = await CreateTestZipBracketAsync();

                await base.UpdateTestAsync<AgeZipBracket>(
                    e => e.AgeBracketId != Guid.Empty && e.ZipBracketId != Guid.Empty,
                    new AgeZipBracket
                    {
                        AgeBracketId = ageBracketId,
                        ZipBracketId = zipBracketId,
                        PlayerIds = new List<Guid>()
                    });
            }
            finally
            {
                if (ageBracketId != Guid.Empty)
                    await client.DeleteAsync($"AgeBracket/{ageBracketId}/false");

                if (zipBracketId != Guid.Empty)
                    await client.DeleteAsync($"ZipBracket/{zipBracketId}/false");
            }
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

            HttpResponseMessage response = await client.PostAsync("AgeBracket", content);
            response.EnsureSuccessStatusCode();

            return JsonConvert.DeserializeObject<Guid>(
                await response.Content.ReadAsStringAsync());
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

            HttpResponseMessage response = await client.PostAsync("ZipBracket", content);
            response.EnsureSuccessStatusCode();

            return JsonConvert.DeserializeObject<Guid>(
                await response.Content.ReadAsStringAsync());
        }
    }
}