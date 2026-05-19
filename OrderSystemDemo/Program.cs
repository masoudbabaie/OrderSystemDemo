// See https://aka.ms/new-console-template for more information
using Microsoft.EntityFrameworkCore;
using OrderSystemDemo.Data;
using OrderSystemDemo.Models;

Console.WriteLine("Hello, World!");
using var db = new AppDbContext();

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

db.Orders.Add(order);

db.SaveChanges();


var orders = db.Orders
    .Include(o => o.Customer)
    .ToList();

foreach (var o in orders)
{
    Console.WriteLine($"{o.Id} - {o.Customer.Name}");
}



var expensiveProduct = db.Products
    .OrderByDescending( p =>(double) p.Price)
    .FirstOrDefault();

Console.WriteLine(expensiveProduct.Name);





var expensiveProduct1 = db.Products
    .AsEnumerable()
    .OrderByDescending(p => p.Price)
    .FirstOrDefault();
Console.WriteLine("Enum= " + expensiveProduct.Name);

