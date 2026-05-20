using Microsoft.EntityFrameworkCore;
using OrderSystemDemo.Data;
using OrderSystemDemo.Data.Repositories;
using OrderSystemDemo.DTOs;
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
        private readonly IRepository<Order> _repository;

        public OrderService(IRepository<Order> repository)
        {
            _repository = repository;
        }

        public async Task CreateOrderAsync(Order order)
        {
            await _repository.AddAsync(order);
        }

        public async Task<List<Order>> GetOrdersByCustomerAsync(int customerId)
        {
            using var db = new AppDbContext();

            return await db.Orders
                .Where(p => p.CustomerId == customerId)
                .Include(p => p.Items)
                .ToListAsync();
        }

        public async Task<List<Product>> GetProductsInStockAsync()
        {
            using var db = new AppDbContext();

            return await db.Products
                .Where(p => p.Stock > 0)
                .ToListAsync();
        }
        public async Task<List<OrderDto>> GetAllOrdersAsync()
        {
            var orders = await _repository.GetAllAsync();

            return orders.Select(o => new OrderDto
            {
                Id = o.Id,
                CustomerId = o.CustomerId,
                OrderDate = o.OrderDate
            }).ToList();
        }
    }
}
