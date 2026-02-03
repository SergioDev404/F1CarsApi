namespace F1CarsApi.Models
{
    public class Car
    {
        public int CarId { get; set; }   
        public string? Model { get; set; }
        public int Year { get; set; }
        public int Horsepower { get; set; }

        public int TeamId { get; set; } 
        public Team? Team { get; set; }
    }
}
