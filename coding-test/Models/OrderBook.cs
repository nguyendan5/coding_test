using System;
using System.Collections.Generic;
using System.Text;

namespace coding_test.Models
{
    public class OrderBook
    {
        public decimal? BestBid { get; set; }
        public decimal? BestAsk { get; set; }
    }
}
