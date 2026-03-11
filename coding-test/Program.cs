// See https://aka.ms/new-console-template for more information

using coding_test;
using coding_test.Models;

var engine = new MatchingEngine();

// Listen to events
engine.OnOrderMatched += (trade) =>
{
    Console.WriteLine($"Trade happened! {trade.Quantity} shares @ ${trade.Price}");
};
// Example 1
// Submit a buy order
var buyOrder = new Order
{
    OrderId = "ORDER-1",
    Symbol = "AAPL",
    Side = OrderSide.Buy,
    Type = OrderType.Limit,
    Price = 150.00m,
    Quantity = 100
};
engine.SubmitOrder(buyOrder);

// Submit a sell order (this will match!)
var sellOrder = new Order
{
    OrderId = "ORDER-2",
    Symbol = "AAPL",
    Side = OrderSide.Sell,
    Type = OrderType.Limit,
    Price = 150.00m,
    Quantity = 100
};
engine.SubmitOrder(sellOrder);

//Example 2
//var buyOrder = new Order
//{
//    OrderId = "ORDER-1",
//    Symbol = "AAPL",
//    Side = OrderSide.Buy,
//    Type = OrderType.Limit,
//    Price = 150.00m,
//    Quantity = 100
//};
//engine.SubmitOrder(buyOrder);

//// Submit a sell order (this will match!)
//var sellOrder = new Order
//{
//    OrderId = "ORDER-2",
//    Symbol = "AAPL",
//    Side = OrderSide.Sell,
//    Type = OrderType.Limit,
//    Price = 150.00m,
//    Quantity = 50
//};
//engine.SubmitOrder(sellOrder);

// Example 3
//var buyOrder = new Order
//{
//    OrderId = "ORDER-1",
//    Symbol = "AAPL",
//    Side = OrderSide.Buy,
//    Type = OrderType.Limit,
//    Price = 150.00m,
//    Quantity = 100
//};
//engine.SubmitOrder(buyOrder);
//var buyOrder2 = new Order
//{
//    OrderId = "ORDER-3",
//    Symbol = "AAPL",
//    Side = OrderSide.Buy,
//    Type = OrderType.Limit,
//    Price = 151.00m,
//    Quantity = 100
//};
//engine.SubmitOrder(buyOrder2);

//// Submit a sell order (this will match!)
//var sellOrder = new Order
//{
//    OrderId = "ORDER-2",
//    Symbol = "AAPL",
//    Side = OrderSide.Sell,
//    Type = OrderType.Limit,
//    Price = 150.00m,
//    Quantity = 100
//};
//engine.SubmitOrder(sellOrder);

// Example 4
// Submit a buy order
//var buyOrder = new Order
//{
//    OrderId = "ORDER-1",
//    Symbol = "AAPL",
//    Side = OrderSide.Buy,
//    Type = OrderType.Limit,
//    Price = 150.00m,
//    Quantity = 100,
//    Timestamp = new DateTime(2026, 3, 11, 10, 0, 0),
//};
//engine.SubmitOrder(buyOrder);

//var buyOrder2 = new Order
//{
//    OrderId = "ORDER-3",
//    Symbol = "AAPL",
//    Side = OrderSide.Buy,
//    Type = OrderType.Limit,
//    Price = 150.00m,
//    Quantity = 100,
//    Timestamp = new DateTime(2026, 3, 11, 10, 0, 1),
//};
//engine.SubmitOrder(buyOrder2);


//// Submit a sell order (this will match!)
//var sellOrder = new Order
//{
//    OrderId = "ORDER-2",
//    Symbol = "AAPL",
//    Side = OrderSide.Sell,
//    Type = OrderType.Limit,
//    Price = 150.00m,
//    Quantity = 100
//};
//engine.SubmitOrder(sellOrder);


//var orderBook = engine.GetOrderBook("AAPL");
//Console.WriteLine($"Best buy price: ${orderBook.BestBid}");
//Console.WriteLine($"Best sell price: ${orderBook.BestAsk}");


//engine.CancelOrder("ORDER-3");


