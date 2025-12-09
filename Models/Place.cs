using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantRoulette.Models
{
    public class Place
    {
        public int Id { get; set; }
        public long ExternalId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Uri? Link { get; set; }
        public DateTime? UpdateTime { get; set; }

        public ICollection<Category> Categories { get; set; } = new List<Category>();
        public ICollection<PlaceVisit> PlaceVisits { get; set; } = new List<PlaceVisit>();
        public ICollection<PlannedVisit> PlannedVisits { get; set; } = new List<PlannedVisit>();
        public ICollection<ExcludedPlace> ExcludedPlaces { get; set; } = new List<ExcludedPlace>();

        public override string ToString()
        {
            return  $"Place:\n" +
                    $"Id: {Id}\n" +
                    $"ExternalId: {ExternalId}\n" +
                    $"Name: {Name}\n" +
                    $"Description: {Description}\n" +
                    $"Link: {Link}\n" +
                    $"Category: {Categories}\n";
        }
    }
}
