using FootyMetrics.Domain.Abstractions.Interfaces;
using FootyMetrics.Domain.Models;
using System.Security.Cryptography.X509Certificates;
namespace FootyMetrics.Application.Services
{
    public class PlayerService : IPlayerService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpClientFactory _httpClientFactory;

        public PlayerService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;

            _httpClient = _httpClientFactory.CreateClient();
        
        }
        public async Task<Player> GetPlayerInfoAsync(string playerName)
        {
            var baseUrl = "https://www.thesportsdb.com/api/v1/json/123/searchplayers.php";
            var requestUrl = $"{baseUrl}?p={playerName}";


            var httpRequest = new HttpRequestMessage(HttpMethod.Get, requestUrl);

            return new Player { };
        }
    }
}
