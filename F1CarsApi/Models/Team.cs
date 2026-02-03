namespace F1CarsApi.Models
{
    public class Team
    {
        public int TeamId { get; set; }   
        public string? Name { get; set; }
        public string? Country { get; set; }

        public List<Car> Cars { get; set; }= new ();
    }
}
