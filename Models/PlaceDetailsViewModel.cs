namespace RestaurantRoulette.Models
{
    public class PlaceDetailsViewModel
    {
        public Place Place { get; set; }
        public bool IsPlanned { get; set; }
        public bool IsVisited { get; set; }
        public bool IsExcluded { get; set; }
        public DateTime? VisitDate { get; set; }
    }
}
