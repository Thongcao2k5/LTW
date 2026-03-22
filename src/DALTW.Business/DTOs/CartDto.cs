using System.Collections.Generic;
using System.Linq;

namespace DALTW.Business.DTOs
{
    public class CartItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Slug { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => Price * Quantity;
    }

    public class CartDto
    {
        public List<CartItemDto> Items { get; set; } = new List<CartItemDto>();
        public int TotalItems => Items.Sum(i => i.Quantity);
        public decimal GrandTotal => Items.Sum(i => i.TotalPrice);
    }
}
