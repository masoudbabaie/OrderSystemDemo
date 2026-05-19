using OrderSystemDemo.Data;
using OrderSystemDemo.Services;

using var db = new AppDbContext();

var orderService = new OrderService(db);

Console.WriteLine(orderService.GetTotalSales());
Console.WriteLine("Count: " + orderService.GetOrder().Count);
Console.WriteLine("01- " + orderService.GetOrder()[0].ProductId);

