namespace TeFlamurat.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string? Emri { get; set; }
        public string? Adresa { get; set; }
        public string? Qyteti { get; set; }
        public string? PostalCode { get; set; }
        public string Email { get; set; }
        public string? Numri { get; set; }

        public string? Shipping { get; set; }

        public string? Pagesa { get; set; }

        public double TotalPorosis { get; set; }

        public DateTime OrderPlaced { get; set; }

        public List<OrderItem> OrderItems { get; set; }

        public string AccessToken { get; set; }
    }
}
