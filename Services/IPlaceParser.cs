using RestaurantRoulette.Models;

namespace RestaurantRoulette.Services
{
    public interface IPlaceParser
    {
        Task<IEnumerable<Place>> ParseAsync(Stream stream);
    }
}
