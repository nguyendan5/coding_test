using System;
using System.Collections.Generic;
using System.Text;

namespace coding_test.Models
{
    public class Order
    {
        public string OrderId { get; set; } = string.Empty;
        public string Symbol { get; set; } = string.Empty;      // Stock symbol: "AAPL", "MSFT"
        public OrderSide Side { get; set; }
        public OrderType Type { get; set; }
        public decimal Price { get; set; }      // For limit orders only
        public int Quantity { get; set; }
        public int FilledQuantity { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public OrderStatus Status { get; set; } = OrderStatus.Valid;
        // You can add more fields
    }

    public enum OrderSide
    {
        Buy,
        Sell
    }

    public enum OrderType
    {
        Limit,
    }
    public enum OrderStatus
    {
        Valid,
        Cancel
    }
}

