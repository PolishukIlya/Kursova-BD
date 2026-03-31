namespace CarDealerApp.Models
{
    public class Car
    {
        public int CarID { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public string EngineType { get; set; }
        public decimal Price { get; set; }
        public string Status { get; set; }
    }
}