using Prueba__2_CS.Models;
using System.Net.Http;
using System.Text.Json;

namespace Prueba_2_CS.Services
{
    public class RandomUserService
    {
        private readonly HttpClient _httpClient;
        private const string Seed = "prueba2cs"; 

        public RandomUserService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<UserModel>> GetUsersAsync(int page = 1, int results = 10)
        {
            string url = $"https://randomuser.me/api/?page={page}&results={results}&seed={Seed}";

            var response = await _httpClient.GetStringAsync(url);

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var data = JsonSerializer.Deserialize<RandomUserResponse>(response, options);

            return data?.Results ?? new List<UserModel>();
        }
    }
}
