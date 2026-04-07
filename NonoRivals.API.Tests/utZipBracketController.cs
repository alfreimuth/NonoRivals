using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using Nonorivals.API.Test;
using NonoRivals.BL.Models.Brackets;
using System.Text;

namespace NonoRivals.API.Test
{
    [TestClass]
    public class utZipBracketController : utBase<ZipBracket>
    {
        [TestMethod]
        public async Task LoadTestAsync()
        {
            var response = await client.GetStringAsync("ZipBracket");
            dynamic items = JsonConvert.DeserializeObject(response)!;
            List<ZipBracket> values = ((Newtonsoft.Json.Linq.JArray)items).ToObject<List<ZipBracket>>()!;

            Assert.IsTrue(values.Count > 0);
        }

        [TestMethod]
        public async Task InsertTestAsync()
        {
            await base.InsertTestAsync<ZipBracket>(
                new ZipBracket
                {
                    Description = $"Test Zip Bracket {Guid.NewGuid()}",
                    MinZip = 54911,
                    MaxZip = 54915,
                    PlayerIds = new List<Guid>()
                });
        }

        [TestMethod]
        public async Task DeleteTestAsync()
        {
            Guid id = await CreateTestZipBracketAsync();

            try
            {
                await base.DeleteTestAsync<ZipBracket>(e => e.Id == id);
            }
            finally
            {
                await client.DeleteAsync($"ZipBracket/{id}/false");
            }
        }

        [TestMethod]
        public async Task LoadByIdTestAsync()
        {
            Guid id = await CreateTestZipBracketAsync();

            try
            {
                await base.LoadByIdTestAsync<ZipBracket>(e => e.Id == id);
            }
            finally
            {
                await client.DeleteAsync($"ZipBracket/{id}/false");
            }
        }

        [TestMethod]
        public async Task UpdateTestAsync()
        {
            Guid id = await CreateTestZipBracketAsync();

            try
            {
                await base.UpdateTestAsync<ZipBracket>(
                    e => e.Id == id,
                    new ZipBracket
                    {
                        Description = "Updated Zip Bracket",
                        MinZip = 54911,
                        MaxZip = 54922,
                        PlayerIds = new List<Guid>()
                    });
            }
            finally
            {
                await client.DeleteAsync($"ZipBracket/{id}/false");
            }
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
    }
}