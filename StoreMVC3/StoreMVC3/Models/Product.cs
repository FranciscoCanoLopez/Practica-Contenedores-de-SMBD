namespace StoreMVC3.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        public string? Name { get; set; }

        public decimal Price { get; set; }

        public ICollection<OrderDetail>? OrderDetails { get; set; }
    }
}
