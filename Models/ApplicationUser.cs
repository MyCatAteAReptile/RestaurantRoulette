using Microsoft.AspNetCore.Identity;

namespace RestaurantRoulette.Models
{
    public class ApplicationUser : IdentityUser
    {
        public ICollection<PlaceVisit> PlaceVisits { get; set; } = new List<PlaceVisit>();
        public ICollection<PlannedVisit> PlannedVisits { get; set; } = new List<PlannedVisit>();
        public ICollection<ExcludedPlace> ExcludedPlaces { get; set; } = new List<ExcludedPlace>();
    }
}
