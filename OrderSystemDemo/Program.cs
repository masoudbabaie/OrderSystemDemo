using OrderSystemDemo.Data;
using OrderSystemDemo.Data.Repositories;
using OrderSystemDemo.Models;
using OrderSystemDemo.Services;

using var db = new AppDbContext();

IRepository<Order> repository = new Repository<Order>(db);

var service = new OrderService(repository);


//using var db = new AppDbContext();

var customer1 = new Customer
{
    Name = "Ali",
    Email = "ali@test.com"
};

var customer2 = new Customer
{
    Name = "Sara",
    Email = "sara@test.com"
};

var laptop = new Product
{
    Name = "Laptop",
    Price = 1500,
    Stock = 10
};

var mouse = new Product
{
    Name = "Mouse",
    Price = 50,
    Stock = 100
};

db.Customers.AddRange(customer1, customer2);
db.Products.AddRange(laptop, mouse);

db.SaveChanges();

var order = new Order
{
    CustomerId = customer1.Id,
    OrderDate = DateTime.Now,
    Items = new List<OrderItem>
    {
        new OrderItem
        {
            ProductId = laptop.Id,
            Quantity = 1,
            UnitPrice = laptop.Price
        },

        new OrderItem
        {
            ProductId = mouse.Id,
            Quantity = 2,
            UnitPrice = mouse.Price
        }
    }
};



await service.CreateOrderAsync(order);

//Console.WriteLine(orderService.GetTotalSales());
//Console.WriteLine("Count: " + orderService.GetOrder().Count);
//Console.WriteLine("01- " + orderService.GetOrder()[0].ProductId);

