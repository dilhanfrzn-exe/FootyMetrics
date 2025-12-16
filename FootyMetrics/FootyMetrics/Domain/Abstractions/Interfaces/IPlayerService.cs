using FootyMetrics.Domain.Models;
namespace FootyMetrics.Domain.Abstractions.Interfaces
{
    public interface IPlayerService
    {
        Task<Player> GetPlayerInfoAsync(string playerName);
    }
}

