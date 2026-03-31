namespace CarDealerApp.Models
{
    public class Sale
    {
        public int SaleID { get; set; }
        public int CarID { get; set; }
        public int ClientID { get; set; }
        public decimal FinalPrice { get; set; }
    }
}