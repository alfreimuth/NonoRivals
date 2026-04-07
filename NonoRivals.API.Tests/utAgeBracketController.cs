using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using Nonorivals.API.Test;
using NonoRivals.BL.Models.Brackets;
using System.Text;

namespace NonoRivals.API.Test
{
    [TestClass]
    public class utAgeBracketController : utBase<AgeBracket>
    {
        [TestMethod]
        public async Task LoadTestAsync()
        {
            var response = await client.GetStringAsync("AgeBracket");
            dynamic items = JsonConvert.DeserializeObject(response)!;
            List<AgeBracket> values = ((Newtonsoft.Json.Linq.JArray)items).ToObject<List<AgeBracket>>()!;

            Assert.IsTrue(values.Count > 0);
        }

        [TestMethod]
        public async Task InsertTestAsync()
        {
            await base.InsertTestAsync<AgeBracket>(
                new AgeBracket
                {
                    Name = $"Test Age Bracket {Guid.NewGuid()}",
                    MinAge = 8,
                    MaxAge = 10,
                    PlayerIds = new List<Guid>()
                });
        }

        [TestMethod]
        public async Task DeleteTestAsync()
        {
            Guid id = await CreateTestAgeBracketAsync();

            try
            {
                await base.DeleteTestAsync<AgeBracket>(e => e.Id == id);
            }
            finally
            {
                await client.DeleteAsync($"AgeBracket/{id}/false");
            }
        }

        [TestMethod]
        public async Task LoadByIdTestAsync()
        {
            Guid id = await CreateTestAgeBracketAsync();

            try
            {
                await base.LoadByIdTestAsync<AgeBracket>(e => e.Id == id);
            }
            finally
            {
                await client.DeleteAsync($"AgeBracket/{id}/false");
            }
        }

        [TestMethod]
        public async Task UpdateTestAsync()
        {
            Guid id = await CreateTestAgeBracketAsync();

            try
            {
                await base.UpdateTestAsync<AgeBracket>(
                    e => e.Id == id,
                    new AgeBracket
                    {
                        Name = "Updated Age Bracket",
                        MinAge = 11,
                        MaxAge = 14,
                        PlayerIds = new List<Guid>()
                    });
            }
            finally
            {
                await client.DeleteAsync($"AgeBracket/{id}/false");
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

            HttpResponseMessage response = await client.PostAsync("AgeBracket/false", content);
            response.EnsureSuccessStatusCode();

            string result = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Guid>(result);
        }
    }
}