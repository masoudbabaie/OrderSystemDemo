using OrderSystemDemo.Data;
using OrderSystemDemo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderSystemDemo.Services
{
    public class OrderService
    {
        private readonly AppDbContext _db;

        public OrderService(AppDbContext db)
        {
            _db = db;
        }

        public void CreateOrder(Order order)
        {
            _db.Orders.Add(order);
            _db.SaveChanges();
        }

        public decimal GetTotalSales()
        {
            return _db.OrderItems
                .AsEnumerable()
                .Sum(x => x.Quantity * x.UnitPrice);
        }


        public List<OrderItem> GetOrder()
        {
            return _db.OrderItems.ToList();
                
        }
    }
}
