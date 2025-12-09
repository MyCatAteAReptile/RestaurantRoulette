namespace RestaurantRoulette.Models
{
    public class ExcludedPlace
    {
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public int PlaceId { get; set; }
        public Place Place { get; set; }
    }
}
