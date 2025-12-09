namespace RestaurantRoulette.Models
{
    public class PlaceVisit
    {
        public int Id { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public int PlaceId { get; set; }
        public Place Place { get; set; }

        public DateTime? VisitDate { get; set; }

        public int Rating { get; set; }
    }
}
