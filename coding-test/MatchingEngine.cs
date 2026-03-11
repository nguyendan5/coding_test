using coding_test.Models;

namespace coding_test
{
    public class MatchingEngine
    {
        private readonly List<Order> _buyOrders = new List<Order>();
        private readonly List<Order> _sellOrders = new List<Order>();
        private readonly List<Order> _cancelOrders = new List<Order>();

        private object _locker = new object();

        public MatchingEngine()
        {

        }

        public event Action<Trade>? OnOrderMatched;

        public void MatchOrder()
        {
            lock (_locker)
            {
                var buyOrders = _buyOrders.OrderByDescending(d => d.Price).ThenBy(d => d.Timestamp);
                var sellOrders = _sellOrders.OrderBy(d => d.Timestamp).ThenBy(d => d.Timestamp);

                foreach (var buyOrder in buyOrders)
                {
                    foreach (var sellOrder in sellOrders)
                    {
                        if (buyOrder.Symbol == sellOrder.Symbol && buyOrder.Price >= sellOrder.Price)
                        {
                            var tradeQuantity = Math.Min(buyOrder.Quantity, sellOrder.Quantity);
                            buyOrder.Quantity -= tradeQuantity;
                            sellOrder.Quantity -= tradeQuantity;

                            if (buyOrder.Quantity == 0)
                            {
                                _buyOrders.Remove(buyOrder);
                            }

                            if (sellOrder.Quantity == 0)
                            {
                                _sellOrders.Remove(sellOrder);
                            }

                            OnOrderMatched?.Invoke(new Trade
                            {
                                Quantity = tradeQuantity,
                                Price = buyOrder.Price,
                            });


                        }
                    }
                }
            }
        }


        public void SubmitOrder(Order order)
        {
            if (order.Side == OrderSide.Buy)
            {
                lock (_locker)
                {
                    _buyOrders.Add(order);
                    Console.WriteLine($"Someone submits BUY {order.Quantity} {order.OrderId} @ ${order.Price}");
                }
            }
            else if (order.Side == OrderSide.Sell)
            {
                lock (_locker)
                {
                    _sellOrders.Add(order);
                    Console.WriteLine($"Someone submits SELL {order.Quantity} {order.OrderId} @ ${order.Price}");
                }

            }

            MatchOrder();
        }


        public OrderBook GetOrderBook(string symbol)
        {
            var buyOrders = _buyOrders.Where(d => d.Symbol == symbol).OrderByDescending(d => d.Price).ThenBy(d => d.Timestamp);
            var sellOrders = _sellOrders.Where(d => d.Symbol == symbol).OrderBy(d => d.Timestamp).ThenBy(d => d.Timestamp);

            return new OrderBook
            {
                BestBid = buyOrders.FirstOrDefault()?.Price,
                BestAsk = sellOrders.FirstOrDefault()?.Price,
            };
        }

        public void CancelOrder(string orderId)
        {
            lock (_locker)
            {
                var buyOrder = _buyOrders.FirstOrDefault(d => d.OrderId == orderId);
                if (buyOrder != null)
                {
                    buyOrder.Status = OrderStatus.Cancel;
                    _cancelOrders.Add(buyOrder);
                    _buyOrders.Remove(buyOrder);
                    return;
                }

                var sellOrder = _sellOrders.FirstOrDefault(d => d.OrderId == orderId);
                if (sellOrder != null)
                {

                    sellOrder.Status = OrderStatus.Cancel;
                    _cancelOrders.Add(sellOrder);
                    _sellOrders.Remove(sellOrder);
                    return;
                }
            }
        }
    }

}
